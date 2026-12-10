using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Igpu
{
    public int Id { get; set; }

    public string Name { get; set; }

    public virtual ICollection<Cpu> Cpus { get; set; } = new List<Cpu>();
}
