namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcExitOrderBaseT
{
	public EPasserbyNpcExitOrderType Type { get; set; }

	public IPasserbyNpcExitOrderBaseT()
	{
		Type = EPasserbyNpcExitOrderType.NearSplineStartFirst;
	}
}
