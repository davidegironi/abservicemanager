#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Service.Manager.Objects;
using AB.Utils.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.ServiceProcess;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace AB.Service.Manager
{
    public partial class FormMain : Form
    {
        Timer _timerRefresh = new Timer();

        //service actions
        private enum ServiceActions { Start, Stop }
        //type of _services available
        private enum ServiceType { Service = 1, App = 2, UnKnown = 3 }

        //loaded _services
        IEnumerable<Services> _services = Enumerable.Empty<Services>();

        //app config
        private readonly string _servicesListFilename = "";
        private readonly string _logViewerBin = "";

        //services selected
        private int[] _services_ids = new int[] { };

        //check if datagrid is reloading
        private bool _isDataGridReloading = false;

        /// <summary>
        /// form constructor
        /// </summary>
        public FormMain()
        {
            InitializeComponent();

            toolStripStatusLabel_version.Text = "version: " + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();

            _servicesListFilename = ConfigurationManager.AppSettings["ServicesListFilename"];
            _logViewerBin = ConfigurationManager.AppSettings["LogViewerBin"];

            if (!Convert.ToBoolean(ConfigurationManager.AppSettings["InstallUninstallEnabled"]))
            {
                button_install.Enabled = false;
                button_uninstall.Enabled = false;
            }
        }

        /// <summary>
        /// load the main form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FormMain_Load(object sender, EventArgs e)
        {
            //check current role
            //_services actions can only be executed by the Administrator
            if (!new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator))
            {
                MessageBox.Show("This app should be run as Administrator", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            //load _services from configuration file

            ServicesListXML servicesList = new ServicesListXML();

            try
            {
                string xmlText = File.ReadAllText(_servicesListFilename);
                XmlSerializer serializer = new XmlSerializer(typeof(ServicesListXML));
                servicesList = (ServicesListXML)serializer.Deserialize(new StringReader(xmlText));
            }
            catch
            {
                MessageBox.Show("Error Loading \"" + _servicesListFilename + "\"", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //load the main binding source
            if (servicesList.Services != null)
            {
                int i = 1;
                foreach (ServicesXML service in servicesList.Services)
                {
                    int services_type = (int)ServiceType.UnKnown;
                    if (service.Type == "Ser")
                        services_type = (int)ServiceType.Service;
                    else if (service.Type == "App")
                        services_type = (int)ServiceType.App;

                    _services = _services.Concat(new[] { new Services()
                    {
                        services_id = i++,
                        Type = services_type,
                        Name = service.Name,
                        Filepath = (service.FilePath != null ? service.FilePath : ""),
                        LogFilepath = (service.LogFilePath != null ? service.LogFilePath : ""),
                        SoftStopCommand = service.SoftStopCommand
                    }});
                }
                servicesBindingSource.DataSource = ABDataUtils.ToDataTable<Services>(_services);
            }

            //setup refresh timer
            _timerRefresh.Interval = 1000;
            _timerRefresh.Enabled = true;
            _timerRefresh.Tick += new EventHandler(RefreshDataView);
            _timerRefresh.Start();
        }

        /// <summary>
        /// on resize main form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FormMain_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                ShowInTaskbar = false;

                //display a notify tooltip
                notifyIcon_main.BalloonTipText = "Active and running";
                notifyIcon_main.BalloonTipTitle = ((System.Reflection.AssemblyProductAttribute)Attribute.GetCustomAttribute(System.Reflection.Assembly.GetExecutingAssembly(), typeof(System.Reflection.AssemblyProductAttribute), false)).Product;
                notifyIcon_main.ShowBalloonTip(1000);
            }
            else
                ShowInTaskbar = true;
        }

        /// <summary>
        /// notification icon actionss
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void notifyIcon_main_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            ShowInTaskbar = true;
            WindowState = FormWindowState.Normal;
        }

        /// <summary>
        /// main refresh function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RefreshDataView(object sender, EventArgs e)
        {
            _isDataGridReloading = true;

            //refresh variables
            foreach (Services service in _services)
            {
                service.Status = GetServiceStatusToString(service);
                service.MemoryUsage = GetServiceMemoryUsage(service);
            }

            //update datasource
            int[] selectedRowsIndexes = new int[] { };
            foreach (DataGridViewRow row in dataGridView_main.SelectedRows)
                selectedRowsIndexes = selectedRowsIndexes.Concat(new int[] { row.Index }).ToArray();
            int scrollPosition = dataGridView_main.FirstDisplayedScrollingRowIndex;
            servicesBindingSource.DataSource = ABDataUtils.ToDataTable<Services>(_services);
            dataGridView_main.FirstDisplayedScrollingRowIndex = scrollPosition;
            foreach (int selectedRowsIndex in selectedRowsIndexes)
                dataGridView_main.Rows[selectedRowsIndex].Selected = true;

            _isDataGridReloading = false;

            servicesBindingSource_CurrentChanged(sender, e);
        }

        /// <summary>
        /// main binding source handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void servicesBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (_isDataGridReloading)
                return;

            _services_ids = new int[] { };
            if (dataGridView_main.SelectedRows.Count >= 1)
            {
                foreach (DataGridViewRow row in dataGridView_main.SelectedRows)
                {
                    try
                    {
                        _services_ids = _services_ids.Concat(new int[] { _services.FirstOrDefault(r => r.Name == row.Cells["servicesnameDataGridViewTextBoxColumn"].Value.ToString()).services_id }).ToArray();
                    }
                    catch { }
                }
            }
        }

        /// <summary>
        /// start the seleceted service
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_start_Click(object sender, EventArgs e)
        {
            foreach (int _services_id in _services_ids)
            {
                bool dobreak = false;
                if (IsService(_services.Where(r => r.services_id == _services_id).FirstOrDefault().Name))
                {
                    Nullable<ServiceControllerStatus> current_ServiceStatus = GetServiceStatus(_services.Where(r => r.services_id == _services_id).FirstOrDefault().Name);
                    if (current_ServiceStatus.Equals(ServiceControllerStatus.Stopped))
                    {
                        if (!SetServiceStatus(_services.Where(r => r.services_id == _services_id).FirstOrDefault().Name, ServiceActions.Start))
                        {
                            MessageBox.Show(String.Format("Error starting service {0}", _services.Where(r => r.services_id == _services_id).FirstOrDefault().Name), "Alert", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            dobreak = true;
                        }
                    }
                    else
                    {
                        MessageBox.Show(String.Format("Service {0} already starting", _services.Where(r => r.services_id == _services_id).FirstOrDefault().Name), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                if (dobreak)
                    break;
            }
        }

        /// <summary>
        /// stop the selected service
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_stop_Click(object sender, EventArgs e)
        {
            foreach (int _services_id in _services_ids)
            {
                bool dobreak = false;
                if (IsService(_services.Where(r => r.services_id == _services_id).FirstOrDefault().Name))
                {
                    Nullable<ServiceControllerStatus> current_ServiceStatus = GetServiceStatus(_services.Where(r => r.services_id == _services_id).FirstOrDefault().Name);
                    if (current_ServiceStatus.Equals(ServiceControllerStatus.Running))
                    {
                        if (!SetServiceStatus(_services.Where(r => r.services_id == _services_id).FirstOrDefault().Name, ServiceActions.Stop))
                        {
                            MessageBox.Show(String.Format("Error stopping service {0}", _services.Where(r => r.services_id == _services_id).FirstOrDefault().Name), "Alert", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            dobreak = true;
                        }
                    }
                    else
                    {
                        MessageBox.Show(String.Format("Service already stopping", _services.Where(r => r.services_id == _services_id).FirstOrDefault().Name), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                if (dobreak)
                    break;
            }
        }

        /// <summary>
        /// Soft stop click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_softstop_Click(object sender, EventArgs e)
        {
            foreach (int _services_id in _services_ids)
            {
                bool dobreak = false;
                if (IsService(_services.Where(r => r.services_id == _services_id).FirstOrDefault().Name))
                {
                    Nullable<ServiceControllerStatus> current_ServiceStatus = GetServiceStatus(_services.Where(r => r.services_id == _services_id).FirstOrDefault().Name);
                    if (current_ServiceStatus.Equals(ServiceControllerStatus.Running))
                    {
                        if (_services.Where(r => r.services_id == _services_id).FirstOrDefault().SoftStopCommand != 0)
                        {
                            ServiceController serviceController = new ServiceController(_services.Where(r => r.services_id == _services_id).FirstOrDefault().Name);
                            try
                            {
                                serviceController.ExecuteCommand(_services.Where(r => r.services_id == _services_id).FirstOrDefault().SoftStopCommand);
                            }
                            catch
                            {
                                MessageBox.Show(String.Format("Exception happened sending the Soft Stop command on service {0}", _services.Where(r => r.services_id == _services_id).FirstOrDefault().Name), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                dobreak = true;
                            }
                        }
                        else
                        {
                            MessageBox.Show(String.Format("Soft stop is disabled for service {0}", _services.Where(r => r.services_id == _services_id).FirstOrDefault().Name), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show(String.Format("Service already stopping {0}", _services.Where(r => r.services_id == _services_id).FirstOrDefault().Name), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                if (dobreak)
                    break;
            }
        }

        /// <summary>
        /// install the selected service
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_install_Click(object sender, EventArgs e)
        {
            if (_services_ids.Count() > 1)
            {
                MessageBox.Show("No multiple selection allowed for this operation.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (int _services_id in _services_ids)
            {
                if (_services.Where(r => r.services_id == _services_id).FirstOrDefault().Type == (int)ServiceType.Service)
                {
                    if (MessageBox.Show("Do you really want to Install this item?", "Building", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        try
                        {
                            Process process = Process.Start(_services.Where(r => r.services_id == _services_id).FirstOrDefault().Filepath, "--install");
                            process.WaitForExit();
                        }
                        catch
                        {
                            MessageBox.Show("Error: Can not install", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// uninstall the selected service
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_uninstall_Click(object sender, EventArgs e)
        {
            if (_services_ids.Count() > 1)
            {
                MessageBox.Show("No multiple selection allowed for this operation.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (int _services_id in _services_ids)
            {
                if (_services.Where(r => r.services_id == _services_id).FirstOrDefault().Type == (int)ServiceType.Service)
                {
                    if (MessageBox.Show("Do you really want to Uninstall this item?", "Building", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        try
                        {
                            Process process = Process.Start(_services.Where(r => r.services_id == _services_id).FirstOrDefault().Filepath, "--uninstall");
                            process.WaitForExit();
                        }
                        catch
                        {
                            MessageBox.Show("Error: Can not uninstall", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// if present, show the log for the selected service
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_viewlog_Click(object sender, EventArgs e)
        {
            if (_services_ids.Count() > 1)
            {
                MessageBox.Show("No multiple selection allowed for this operation.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (int _services_id in _services_ids)
            {
                if (_services.Where(r => r.services_id == _services_id).FirstOrDefault().LogFilepath.CompareTo("") != 0)
                {
                    try
                    {
                        Process.Start(_logViewerBin, "\"" + _services.Where(r => r.services_id == _services_id).FirstOrDefault().LogFilepath + "\"");
                    }
                    catch
                    {
                        MessageBox.Show("Error: Can not view log file", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// check if the selected servicename is bind to a service
        /// </summary>
        /// <param name="servicename"></param>
        /// <returns></returns>
        private bool IsService(string servicename)
        {
            bool isservice = false;
            try
            {
                string servicestatus = string.Empty;
                ServiceController cs = new ServiceController();
                cs.ServiceName = servicename;
                cs.Status.ToString();
                isservice = true;
            }
            catch { }
            return isservice;
        }

        /// <summary>
        /// start / stop a service
        /// </summary>
        /// <param name="servicename"></param>
        /// <param name="service_action"></param>
        /// <returns></returns>
        private bool SetServiceStatus(string servicename, ServiceActions service_action)
        {
            try
            {
                ServiceController cs = new ServiceController();
                cs.ServiceName = servicename;
                if (service_action == ServiceActions.Start)
                    cs.Start();
                else if (service_action == ServiceActions.Stop)
                    cs.Stop();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        /// <summary>
        /// get the current service status
        /// </summary>
        /// <param name="servicename"></param>
        /// <returns></returns>
        private Nullable<ServiceControllerStatus> GetServiceStatus(string servicename)
        {
            try
            {
                ServiceController cs = new ServiceController();
                cs.ServiceName = servicename;
                return cs.Status;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// get the current service status as string
        /// </summary>
        /// <param name="service"></param>
        /// <returns></returns>
        private string GetServiceStatusToString(Services service)
        {
            string servicestatus = "";

            switch (service.Type)
            {
                case (int)ServiceType.Service:
                    if (IsService(service.Name))
                    {
                        Nullable<ServiceControllerStatus> current_ServiceStatus = GetServiceStatus(service.Name);
                        if (current_ServiceStatus != null)
                            servicestatus = current_ServiceStatus.ToString();
                    }
                    else
                        servicestatus = "invalid/or not installed";
                    break;
                case (int)ServiceType.App:
                    servicestatus = "app";
                    break;
                default:
                    servicestatus = "unknown type";
                    break;
            }

            return servicestatus;
        }

        /// <summary>
        /// get the service memory usage
        /// </summary>
        /// <param name="service"></param>
        /// <returns></returns>
        private string GetServiceMemoryUsage(Services service)
        {
            string memoryusage = "";

            try
            {
                Process p = Process.GetProcessesByName(service.Name).FirstOrDefault();
                if (p != null)
                    memoryusage = String.Format("{0:N0}", p.WorkingSet64 / 1024) + " KB";
            }
            catch { }

            return memoryusage;
        }
    }
}
