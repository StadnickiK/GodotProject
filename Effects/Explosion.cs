using Godot;
using System;

public partial class Explosion : GpuParticles3D, ISavingNode
{

    [Export]
    public float SizeMultiplier { get; set; } = 1;

    public Node GetAsNode {get; set; }


    public event Node3DPool.SaveNodeEventHandler SaveNode;

    ParticleProcessMaterial particleProcessMaterial;
    SphereMesh sphereMesh;

    public override void _Ready()
    {
        base._Ready();
        particleProcessMaterial = (ParticleProcessMaterial)ProcessMaterial;
        sphereMesh = (SphereMesh)DrawPass1;
        // OneShot = true;
        // Finished += _on_finished;
        // Restart();

        // Emitting = true;

    }

    public void UpdateSize(float sizeMultiplier)
    {
        particleProcessMaterial.EmissionSphereRadius *= sizeMultiplier;
        ProcessMaterial = particleProcessMaterial;
        sphereMesh.Radius *= sizeMultiplier;
        sphereMesh.Height *= sizeMultiplier;
        DrawPass1 = sphereMesh;
    }



    public void InvokeSaveNode()
    {
        SaveNode?.Invoke(this);
    }


    public void _on_finished()
    {
        QueueFree();
    }

    public void BeforeSave()
    {
        Hide();
        SetDeferred(Node.PropertyName.ProcessMode, (int)ProcessModeEnum.Disabled);   
    }

    public void BeforeRent()
    {
        SetDeferred(Node.PropertyName.ProcessMode, (int)ProcessModeEnum.Inherit);
    }

}
