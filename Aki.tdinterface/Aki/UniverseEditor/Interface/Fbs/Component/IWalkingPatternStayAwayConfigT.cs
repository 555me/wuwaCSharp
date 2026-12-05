namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWalkingPatternStayAwayConfigT
{
	public int SplineDistance { get; set; }

	public int StayAwayTime { get; set; }

	public byte NullMask { get; set; }

	public IWalkingPatternStayAwayConfigT()
	{
		SplineDistance = 0;
		StayAwayTime = 0;
		NullMask = 0;
	}
}
