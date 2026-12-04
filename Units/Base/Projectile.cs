using Godot;

public partial class Projectile : Area3D, IProjectile, ISavingNode
{
    public IDamagable Source { get; set; }

    public event IProjectile.DamageEventHandler Damage;
    public event Node3DPool.SaveNodeEventHandler SaveNode;

    public CollisionObject3D CollisionObject3D { get; set; }

    CollisionShape3D CollisionShape3D { get; set; }

    public MeshInstance3D MeshInstance3D { get; set; }

    uint SavedLayer = 0;
    uint SavedMask = 0;

    [Export]
    public int TopVelocity { get; set; } = 10;

    [Export]
    public double Lifetime { get; set; } = 60;

    double time = 0;

    public Node GetAsNode { get { return this; }}

    public Vector3 LinearVelocity { get; private set; }

    public override void _Ready()
    {
        MeshInstance3D = GetNode<MeshInstance3D>("MeshInstance3D");
        CollisionShape3D = GetNode<CollisionShape3D>("CollisionShape3D");
    }



    public void Shoot(Vector3 from, Vector3 to, Vector3 direction)
    {
        LinearVelocity = (to - from).Normalized() * TopVelocity;
        LookAt(to);
        Show();
    }

    public void UpdateSource(IDamagable damagable)
    {
        Source = damagable;
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        GlobalPosition += LinearVelocity;
        //MoveAndCollide(LinearVelocity);
        if (time > Lifetime){
            InvokeSaveNode();
        }
        time += delta;
    }

    public void Shoot(Vector3 from, ITargetable to, Vector3 direction, Vector3 Spread)
    {
        LinearVelocity = (to.GlobalPosition - from).Normalized() * TopVelocity;
        LookAt(to.GlobalPosition);
        Show();
    }

    public void InvokeSaveNode()
    {
        time = 0;
        SaveNode?.Invoke(this);
    }

    public void BeforeSave()
    {
        Hide();   
        SavedLayer = CollisionLayer;
        SavedMask = CollisionMask;
        CollisionLayer = 0;
        CollisionMask = 0;
        SetDeferred(Node.PropertyName.ProcessMode, (int)ProcessModeEnum.Disabled); 
        CollisionShape3D?.SetDeferred(CollisionShape3D.PropertyName.Disabled, true);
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

    public void _on_body_entered(Node node)
    {
        if(node != Source && node != CollisionObject3D)
        {
            if (node is IDamagable damagable)
            {
                Damage?.Invoke(Source, damagable);
            }
            Hide();
            time = Lifetime + 1;
            //InvokeSaveNode();
        }
    }

}
