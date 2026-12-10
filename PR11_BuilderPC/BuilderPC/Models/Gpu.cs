using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Gpu
{
    public int Id { get; set; }

    public int Gpuinterfaceid { get; set; }

    public int Chipfrequency { get; set; }

    public int Videomemory { get; set; }

    public int Memorybus { get; set; }

    public int? Recommendpower { get; set; }

    public virtual Gpuinterface Gpuinterface { get; set; }

    public virtual Basepart IdNavigation { get; set; }

    public virtual ICollection<Videoconnectorgpu> Videoconnectorgpus { get; set; } = new List<Videoconnectorgpu>();
}
