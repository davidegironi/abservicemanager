#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace AB.Service.Manager.Objects
{
    [Serializable()]
    [XmlRoot("root")]
    public class ServicesListXML
    {
        [XmlArray("Services")]
        [XmlArrayItem("Service", typeof(ServicesXML))]
        public List<ServicesXML> Services { get; set; }
    }
}
