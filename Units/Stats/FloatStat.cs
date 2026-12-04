using Godot;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;

public partial class FloatStat : Stat<float>
{

    [Export]
    public override int Index { get; set; }

    [Export]
    public override float BaseValue { get; set; }

    [Export]
    public override float MinValue { get; set; }

    [Export]
    public override float MaxValue { get; set; }

    [Export]
    public override bool HasMinValue { get; set; }
    
    [Export]
    public override bool HasMaxValue { get; set; }

    [Export]
    public override IStat.StatVisibility Visibility { get; set; } = IStat.StatVisibility.Visible;

}