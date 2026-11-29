using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcSplineMoveT
{
	public EPasserbyNpcMoveType Type { get; set; }

	public List<IPasserbyNpcSplineT> Routes { get; set; }

	public IPasserbyNpcSplineMoveT()
	{
		Type = EPasserbyNpcMoveType.Spline;
		Routes = null;
	}
}
