using Godot;
using System;

public partial class Vector2Stat : Stat<Vector2>
{

    [Export]
    public override int Index { get; set; }

    [Export]
    public override Vector2 BaseValue { get; set; }

    [Export]
    public override Vector2 MinValue { get; set; }

    [Export]
    public override Vector2 MaxValue { get; set; }

    [Export]
    public override bool HasMinValue { get; set; }
    
    [Export]
    public override bool HasMaxValue { get; set; }

    [Export]
    public override IStat.StatVisibility Visibility { get; set; } = IStat.StatVisibility.Visible;

}