using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Storagedevice
{
    public int Id { get; set; }

    public int Capacity { get; set; }

    public int Storagedeviceinterfaceid { get; set; }

    public int Storagedevicetypeid { get; set; }

    public virtual Hdd Hdd { get; set; }

    public virtual Basepart IdNavigation { get; set; }

    public virtual Ssd Ssd { get; set; }

    public virtual Storagedeviceinterface Storagedeviceinterface { get; set; }

    public virtual Storagedevicetype Storagedevicetype { get; set; }
}
