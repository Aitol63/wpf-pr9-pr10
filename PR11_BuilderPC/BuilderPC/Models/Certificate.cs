using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Certificate
{
    public int Id { get; set; }

    public string Name { get; set; }

    public virtual ICollection<Powersupply> Powersupplies { get; set; } = new List<Powersupply>();
}
