using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Assembly
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Author { get; set; }

    public virtual ICollection<Partassembly> Partassemblies { get; set; } = new List<Partassembly>();
}
