using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Partassembly
{
    public int Id { get; set; }

    public int Partid { get; set; }

    public int Assemblyid { get; set; }

    public virtual Assembly Assembly { get; set; }

    public virtual Basepart Part { get; set; }
}
