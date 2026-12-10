using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Casesize
{
    public int Id { get; set; }

    public string Name { get; set; }

    public virtual ICollection<Case> Cases { get; set; } = new List<Case>();
}
