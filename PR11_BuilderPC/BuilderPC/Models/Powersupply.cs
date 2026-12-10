using System;
using System.Collections.Generic;

namespace BuilderPC.Models;

public partial class Powersupply
{
    public int Id { get; set; }

    public int Power { get; set; }

    public int Fandimensionid { get; set; }

    public int Certificationid { get; set; }

    public virtual Certificate Certification { get; set; }

    public virtual Fandimension Fandimension { get; set; }

    public virtual Basepart IdNavigation { get; set; }
}
