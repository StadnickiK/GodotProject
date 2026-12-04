using Godot;
using System;
using System.Collections.Generic;

public partial class Turret : CharacterBody3D, IStatManager
{
    private VelocityController velocityController = null;

    public ProjectileFactory ProjectileFactory { get; set; }

    public List<MeshInstance3D> Barrels { get; set; } = new List<MeshInstance3D>();

    public Godot.Collections.Array<string> Projectiles { get; set; } = new Godot.Collections.Array<string>() {"Laser"};

    public MeshInstance3D TurretMesh { get; set; }

    public ITargetable Target { get; set; }

    public IDamagable Source { get; set; }

    Vector3 IdleRotation = Vector3.Zero;

    public Node3D TransformParent { get; set; }

    public StatManager StatManager { get; set; }

    public int Index { get; set; }

    public double Reload { get; set; } = 5;

    public float Tolerance { get; set; }

    public Vector2 HorizontalGuidance { get; set; } = new Vector2(-45,45);
   
    public Vector2 VerticalGuidance { get; set; } = new Vector2(-45,45);

    Vector2 Spread { get; set; } = new Vector2( 0, 0);

    double currentTime = 0;

    public TurretState State { get; set; } = TurretState.Idle;
    public VelocityController VelocityController { get => velocityController; private set => velocityController = value; }

    Vector3 AngularVelocity;

    public enum TurretState
    {
        Idle,
        Tracking,
        Shoot,
        Reset
    }

    protected void ResetVelocity()
    {
        Velocity = Vector3.Zero;
        // AngularVelocity = Vector3.Zero;
        // Sleeping = true;
    }

    protected Vector3 DirToTarget(){
        return GlobalTransform.Origin.DirectionTo(Target.GlobalPosition);
    }

    void Shoot(){
        foreach (var item in Barrels)
        {
            var size = item.GetAabb().Size * Vector3.Forward;
            var spread = Tools.CalculateSpread(item.GlobalPosition + size, Target.GlobalPosition, Spread, StatManager.GetStat<float>(GlobalStatNames.Range).CurrentValue);
            var projectile = ProjectileFactory.GetProjectile(Projectiles[0], item.GlobalPosition + size, Target, Vector3.Zero, new Vector3(spread.X, spread.Y, 0));
            projectile.CollisionObject3D = this;
            projectile.Source = Source;
            projectile.Show();
            currentTime = 0;
            // var transform = projectile.Transform;
            //var dir = DirToTarget();
            //projectile.Shoot(item.GlobalPosition, Target, dir);
        }
        //transform.Origin = Barrel.GlobalTransform.Origin + 1.2f*Scale.Z*dir;
        //projectile.Transform = transform;
        //projectiles.AddChild(projectile);
        
    }

    protected virtual void FireControl(double delta)
    {
        if (currentTime >= Reload)
        {
            if(Target != null) 
                Shoot();
            currentTime = 0;
        }
        else
        {
            currentTime += delta;
        }
    }

    // public void _IntegrateForces(PhysicsDirectBodyState3D state){

    //     if(OrderQueue.HasTarget){
    //         Vector3 targetPos = OrderQueue.currentTarget.GlobalTransform.Origin;
    //         if(targetPos != Vector3.Zero){
    //             UpdateYrotation(state, targetPos);
    //             UpdateMuzzle(targetPos);
    //         }else{
    //             Sleeping = true;
    //         }
    //     }
    // }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        GetNodes();
        ProjectileFactory = ProjectileFactory.Instance;
    }

    void GetNodes()
    {
        VelocityController = GetNode<VelocityController>("VelocityController");
        StatManager = GetNode<StatManager>("StatManager");
        //_ConnectSignal();
        TurretMesh = GetNode<MeshInstance3D>("TurretMesh");
    }

    public void Initialize(TurretData t, TurretModel model, string name, IDamagable damagable)
    {
        Name = name;
        TurretMesh.Mesh = t.Body.Mesh;
        Transform = t.Body.Transform;
        StatManager.CloneStats(model);
        VelocityController.Initialize(StatManager);
        Reload = StatManager.GetStat<float>(GlobalStatNames.Reload).CurrentValue;
        HorizontalGuidance = StatManager.GetStat<Vector2>(GlobalStatNames.HorizontalGuidance).CurrentValue;
        VerticalGuidance = StatManager.GetStat<Vector2>(GlobalStatNames.VerticalGuidance).CurrentValue;
        var s = StatManager.GetStatOrNull<Vector2>(GlobalStatNames.Spread);
        Spread = s != null ? s.CurrentValue : Spread;
        Tolerance = VelocityController.Stats[GlobalStatNames.RotationTolerance].CurrentValue;
        Projectiles = model.Projectiles;
        Source = damagable;
        foreach (var Barrel in t.Barrels)
        {
            var meshInstance = new MeshInstance3D();
            meshInstance.Mesh = Barrel.Mesh;
            meshInstance.Transform = Barrel.Transform;
            AddChild(meshInstance);
            Barrels.Add(meshInstance);
            // Batteries.Add(meshInstance);
        }
        TransformParent = TransformParent;
    }
    
    void ResetYrotation(Vector3 targetPos, double delta){
        float angleY = VelocityController.GetAngleYToTarget(GlobalTransform, targetPos);;
        if(angleY > Tolerance || angleY < -Tolerance ){
            if(State == TurretState.Shoot) State = TurretState.Tracking;
            Rotate(targetPos, delta);
        }else{
            ResetVelocity();
            UpdateState();
        }
    }

    void Rotate(Vector3 targetPos, double delta)
    {
        AngularVelocity = VelocityController.GetAngularVelocity(GlobalTransform, targetPos) * (float)delta;
        Rotation += AngularVelocity * Vector3.Up;
        RotateBarrels(AngularVelocity);
    }

    void RotateBarrels(Vector3 velocity)
    {
        foreach (var item in Barrels)
        {
            item.Rotation += AngularVelocity * Vector3.Right;
        }
    }

    void TrackingYrotation(Vector3 targetPos, double delta){
        float angleY = VelocityController.GetAngleYToTarget(GlobalTransform, targetPos);
        if(angleY > Tolerance|| angleY < -Tolerance ){
            Rotate(targetPos, delta);
            if(State == TurretState.Shoot) State = TurretState.Tracking;
            // Rotation += _velocityController.GetAngularVelocity(GlobalTransform, targetPos, -_velocityController.Forward) * (float)delta;
        }else{
            ResetVelocity();
            UpdateState();
        }
    }

    void UpdateState()
    {
        switch (State)
            {
                case TurretState.Reset:
                    State = TurretState.Idle;
                    break;
                case TurretState.Tracking:
                    State = TurretState.Shoot;
                    break;
            }
    }

    public void UpdateTarget(ITargetable targetable)
    {
        if(Tools.IsTargetWithinGuidance(HorizontalGuidance, VerticalGuidance, this, targetable.Position))
        {
            Target = targetable;
            State = TurretState.Tracking;
        }
        
    }

    public void ResetTarget()
    {
        Target = null;
        State = TurretState.Reset;
    }

    void UpdateMuzzle(Vector3 targetPos){
        // float angle = _velocityController.GetAngleToTargetOnXAxis(Barrel.GlobalTransform, targetPos); 
        // GD.Print(angle);
        // if(angle > 0.1f || angle < -0.1f ){
        //     if(Barrel != null){
        //         if(angle<Math.PI && angle > -Math.PI)
        //             Barrel.Rotation += new Vector3(angle/10,0,0);
        //     }
        // }
    }
    //  // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        switch (State)
        {   
            case TurretState.Tracking:
                TrackingYrotation(Target.GlobalPosition, delta);
                break;
            case TurretState.Reset:
                Vector3 locallyRotated = Transform.Basis * VelocityController.Forward * 10;

                // Then rotate by parent rotation
                Vector3 worldOffset = TransformParent.GlobalTransform.Basis * locallyRotated;

                Vector3 worldPosition = TransformParent.GlobalPosition + worldOffset;

                ResetYrotation(worldPosition, delta);
            break;
            default:
                break;
        }
        if(State == TurretState.Shoot && currentTime >= Reload) 
            Shoot();    
        else
            currentTime += delta;
    }
}
