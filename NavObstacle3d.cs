using Godot;
using System;
using System.Text;

public partial class NavObstacle3d : NavigationObstacle3D
{
    public CollisionObject3D Parent { get; set; }

    StringBuilder stringBuilder = new();

    [Export]
    public float RadiusDivider { get; set; } = 1.8f;

    public void Initialize(CollisionObject3D parent, Vector3 size)
    {
        Parent = parent;
        Radius = size.X > size.Z ? size.X / RadiusDivider : size.Z / RadiusDivider;
    }

    public override void _Ready()
    {
        base._Ready();
    }


    void _on_navigation_finished()
    {
        
    }

    void _on_velocity_computed(Vector3 velocity)
    {
        
    }
    public override string ToString()
    {
        stringBuilder.Clear();
        stringBuilder.AppendLine(base.ToString());
        stringBuilder.AppendLine($"Avoidance: {AvoidanceEnabled}");
        stringBuilder.AppendLine($"Height: {Height}");
        stringBuilder.AppendLine($"Radius: {Radius}");
        //stringBuilder.AppendLine($"Next path position: {GetNextPathPosition()}");
        return stringBuilder.ToString();
    }


}
