using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Formfactor
{
    public int Id { get; set; }

    public string Name { get; set; }

    public virtual ICollection<Boardformfactorcase> Boardformfactorcases { get; set; } = new List<Boardformfactorcase>();

    public virtual ICollection<Motherboard> Motherboards { get; set; } = new List<Motherboard>();
}
