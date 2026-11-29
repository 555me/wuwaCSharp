namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcLiftStopExitTimingT
{
	public EPasserbyNpcExitTimingType Type { get; set; }

	public IPasserbyNpcIntervalExitT IntervalExit { get; set; }

	public IPasserbyNpcLiftStopExitTimingT()
	{
		Type = EPasserbyNpcExitTimingType.LiftStop;
		IntervalExit = null;
	}
}
