using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Videoconnectorgpu
{
    public int Id { get; set; }

    public int Gpuid { get; set; }

    public int Videoconnectorid { get; set; }

    public virtual Gpu Gpu { get; set; }

    public virtual Videoconnector Videoconnector { get; set; }
}
