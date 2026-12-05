using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcSplineMove : IPasserbyNpcMoveBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IPasserbyNpcSplineMove? FbInstance;

	protected new IPasserbyNpcSplineMove_SetValue? PocoInterface;

	private List<IPasserbyNpcSpline> _RoutesCache;

	private bool _RoutesInited;

	public override EPasserbyNpcMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcMoveType.Spline;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IPasserbyNpcSpline> Routes
	{
		get
		{
			if (_RoutesInited)
			{
				return _RoutesCache;
			}
			_RoutesInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IPasserbyNpcSpline> routes = FbInstance.Routes;
				if (routes != null)
				{
					_RoutesCache = new List<IPasserbyNpcSpline>(routes.Count);
					for (int i = 0; i < routes.Count; i++)
					{
						_RoutesCache.Add(IPasserbyNpcSpline.Create(routes[i]));
					}
				}
			}
			else
			{
				_RoutesCache = PocoInterface?.Routes;
			}
			return _RoutesCache;
		}
		set
		{
			GetOrCreatePoco().Routes = value;
			_RoutesInited = false;
		}
	}

	private IPasserbyNpcSplineMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcSplineMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcSplineMove_SetValue());
	}

	public static IPasserbyNpcSplineMove Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcSplineMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcSplineMove
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcSplineMove CreateFromSetValue(IPasserbyNpcSplineMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcSplineMove
		{
			PocoInterface = value
		};
	}

	public new IPasserbyNpcSplineMove_SetValue ToSetValue()
	{
		return new IPasserbyNpcSplineMove_SetValue
		{
			Type = Type,
			Routes = Routes
		};
	}
}
