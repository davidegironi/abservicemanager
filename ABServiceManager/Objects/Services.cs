#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

namespace AB.Service.Manager.Objects
{
    internal class Services
    {
        public int services_id { get; set; }

        public int Type { get; set; }
        public string Name { get; set; }
        public string Filepath { get; set; }
        public string LogFilepath { get; set; }
        public int SoftStopCommand { get; set; }

        public string Status { get; set; }
        public string MemoryUsage { get; set; }
    }
}
