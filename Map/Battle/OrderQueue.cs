using Godot;
using System;
using System.Collections.Generic;
using System.Text;

public partial class OrderQueue : Node
{
    public class Target
    {
        public Target(INode3D obj) { TargetNode = obj; Point = obj.Position; }
        public Target(Vector3 vector3, INode3D obj = default) { TargetNode = obj; Point = vector3; }
        public Vector3 Point { get; set; }

        public INode3D TargetNode { get; set; }

        StringBuilder _stringBuilder = new();

        public override string ToString()
        {
            _stringBuilder.Clear();
            _stringBuilder.AppendLine(base.ToString());
            _stringBuilder.AppendLine($"Point: {Point}");
            _stringBuilder.AppendLine(
                TargetNode == null
                    ? "TargetNode: null"
                    : $"TargetNode: {TargetNode.Name} {TargetNode.Position}");
            return _stringBuilder.ToString();
        }

    }  

    public Target currentTarget;  

    public delegate void AtTargetEventHandeler(INode3D node);

    public event AtTargetEventHandeler AtTarget;

    private Stack<Target> _targets = new Stack<Target>();
    public Stack<Target> Targets
    {
        get { return _targets; }
    }

    public bool HasTarget
    {
        get { return Targets.Count > 0; }
    }

    public int Count
    {
        get { return Targets.Count; }
    }
    
    public override void _Ready()
    {
        Name = "TargetManager";
        SetProcess(false);
    }

    public void SetTarget(Target Target)
    {
        _targets.Clear();
        currentTarget = Target;
        _targets.Push(currentTarget);
    }

    public void AddTarget(Target Target){
        if(!HasTarget){
            SetTarget(Target);
        }else{
            _targets.Push(Target);
        }
    }

    public void AddTarget(Vector3 Target){
        AddTarget(new Target(Target));
    }

    public void NextTarget(){
        if(_targets.Count > 1){
            AtTarget?.Invoke(currentTarget.TargetNode);
            _targets.Pop();
            currentTarget = _targets.Peek();
        }else{
            ClearTargets();
            currentTarget = default(Target);
        }
    }


    public void ClearTargets()
    {
        currentTarget = default(Target);
        _targets.Clear();
    }
}
