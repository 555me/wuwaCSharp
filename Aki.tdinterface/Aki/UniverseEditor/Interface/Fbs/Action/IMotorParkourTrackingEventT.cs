using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorParkourTrackingEventT
{
	public ETrackingEventType Type { get; set; }

	public EMotorParkourPhase MotorParkourPhase { get; set; }

	public TVarRefUnion MotorParkourScoreVarRef { get; set; }

	public IMotorParkourTrackingEventT()
	{
		Type = ETrackingEventType.EasterEgg;
		MotorParkourPhase = EMotorParkourPhase.Start;
		MotorParkourScoreVarRef = null;
	}
}
