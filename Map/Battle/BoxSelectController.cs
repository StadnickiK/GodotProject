using Godot;
using System;
using System.Collections.Generic;

public partial class BoxSelectController : Node2D
{
    bool Selecting { get; set; } = false;
    private Vector2 DragStart { get; set; }
    private Rect2 SelectBox { get; set; }

    public HashSet<IUnit3D> LocalUnits { get; set; }

    public UnitDragHandler unitDragHandler { get; set; }

    Camera3D camera3D;

    ColorProviderSingleton Colors;

    public override void _Ready()
    {
        SetProcessInput(false);
        Colors = ColorProviderSingleton.Instance;
    }

    public override void _UnhandledInput(InputEvent inputEvent)
    {
        if(!unitDragHandler.Drag)
            if (inputEvent is InputEventMouseButton mouseButton &&
                mouseButton.ButtonIndex == MouseButton.Left)
            {
                if (mouseButton.Pressed)
                {
                    Selecting = true;
                    //SelectUnits();
                    DragStart = mouseButton.Position;
                }
                else
                {
                    Selecting = false;
                    if (DragStart.IsEqualApprox(mouseButton.Position)) SelectBox = new Rect2(mouseButton.Position, Vector2.Zero);
                    SelectUnits();
                    QueueRedraw();
                }
            }
            else if (Selecting && inputEvent is InputEventMouseMotion mouseMotion)
            {
                DrawBox(mouseMotion.Position);
                SelectUnits();
                QueueRedraw();
            }
    }

    void DrawBox(Vector2 Position)
    {
        var xMin = Mathf.Min(DragStart.X, Position.X);
        var yMin = Mathf.Min(DragStart.Y, Position.Y);
        SelectBox = new Rect2(
            xMin,
            yMin,
            Mathf.Max(DragStart.X, Position.X) - xMin,
            Mathf.Max(DragStart.Y, Position.Y) - yMin
        );
    }

    public override void _Draw()
    {
        if (Selecting)
        {
            DrawRect(SelectBox, Colors.FillColor);
            DrawRect(SelectBox, Colors.OutlineColor, false, 2f);
        }
    }

    private void SelectUnits()
    {
        foreach (var unit in LocalUnits)
        {
            if (unit.Controller.IsLocal)
            {
                camera3D = GetViewport().GetCamera3D();
                var screenPos = camera3D.UnprojectPosition(unit.GlobalPosition);
                var size = unit.GetUnitSize();

                var unitRect = new Rect2(
                    screenPos - new Vector2(size.X, size.Z) / 2,
                    new Vector2(size.X, size.Z)
                );

                if (SelectBox.Intersects(unitRect))
                    unit.InputController?.AddUnitInvoke();
                else
                    unit.InputController?.DeselectUnitInvoke();
            }
        }
    }
}
