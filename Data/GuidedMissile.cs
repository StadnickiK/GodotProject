using Godot;
using System;

public partial class GuidedMissile : Area3D, IProjectile
{

    [Export]
    public int Speed { get; set; } = 100;
    
    [Export]
    public double RotationSpeed { get; set; } = 1.1;

    [Export]
    public double Lifetime { get; set; } = 30;

    public string ExplosionPath { get; set; } = ScenePaths.Instance.ExplosionPath;

    public IDamagable Source { get; set; }

    public event IProjectile.DamageEventHandler Damage;

    public Node GetAsNode { get { return this; }}

    ITargetable target;

    Vector3 Velocity { get; set; } = Vector3.Zero;

    public float DragFactor { get; set; } = 1;
    public CollisionObject3D CollisionObject3D { get; set; }

    public CollisionShape3D CollisionShape3D { get; set; }

    double time = 0;

    uint SavedLayer = 0;

    uint SavedMask = 0;

    public event Node3DPool.SaveNodeEventHandler SaveNode;

    PackedScene packedScene;

    public override void _Ready()
    {
        packedScene = ResourceLoader.Load<PackedScene>(ExplosionPath);
        CollisionShape3D = GetNode<CollisionShape3D>("CollisionShape3D");
    }


    public void Shoot(Vector3 from, ITargetable to, Vector3 direction, Vector3 Spread)
    {
        time = 0;
        GlobalPosition = from;
        target =  to;
        Velocity = direction.Normalized() * Speed;
        Show();
    }

    // public override void _Process(double delta)
    // {
    //     base._Process(delta);

       
    // }

    public override void _PhysicsProcess(double delta)
    {
        Calculate(delta);
    }

    void Calculate(double delta)
    {
        var direction = Vector3.Forward.Rotated(Vector3.Up, Rotation.Y).Normalized();

        if (target != null)
            direction = GlobalPosition.DirectionTo(target.GlobalPosition);
        var desiredVelocity = direction * Speed;

        var change = (desiredVelocity - Velocity) * DragFactor * (float)delta;
        Velocity += change;

        //LinearVelocity = desiredVelocity;
        GlobalPosition += Velocity;
        LookAt(GlobalPosition + Velocity);
        if(time >= Lifetime)
        {
            Death();
        }
        time += delta;
    }


    public void _on_body_entered(Node node)
    {
        if(node != Source && node != CollisionObject3D)
        {
            if (node is IDamagable damagable)
            {
                Damage?.Invoke(Source, damagable);
                
            }
            Death();
            time = Lifetime + 1;
            //InvokeSaveNode();
        }
    }

    void Death()
    {
        var explosion = packedScene.Instantiate<Explosion>();
        var transform = explosion.Transform;
        transform.Origin = GlobalPosition;
        explosion.Transform = transform;
        explosion.Emitting = true;
        explosion.OneShot = true;
        explosion.Restart();
        explosion.Finished += explosion._on_finished;
        GetParent().AddChild(explosion);
        InvokeSaveNode();
        Hide();
    }

    public void InvokeSaveNode()
    {
        SaveNode?.Invoke(this);
    }

    public void BeforeSave()
    {
        Hide();   
        SavedLayer = CollisionLayer;
        SavedMask = CollisionMask;
        CollisionLayer = 0;
        CollisionMask = 0;
        CollisionShape3D?.SetDeferred(CollisionShape3D.PropertyName.Disabled, true);
        SetDeferred(Node.PropertyName.ProcessMode, (int)ProcessModeEnum.Disabled); 
    }

    public void BeforeRent()
    {
        CollisionLayer = SavedLayer;
        CollisionMask = SavedMask;
        //Node3D.SetDeferred("disabled", false);
        //Node3D.ProcessMode = ProcessModeEnum.Inherit;
        CollisionShape3D?.SetDeferred(CollisionShape3D.PropertyName.Disabled, false);
        SetDeferred(Node.PropertyName.ProcessMode, (int)ProcessModeEnum.Inherit);
    }
}
