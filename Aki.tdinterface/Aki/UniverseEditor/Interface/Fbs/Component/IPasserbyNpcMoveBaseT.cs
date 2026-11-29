namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcMoveBaseT
{
	public EPasserbyNpcMoveType Type { get; set; }

	public IPasserbyNpcMoveBaseT()
	{
		Type = EPasserbyNpcMoveType.Spline;
	}
}
