using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Videoconnector
{
    public int Id { get; set; }

    public string Name { get; set; }

    public virtual ICollection<Videoconnectorgpu> Videoconnectorgpus { get; set; } = new List<Videoconnectorgpu>();
}
