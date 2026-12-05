using Godot;

[Tool]
[GlobalClass]
public partial class MyAction : BTAction
{
    public override Status _Tick(double delta)
    {
        return Status.Success;
    }
}