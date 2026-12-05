using Godot;

[Tool, GlobalClass]
public partial class PickRoamPoint : BTAction
{
    [Export] public float RoamRadius = 15f;

    private Node3D _body;
    private Vector3 _home;
    private readonly RandomNumberGenerator _rng = new();

    public override void _Setup()
    {
        _body = (Node3D)Agent;
        _home = _body.GlobalPosition;
        _rng.Randomize();
    }

    public override string _GenerateName() => "PickRoamPoint";

    public override Status _Tick(double delta)
    {
        Blackboard.SetVar("reacted", false);
        Rid map = _body.GetWorld3D().NavigationMap;

        // Map not synchronized yet: try again next tick
        if (NavigationServer3D.MapGetIterationId(map) == 0)
            return Status.Running;

        float angle = _rng.RandfRange(0f, Mathf.Tau);
        float dist = _rng.RandfRange(RoamRadius * 0.3f, RoamRadius);
        Vector3 candidate = _home + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * dist;

        Vector3 point = NavigationServer3D.MapGetClosestPoint(
            _body.GetWorld3D().NavigationMap, candidate);

        Blackboard.SetVar("roam_point", point);
        return Status.Success;
    }
}