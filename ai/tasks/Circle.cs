using Godot;

[Tool]
[GlobalClass]
public partial class Circle : BTAction
{
	[Export] public float CircleRadius = 5f;
	[Export] public float CircleSpeed = 2f;

	private HostileMovement _body;

	public override string _GenerateName() => "Circle";

	public override void _Setup()
	{
		_body = (HostileMovement)Agent;
		
	}

	public override void _Enter()
	{
	}

	public override void _Exit()
	{
	}

	public override Status _Tick(double delta)
	{
		return Status.Success;
	}
}
