namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcLiftMoveT
{
	public EPasserbyNpcMoveType Type { get; set; }

	public IPasserbyNpcRideLiftLeaveOnArrivalMoveT NpcLiftConfig { get; set; }

	public IPasserbyNpcLiftMoveT()
	{
		Type = EPasserbyNpcMoveType.Spline;
		NpcLiftConfig = null;
	}
}
