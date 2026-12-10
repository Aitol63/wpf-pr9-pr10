using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Socketprocessorcooler
{
    public int Id { get; set; }

    public int Socketid { get; set; }

    public int Processorcoolerid { get; set; }

    public virtual Processorcooler Processorcooler { get; set; }

    public virtual Socket Socket { get; set; }
}
