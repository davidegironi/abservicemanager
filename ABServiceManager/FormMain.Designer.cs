namespace AB.Service.Manager
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.statusStrip_main = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel_version = new System.Windows.Forms.ToolStripStatusLabel();
            this.notifyIcon_main = new System.Windows.Forms.NotifyIcon(this.components);
            this.dataGridView_main = new System.Windows.Forms.DataGridView();
            this.servicesnameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.servicesstatusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.servicesmemoryusageDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.servicesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button_softstop = new System.Windows.Forms.Button();
            this.button_uninstall = new System.Windows.Forms.Button();
            this.button_install = new System.Windows.Forms.Button();
            this.button_viewlog = new System.Windows.Forms.Button();
            this.button_stop = new System.Windows.Forms.Button();
            this.button_start = new System.Windows.Forms.Button();
            this.statusStrip_main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_main)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.servicesBindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip_main
            // 
            this.statusStrip_main.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel_version});
            this.statusStrip_main.Location = new System.Drawing.Point(0, 239);
            this.statusStrip_main.Name = "statusStrip_main";
            this.statusStrip_main.Size = new System.Drawing.Size(484, 22);
            this.statusStrip_main.TabIndex = 0;
            this.statusStrip_main.Text = "statusStrip_main";
            // 
            // toolStripStatusLabel_version
            // 
            this.toolStripStatusLabel_version.Name = "toolStripStatusLabel_version";
            this.toolStripStatusLabel_version.Size = new System.Drawing.Size(45, 17);
            this.toolStripStatusLabel_version.Text = "version";
            // 
            // notifyIcon_main
            // 
            this.notifyIcon_main.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon_main.Icon")));
            this.notifyIcon_main.Text = "AB Service Manager";
            this.notifyIcon_main.Visible = true;
            this.notifyIcon_main.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon_main_MouseDoubleClick);
            // 
            // dataGridView_main
            // 
            this.dataGridView_main.AllowUserToAddRows = false;
            this.dataGridView_main.AllowUserToDeleteRows = false;
            this.dataGridView_main.AllowUserToResizeColumns = false;
            this.dataGridView_main.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridView_main.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView_main.AutoGenerateColumns = false;
            this.dataGridView_main.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_main.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.servicesnameDataGridViewTextBoxColumn,
            this.servicesstatusDataGridViewTextBoxColumn,
            this.servicesmemoryusageDataGridViewTextBoxColumn});
            this.dataGridView_main.DataSource = this.servicesBindingSource;
            this.dataGridView_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_main.Location = new System.Drawing.Point(0, 0);
            this.dataGridView_main.Name = "dataGridView_main";
            this.dataGridView_main.ReadOnly = true;
            this.dataGridView_main.RowHeadersVisible = false;
            this.dataGridView_main.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_main.Size = new System.Drawing.Size(484, 176);
            this.dataGridView_main.TabIndex = 1;
            // 
            // servicesnameDataGridViewTextBoxColumn
            // 
            this.servicesnameDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.servicesnameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            this.servicesnameDataGridViewTextBoxColumn.HeaderText = "Service";
            this.servicesnameDataGridViewTextBoxColumn.Name = "servicesnameDataGridViewTextBoxColumn";
            this.servicesnameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // servicesstatusDataGridViewTextBoxColumn
            // 
            this.servicesstatusDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.servicesstatusDataGridViewTextBoxColumn.DataPropertyName = "Status";
            this.servicesstatusDataGridViewTextBoxColumn.HeaderText = "Status";
            this.servicesstatusDataGridViewTextBoxColumn.Name = "servicesstatusDataGridViewTextBoxColumn";
            this.servicesstatusDataGridViewTextBoxColumn.ReadOnly = true;
            this.servicesstatusDataGridViewTextBoxColumn.Width = 120;
            // 
            // servicesmemoryusageDataGridViewTextBoxColumn
            // 
            this.servicesmemoryusageDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.servicesmemoryusageDataGridViewTextBoxColumn.DataPropertyName = "MemoryUsage";
            this.servicesmemoryusageDataGridViewTextBoxColumn.HeaderText = "Memory Usage";
            this.servicesmemoryusageDataGridViewTextBoxColumn.Name = "servicesmemoryusageDataGridViewTextBoxColumn";
            this.servicesmemoryusageDataGridViewTextBoxColumn.ReadOnly = true;
            this.servicesmemoryusageDataGridViewTextBoxColumn.Width = 110;
            // 
            // servicesBindingSource
            // 
            this.servicesBindingSource.DataSource = typeof(AB.Service.Manager.Objects.Services);
            this.servicesBindingSource.CurrentChanged += new System.EventHandler(this.servicesBindingSource_CurrentChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridView_main);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(484, 176);
            this.panel1.TabIndex = 2;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.button_softstop);
            this.panel2.Controls.Add(this.button_uninstall);
            this.panel2.Controls.Add(this.button_install);
            this.panel2.Controls.Add(this.button_viewlog);
            this.panel2.Controls.Add(this.button_stop);
            this.panel2.Controls.Add(this.button_start);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 176);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(484, 63);
            this.panel2.TabIndex = 3;
            // 
            // button_softstop
            // 
            this.button_softstop.Location = new System.Drawing.Point(174, 6);
            this.button_softstop.Name = "button_softstop";
            this.button_softstop.Size = new System.Drawing.Size(75, 23);
            this.button_softstop.TabIndex = 5;
            this.button_softstop.Text = "Soft Stop";
            this.button_softstop.UseVisualStyleBackColor = true;
            this.button_softstop.Click += new System.EventHandler(this.button_softstop_Click);
            // 
            // button_uninstall
            // 
            this.button_uninstall.Location = new System.Drawing.Point(93, 35);
            this.button_uninstall.Name = "button_uninstall";
            this.button_uninstall.Size = new System.Drawing.Size(75, 23);
            this.button_uninstall.TabIndex = 4;
            this.button_uninstall.Text = "Uninstall";
            this.button_uninstall.UseVisualStyleBackColor = true;
            this.button_uninstall.Click += new System.EventHandler(this.button_uninstall_Click);
            // 
            // button_install
            // 
            this.button_install.Location = new System.Drawing.Point(12, 35);
            this.button_install.Name = "button_install";
            this.button_install.Size = new System.Drawing.Size(75, 23);
            this.button_install.TabIndex = 3;
            this.button_install.Text = "Install";
            this.button_install.UseVisualStyleBackColor = true;
            this.button_install.Click += new System.EventHandler(this.button_install_Click);
            // 
            // button_viewlog
            // 
            this.button_viewlog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_viewlog.Location = new System.Drawing.Point(397, 6);
            this.button_viewlog.Name = "button_viewlog";
            this.button_viewlog.Size = new System.Drawing.Size(75, 23);
            this.button_viewlog.TabIndex = 2;
            this.button_viewlog.Text = "View Log";
            this.button_viewlog.UseVisualStyleBackColor = true;
            this.button_viewlog.Click += new System.EventHandler(this.button_viewlog_Click);
            // 
            // button_stop
            // 
            this.button_stop.Location = new System.Drawing.Point(93, 6);
            this.button_stop.Name = "button_stop";
            this.button_stop.Size = new System.Drawing.Size(75, 23);
            this.button_stop.TabIndex = 1;
            this.button_stop.Text = "Stop";
            this.button_stop.UseVisualStyleBackColor = true;
            this.button_stop.Click += new System.EventHandler(this.button_stop_Click);
            // 
            // button_start
            // 
            this.button_start.Location = new System.Drawing.Point(12, 6);
            this.button_start.Name = "button_start";
            this.button_start.Size = new System.Drawing.Size(75, 23);
            this.button_start.TabIndex = 0;
            this.button_start.Text = "Start";
            this.button_start.UseVisualStyleBackColor = true;
            this.button_start.Click += new System.EventHandler(this.button_start_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 261);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.statusStrip_main);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(500, 300);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AB Service Manager";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.Resize += new System.EventHandler(this.FormMain_Resize);
            this.statusStrip_main.ResumeLayout(false);
            this.statusStrip_main.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_main)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.servicesBindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStrip_main;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel_version;
        private System.Windows.Forms.NotifyIcon notifyIcon_main;
        private System.Windows.Forms.DataGridView dataGridView_main;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.BindingSource servicesBindingSource;
        private System.Windows.Forms.Button button_uninstall;
        private System.Windows.Forms.Button button_install;
        private System.Windows.Forms.Button button_viewlog;
        private System.Windows.Forms.Button button_stop;
        private System.Windows.Forms.Button button_start;
        private System.Windows.Forms.DataGridViewTextBoxColumn servicesnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn servicesstatusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn servicesmemoryusageDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button button_softstop;
    }
}

