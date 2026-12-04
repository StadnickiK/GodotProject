using Godot;
using System;
using System.Collections.Generic;

public partial class Shield : Area3D, IUpdateStat, IDamagable, ISavingNode
{
    MeshInstance3D MeshInstance3D { get; set; }

    CollisionShape3D CollisionShape3D { get; set; }

    SphereShape3D sphereShape3D;

    SphereMesh sphereMesh;
    [Export]
    private float radius = 5;

    public event Node3DPool.SaveNodeEventHandler SaveNode;


    public float Radius { get => radius; set { radius = value; UpdateRadius(value); } }

    public StatManager StatManager { get; set; }

    public Node GetAsNode {get { return this; }}

    public CollisionObject3D GetAsSpecificNode {get { return this; }}

    Node INode.GetAsNode => GetAsNode;

    public Godot.Collections.Array<string> StatNames { get; set; }
    public System.Collections.Generic.Dictionary<string, IStat> Stats { get; set; }
    public uint SavedLayer { get; private set; }
    public uint SavedMask { get; private set; }

    public override void _Ready()
    {
        MeshInstance3D = GetNode<MeshInstance3D>("MeshInstance3D");
        CollisionShape3D = GetNode<CollisionShape3D>("CollisionShape3D");
        sphereShape3D = (SphereShape3D)CollisionShape3D.Shape;
        sphereMesh = MeshInstance3D.Mesh as SphereMesh;
    }

    public void UpdateRadius(float value)
    {
        sphereShape3D.Radius = value;
        UpdateMesh(value);

    }

    void UpdateMesh(float value)
    {
        sphereMesh.Radius = value;
        sphereMesh.Height = value * 2;
    }

    public void UpdateStat(IStat s)
    {
        switch (s.Name)
        {
            case GlobalStatNames.Shield:
            var stat = (IStat<float>)s;
            UpdateShield(stat);
            break;
        }
    }

    void UpdateShield(IStat<float> stat)
    {
        if ((stat.CurrentValue <= 0 && !stat.HasMinValue) || (stat.CurrentValue < stat.MinValue && stat.HasMinValue))
        {
            Visible = false;
            ProcessMode = ProcessModeEnum.Disabled;
        }else
        {
            Visible = true;
            ProcessMode = ProcessModeEnum.Inherit;
        }
    }

    public void InitShield(StatManager statManager)
    {
        StatManager = statManager;
        UpdateShield(statManager.GetStat<float>(GlobalStatNames.Shield));
    }

    public void Damage()
    {
        throw new NotImplementedException();
    }

    public void BeforeSave()
    {
        Visible = false;
        SavedLayer = CollisionLayer;
        SavedMask = CollisionMask;
        CollisionLayer = 0;
        CollisionMask = 0;
        CollisionShape3D?.SetDeferred(CollisionShape3D.PropertyName.Disabled, true);
        SetDeferred(Node.PropertyName.ProcessMode, (int)ProcessModeEnum.Disabled);
        
    }

    public void BeforeRent()
    {
        Visible = true;
        CollisionLayer = SavedLayer;
        CollisionMask = SavedMask;
        CollisionShape3D?.SetDeferred(CollisionShape3D.PropertyName.Disabled, false);
        SetDeferred(Node.PropertyName.ProcessMode, (int)ProcessModeEnum.Inherit);
    }

    public void InvokeSaveNode()
    {
        SaveNode?.Invoke(this);
    }

}
