using Godot;

[GlobalClass]
public partial class PointWell : Resource
{
    [Signal] public delegate void ValueChangedEventHandler(float current, float max);

    [Export] public float Current { get; private set; }
    [Export] public float Max { get; private set; } = 1;

    public bool IsFull => Mathf.IsEqualApprox(Current, Max);
    public float Ratio => Max <= 0 ? 0 : Current / Max;

    public PointWell() { }

    public PointWell(float current, float max)
    {
        Max = Mathf.Max(1, max);
        Current = Mathf.Clamp(current, 0, Max);
    }

    public void SetMax(float newMax, bool keepRatio = false)
    {
        if (newMax < 1) return;
        float ratio = Ratio;
        Max = newMax;
        Current = keepRatio ? Max * ratio : Mathf.Min(Current, Max);
        EmitSignal(SignalName.ValueChanged, Current, Max);
    }

    // For save restoration only. Normal gameplay goes through Increase/Reduce.
    public void SetCurrent(float newCurrent)
    {
        Current = Mathf.Clamp(newCurrent, 0, Max);
        EmitSignal(SignalName.ValueChanged, Current, Max);
    }

    public void Reduce(float amount) => SetCurrent(Current - amount);
    public void Increase(float amount) => SetCurrent(Current + amount);
}