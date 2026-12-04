using Godot;
using System;
using System.Collections.Generic;

public partial class TurretBase : Node3D, IStatManager
{
    private VelocityController velocityController = null;

    public ProjectileFactory ProjectileFactory { get; set; }
    public Vector3 Spread { get; private set; } = Vector3.Zero;
    public Godot.Collections.Array<string> Projectiles { get; set; } = new Godot.Collections.Array<string>() {"Laser"};

    public ITargetable Target { get; set; }

    public IDamagable Source { get; set; }

    public Node3D TransformParent { get; set; }

    public StatManager StatManager { get; set; }

    public int Index { get; set; }

    public float Reload { get; set; } = 5;

    public Vector2 HorizontalGuidance { get; set; } = new Vector2(-45,45);
   
    public Vector2 VerticalGuidance { get; set; } = new Vector2(-45,45);

    // public Vector2 HorizontalGuidanceRad { get; set; } = new Vector2(-45,45);

    // public Vector2 VerticalGuidanceRad { get; set; } = new Vector2(-45,45);

    double currentTime = 0;

    public void RemoveTarget()
    {
        Target = null;
    }

    protected Vector3 DirToTarget(){
        return GlobalTransform.Origin.DirectionTo(Target.GlobalPosition);
    }

    public void Shoot(ITargetable target, IDamagable Source){
        var projectile = ProjectileFactory.GetProjectile(Projectiles[0], GlobalPosition, target, Vector3.Zero, Spread);
        projectile.Source = Source;
        projectile.Show();
        // var transform = projectile.Transform;
        //var dir = DirToTarget();
        //projectile.Shoot(item.GlobalPosition, Target, dir);
        
        //transform.Origin = Barrel.GlobalTransform.Origin + 1.2f*Scale.Z*dir;
        //projectile.Transform = transform;
        //projectiles.AddChild(projectile);
    }

    void Shoot(){
        var projectile = ProjectileFactory.GetProjectile(Projectiles[0], GlobalPosition, Target, Vector3.Zero, Spread);
        projectile.Source = Source;
        projectile.Show();
        // var transform = projectile.Transform;
        //var dir = DirToTarget();
        //projectile.Shoot(item.GlobalPosition, Target, dir);
        //transform.Origin = Barrel.GlobalTransform.Origin + 1.2f*Scale.Z*dir;
        //projectile.Transform = transform;
        //projectiles.AddChild(projectile);
        
    }

    protected virtual void FireControl(double delta)
    {
        if (currentTime >= Reload)
        {
            if(Target != null) Shoot();
            currentTime = 0;
        }
        else
        {
            currentTime += delta;
        }
    }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        GetNodes();
    }

    void GetNodes()
    {
        StatManager = GetNode<StatManager>("StatManager");
    }

    public void Initialize(TurretData t, TurretModel model, string name)
    {
        Name = name;
        Transform = t.Body.Transform;
        StatManager.CloneStats(model);
        Reload = StatManager.GetStat<float>(GlobalStatNames.Reload).CurrentValue;
        HorizontalGuidance = StatManager.GetStat<Vector2>(GlobalStatNames.HorizontalGuidance).CurrentValue;
        VerticalGuidance = StatManager.GetStat<Vector2>(GlobalStatNames.VerticalGuidance).CurrentValue;
        var s = StatManager.GetStatOrNull<Vector2>(GlobalStatNames.Spread);
        Spread = s != null ? new Vector3(s.CurrentValue.X, s.CurrentValue.Y, 0) : Spread;
        // HorizontalGuidanceRad = new Vector2(Mathf.DegToRad(HorizontalGuidance.X), Mathf.DegToRad(HorizontalGuidance.Y));
        // VerticalGuidanceRad = new Vector2(Mathf.DegToRad(VerticalGuidance.X), Mathf.DegToRad(VerticalGuidance.Y));
        Projectiles = model.Projectiles;
        TransformParent = TransformParent;
        ProjectileFactory = ProjectileFactory;
    }


    public void UpdateTarget(ITargetable targetable)
    {
        if(Tools.IsTargetWithinGuidance(HorizontalGuidance, VerticalGuidance, this, targetable.Position))
            Target = targetable;
    }

    public void ResetTarget()
    {
        Target = null;
    }

}
