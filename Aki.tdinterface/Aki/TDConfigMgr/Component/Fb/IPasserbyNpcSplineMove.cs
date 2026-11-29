using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcSplineMove : IPasserbyNpcMoveBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcSplineMove Instance;

	private List<IPasserbyNpcSpline> _RoutesCache;

	private bool _RoutesInited;

	public override EPasserbyNpcMoveType Type => (EPasserbyNpcMoveType)Instance.Type;

	public virtual List<IPasserbyNpcSpline> Routes
	{
		get
		{
			if (_RoutesInited)
			{
				return _RoutesCache;
			}
			_RoutesInited = true;
			int routesLength = Instance.RoutesLength;
			_RoutesCache = new List<IPasserbyNpcSpline>(routesLength);
			for (int i = 0; i < routesLength; i++)
			{
				_RoutesCache.Add(IPasserbyNpcSpline.Create(Instance.Routes(i)));
			}
			return _RoutesCache;
		}
	}

	public static IPasserbyNpcSplineMove Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcSplineMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcSplineMove
		{
			Instance = instance.Value
		};
	}
}
