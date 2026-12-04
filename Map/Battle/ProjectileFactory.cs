using Godot;
using System.Collections.Generic;

public partial class ProjectileFactory : Node3D
{
    public Dictionary<string, Node3DPool> NodePools { get; set; }

    public WorldCursorControl WorldCursorControl { get; set; }

    public ModelLoader ModelLoader { get; set; }

    public Node ProjectileParent { get; set; }

    public IDamageCalculator DamageCalculator { get; set; }

    public static ProjectileFactory Instance { get; protected set; }

    public override void _Ready()
    {
        base._Ready();
        // NodePools.Add("Laser", GetNode<Node3DPool>("LaserPool"));
        Instance = this;
        NodePools = Data.Instance.Pools[GlobalPoolNames.ProjectilePoolName].Node3DPools;
    }

    public IProjectile GetProjectile(string type, Vector3 position, ITargetable target)
    {
        var projectile = (IProjectile)NodePools[type].GetNode(ProjectileParent);
        projectile.Shoot(position, target, Vector3.Zero, Vector3.Zero);
        ConnectSignals(projectile);
        // Unit3D.LoadUnit(projectileData);
        // Unit3D.UpdateModel(ModelLoader.GetMeshInstance3D(unit.ModelName).Mesh, ModelLoader.GetCollisionShape3D(unit.ModelName).Shape);
        return projectile;
    }

    public IProjectile GetProjectile(string type, Vector3 position, ITargetable target, Vector3 direction, Vector3 spread)
    {
        var projectile = (IProjectile)NodePools[type].GetNode(ProjectileParent);
        projectile.Shoot(position, target, direction, spread);
        ConnectSignals(projectile);
        // Unit3D.LoadUnit(projectileData);
        // Unit3D.UpdateModel(ModelLoader.GetMeshInstance3D(unit.ModelName).Mesh, ModelLoader.GetCollisionShape3D(unit.ModelName).Shape);
        return projectile;
    }

    void UpdateVisibility(Unit3D unit, VisibilityConroller.VisibilityStruct visibilityStruct, int PlayerID, bool visible)
    {
        unit.VisibilityConroller.UpdateVisible(visibilityStruct, PlayerID, visible);
    }

    void ConnectSignals(IProjectile projectile)
    {
        projectile.Damage -= DamageCalculator.CalculateDamage;
        projectile.Damage += DamageCalculator.CalculateDamage;
    }
}
