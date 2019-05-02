#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Xml.Serialization;

namespace AB.Service.Manager.Objects
{
    [Serializable()]
    public class ServicesXML
    {
        [XmlElement("Type")]
        public string Type { get; set; }
        [XmlElement("Name")]
        public string Name { get; set; }
        [XmlElement("FilePath")]
        public string FilePath { get; set; }
        [XmlElement("LogFilePath")]
        public string LogFilePath { get; set; }
        [XmlElement("SoftStopCommand")]
        public int SoftStopCommand { get; set; }
    }
}
