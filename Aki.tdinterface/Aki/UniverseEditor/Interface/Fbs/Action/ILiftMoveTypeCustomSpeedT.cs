namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiftMoveTypeCustomSpeedT
{
	public ELiftMoveType Type { get; set; }

	public float TotalTime { get; set; }

	public string TimePathCurve { get; set; }

	public ILiftMoveTypeCustomSpeedT()
	{
		Type = ELiftMoveType.Default;
		TotalTime = 0f;
		TimePathCurve = null;
	}
}
