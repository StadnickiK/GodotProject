using Godot;
using System;
using System.Collections.Generic;

public partial class Vector3Stat : Stat<Vector3>
{

    [Export]
    public override int Index { get; set; }

    [Export]
    public override Vector3 BaseValue { get; set; }

    [Export]
    public override Vector3 MinValue { get; set; }

    [Export]
    public override Vector3 MaxValue { get; set; }

    [Export]
    public override bool HasMinValue { get; set; }
    
    [Export]
    public override bool HasMaxValue { get; set; }

    [Export]
    public override IStat.StatVisibility Visibility { get; set; } = IStat.StatVisibility.Visible;

}