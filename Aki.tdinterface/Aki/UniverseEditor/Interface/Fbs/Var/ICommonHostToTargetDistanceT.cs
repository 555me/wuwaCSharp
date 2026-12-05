namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ICommonHostToTargetDistanceT
{
	public ESystemVarName Type { get; set; }

	public IPosAT Pos { get; set; }

	public EDistanceMeasureMode DistanceMeasureMode { get; set; }

	public ICommonHostToTargetDistanceT()
	{
		Type = ESystemVarName.CommonHotFixVar;
		Pos = null;
		DistanceMeasureMode = EDistanceMeasureMode.Horizontal;
	}
}
