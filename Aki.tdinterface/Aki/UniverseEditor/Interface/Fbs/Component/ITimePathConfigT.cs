namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimePathConfigT
{
	public float TotalTime { get; set; }

	public string TimePathCurve { get; set; }

	public ITimePathConfigT()
	{
		TotalTime = 0f;
		TimePathCurve = null;
	}
}
