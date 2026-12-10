using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Ram
{
    public int Id { get; set; }

    public int Memorytypeid { get; set; }

    public int Capacity { get; set; }

    public int Count { get; set; }

    public int Ghz { get; set; }

    public string Timings { get; set; }

    public virtual Basepart IdNavigation { get; set; }

    public virtual Memorytype Memorytype { get; set; }
}
