using System;
using System.Collections.Generic;

namespace CoreCrude.Models;

public partial class Student
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Adress { get; set; }

    public int Marks { get; set; }
}
