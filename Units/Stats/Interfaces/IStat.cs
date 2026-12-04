using Godot;
using System;

public interface IStat : INode
{
    public enum StatVisibility
    {
        Hidden,
        Visible
    }

    public int Index { get; set; }

    public StatVisibility Visibility { get; set; } 

    public delegate void StatChangedEventHandler(IStat stat);
    public event StatChangedEventHandler StatChanged;

    Type ValueType { get; }

    public object GetValue();

    public object GetMax();

    public object GetMin();

    IStat CloneStat();

    void Copy(IStat source);

    string ToString();
    void AddModifier(IStatModifier modifier);
    void RemoveModifier(IStatModifier modifier);
}
