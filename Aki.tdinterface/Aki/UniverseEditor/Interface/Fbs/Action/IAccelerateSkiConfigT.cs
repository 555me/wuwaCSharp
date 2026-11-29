namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAccelerateSkiConfigT
{
	public ESkiConfig Type { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public int Duration { get; set; }

	public int LimitSpeed { get; set; }

	public int Acceleration { get; set; }

	public int InstantSpeed { get; set; }

	public byte NullMask { get; set; }

	public IAccelerateSkiConfigT()
	{
		Type = ESkiConfig.Open;
		Target = null;
		Duration = 0;
		LimitSpeed = 0;
		Acceleration = 0;
		InstantSpeed = 0;
		NullMask = 0;
	}
}
