namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcExitTimingBaseT
{
	public EPasserbyNpcExitTimingType Type { get; set; }

	public IPasserbyNpcExitTimingBaseT()
	{
		Type = EPasserbyNpcExitTimingType.LiftStop;
	}
}
