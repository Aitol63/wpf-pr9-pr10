using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Hdd
{
    public int Id { get; set; }

    public int Rotationspeed { get; set; }

    public virtual Storagedevice IdNavigation { get; set; }
}
