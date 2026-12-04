using Godot;
using System;
using System.Drawing;
using System.Text;

public partial class Unit3dDebug : Label3D
{
	
	Unit3D Unit { get; set; }

	GenericStateMachine<IMovable3D> StateMachine { get; set; }

	[Export]
	public float BottomMargin { get; set; } = 10;

	[Export]
	public double UpdateTime { get; set; } = 1;

	StringBuilder stringBuilder = new();

	double time = 0;

	public void Initialize(Unit3D unit3D, GenericStateMachine<IMovable3D> stateMachine )
	{
		Unit = unit3D;
		UpdatePosition(unit3D);
		StateMachine = stateMachine;
	}

	public void UpdatePosition(Unit3D unit3D)
	{
		Position = Vector3.Up * (unit3D.GetUnitSize().Y/2 + BottomMargin + GetAabb().Size.Y / 2);
	}

	public void Update()
	{
		stringBuilder.Clear();
		stringBuilder.AppendLine($"Name: {Unit.Name} \nPosition: {Unit.Position} \nVelocity: {Unit.Velocity} \nAngular velocity: {Unit.AngularVelocity}");
		stringBuilder.AppendLine(
			Unit.OrderQueue.currentTarget == null
				? "Target: null"
				: $"Target: {Unit.OrderQueue.currentTarget}");
		stringBuilder.AppendLine(Unit.NavAgent3D.ToString());	
		stringBuilder.AppendLine(Unit.NavObstacle3D.ToString());	
		stringBuilder.AppendLine($"State: {StateMachine.CurrentState}");
		Text = stringBuilder.ToString();
		UpdatePosition(Unit);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(StateMachine != null && Unit != null && Visible)
		{
			if(time >= UpdateTime)
			{
				Update();
				time = 0;
			}
			time += delta;
		}
	}

    public override void _Input(InputEvent @event)
    {
        if (Input.IsActionJustReleased("UnitDebug"))
		{	
			//ProcessMode = Visible == true ? ProcessModeEnum.Disabled : ProcessModeEnum.Inherit;
			Visible = !Visible;
		}
    }
	
}
