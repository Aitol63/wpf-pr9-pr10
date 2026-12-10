using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Manufacturer
{
    public int Id { get; set; }

    public string Name { get; set; }

    public virtual ICollection<Basepart> Baseparts { get; set; } = new List<Basepart>();
}
