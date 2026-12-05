namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcLiftMoveBaseT
{
	public EPasserbyNpcLiftMoveType Type { get; set; }

	public IPasserbyNpcLiftMoveBaseT()
	{
		Type = EPasserbyNpcLiftMoveType.RideLiftLeaveOnArrival;
	}
}
