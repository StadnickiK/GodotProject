using Godot;
using System;
using System.Text;

public partial class NavAgent3d : NavigationAgent3D
{
    public CollisionObject3D Parent { get; set; }

    StringBuilder stringBuilder = new();

    [Export]
    public float RadiusDivider { get; set; } = 1.8f;

    public void Initialize(CollisionObject3D parent, Vector3 size, StatManager statManager)
    {
        Parent = parent;
        // Height = size.Y;
        Radius = size.X > size.Z ? size.X / RadiusDivider : size.Z / RadiusDivider;
        MaxSpeed = statManager.GetStat<float>(GlobalStatNames.Speed).CurrentValue;
        TargetDesiredDistance = statManager.GetStat<float>(GlobalStatNames.Tolerance).CurrentValue;
        //SetNavigationMap
    }

    void _on_navigation_finished()
    {
        
    }

    void _on_velocity_computed(Vector3 velocity)
    {
        
    }

    public void SetTarget(Vector3 pos)
    {
        TargetPosition = pos;
    }

    public override string ToString()
    {
        stringBuilder.Clear();
        stringBuilder.AppendLine(base.ToString());
        stringBuilder.AppendLine($"Avoidance: {AvoidanceEnabled}");
        stringBuilder.AppendLine($"Target position: {TargetPosition}");
        stringBuilder.AppendLine($"NavAgent3D.Velocity: {Velocity}");
        stringBuilder.AppendLine($"NavAgent3D.MaxSpeed: {MaxSpeed}");
        stringBuilder.AppendLine($"NavAgent3D.Height: {Height}");
        stringBuilder.AppendLine($"NavAgent3D.Radius: {Radius}");
        //stringBuilder.AppendLine($"Next path position: {GetNextPathPosition()}");
        return stringBuilder.ToString();
    }


}
