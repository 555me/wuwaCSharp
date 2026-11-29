namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenGlobalTimeScaleT
{
	public ESetTimeScaleType Type { get; set; }

	public float TimeScale { get; set; }

	public float Duration { get; set; }

	public IOpenGlobalTimeScaleT()
	{
		Type = ESetTimeScaleType.Open;
		TimeScale = 0f;
		Duration = 0f;
	}
}
