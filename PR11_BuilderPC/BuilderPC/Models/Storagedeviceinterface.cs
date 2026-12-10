using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Storagedeviceinterface
{
    public int Id { get; set; }

    public string Name { get; set; }

    public virtual ICollection<Storagedevice> Storagedevices { get; set; } = new List<Storagedevice>();
}
