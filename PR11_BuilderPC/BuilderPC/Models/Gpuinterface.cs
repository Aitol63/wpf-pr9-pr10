using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Gpuinterface
{
    public int Id { get; set; }

    public string Name { get; set; }

    public virtual ICollection<Gpu> Gpus { get; set; } = new List<Gpu>();
}
