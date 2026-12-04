using Godot;
using System;
using System.Collections.Generic;


public class Node3DModel
{
    public Node Parent { get; set; }
    public Vector3 Position { get; set; }

    public StringName Name { get; set; }

    public bool Visible { get; set; }
}


public interface ISavingNode : INode
{
    event Node3DPool.SaveNodeEventHandler SaveNode;

    void InvokeSaveNode();

    public void BeforeSave();

    public void BeforeRent();
}

public partial class Node3DPool : Node3D
{

    [Export]
    public int MinAmount { get; set; } = 5;

    [Export]
    public int InitNodeAmount { get; set; } = 20;

    [Export]
    public string Node3DPath { get; set; } = "res://Units/Base/Ship.tscn";

    PackedScene _Node3DScene;
    public Stack<ISavingNode> AvaiableNode3Ds { get; set; } = new();

    public delegate void SaveNodeEventHandler(ISavingNode node);

    public override void _Ready()
    {
        Visible = false;
        _Node3DScene = (PackedScene)ResourceLoader.Load(Node3DPath);
        foreach (var item in GetChildren())
        {
            if (item is ISavingNode Node3D)
            {
                Node3D.SaveNode += SaveNode3D;
                AvaiableNode3Ds.Push(Node3D);
            }
        }
        InitAmount(InitNodeAmount);
    }

    public Node GetNode(Node3DModel model)
    {
        return GetNode(model.Parent, model.Name);
    }

    public Node GetNode(Node parent, string name)
    {
        var Node3D = GetNode(parent);
        Node3D.Name = name;
        return Node3D;
    }

    public Node GetNode(Node parent)
    {
        if (AvaiableNode3Ds.Count - 1 <= 0)
        {
            InitAmount(MinAmount);
        }
        var Node3D = AvaiableNode3Ds.Pop();
        Tools.ReparentNode(Node3D.GetAsNode, parent);
        Node3D.BeforeRent();
        //Tools.ReparentNode(Node3D.GetAsNode, parent);
        
        return Node3D.GetAsNode;
    }

    public T GetNode<T>()
    {
        if (!AvaiableNode3Ds.TryPop(out var node))
        {
            InitAmount(MinAmount);

            if (!AvaiableNode3Ds.TryPop(out node))
            {
                throw new InvalidOperationException("No nodes available.");
            }
        }
        node.BeforeRent();
        return node is T typedNode
            ? typedNode
            : throw new InvalidCastException(
                $"Expected {typeof(T).Name}, but got {node.GetType().Name}.");
    }

    public void SaveNode3D(ISavingNode toSave)
    {
        Tools.ReparentNodeDeffered(toSave.GetAsNode, this);
        toSave.BeforeSave();
        AvaiableNode3Ds.Push(toSave);
    }

    void SaveNewNode3D(ISavingNode toSave)
    {
        AddChild(toSave.GetAsNode);
        toSave.BeforeSave();
        AvaiableNode3Ds.Push(toSave);
    }

    ISavingNode GetNewNode3D()
    {
        var Node3D = (ISavingNode)_Node3DScene.Instantiate();
        Node3D.SaveNode += SaveNode3D;
        return Node3D;
    }

    public void InitAmount(int amount = 1)
    {
        while (AvaiableNode3Ds.Count < amount)
                SaveNewNode3D(GetNewNode3D());
    }

    void UpdatePosition(Node3D Node3D, Vector3 position)
    {
        var transform = Node3D.Transform;
        transform.Origin = position;
        Node3D.Transform = transform;
    }

    public void ConnectSaveNode(ISavingNode node)
    {
        node.SaveNode -= SaveNode3D;
        node.SaveNode += SaveNode3D;
    }
}
