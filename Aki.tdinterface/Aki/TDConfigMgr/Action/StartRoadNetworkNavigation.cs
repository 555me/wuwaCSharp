using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class StartRoadNetworkNavigation : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.StartRoadNetworkNavigation? FbInstance;

	protected StartRoadNetworkNavigation_SetValue? PocoInterface;

	private ISceneItemRoadNetworkNavigation _TargetCache;

	private bool _TargetInited;

	private ISplineWayPoint _StartCache;

	private bool _StartInited;

	private ISplineWayPoint _EndCache;

	private bool _EndInited;

	public virtual ISceneItemRoadNetworkNavigation Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			if (FbInstance != null)
			{
				_TargetCache = ISceneItemRoadNetworkNavigation.Create(FbInstance.Target);
			}
			else
			{
				_TargetCache = PocoInterface?.Target;
			}
			return _TargetCache;
		}
		set
		{
			GetOrCreatePoco().Target = value;
			_TargetInited = false;
		}
	}

	public virtual ISplineWayPoint Start
	{
		get
		{
			if (_StartInited)
			{
				return _StartCache;
			}
			_StartInited = true;
			if (FbInstance != null)
			{
				_StartCache = ISplineWayPoint.Create(FbInstance.Start);
			}
			else
			{
				_StartCache = PocoInterface?.Start;
			}
			return _StartCache;
		}
		set
		{
			GetOrCreatePoco().Start = value;
			_StartInited = false;
		}
	}

	public virtual ISplineWayPoint End
	{
		get
		{
			if (_EndInited)
			{
				return _EndCache;
			}
			_EndInited = true;
			if (FbInstance != null)
			{
				_EndCache = ISplineWayPoint.Create(FbInstance.End);
			}
			else
			{
				_EndCache = PocoInterface?.End;
			}
			return _EndCache;
		}
		set
		{
			GetOrCreatePoco().End = value;
			_EndInited = false;
		}
	}

	private StartRoadNetworkNavigation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("StartRoadNetworkNavigation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new StartRoadNetworkNavigation_SetValue());
	}

	public static StartRoadNetworkNavigation Create(Aki.TDConfigMgr.Action.Fb.StartRoadNetworkNavigation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new StartRoadNetworkNavigation
		{
			FbInstance = instance
		};
	}

	public static StartRoadNetworkNavigation CreateFromSetValue(StartRoadNetworkNavigation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new StartRoadNetworkNavigation
		{
			PocoInterface = value
		};
	}

	public StartRoadNetworkNavigation_SetValue ToSetValue()
	{
		return new StartRoadNetworkNavigation_SetValue
		{
			Target = Target,
			Start = Start,
			End = End
		};
	}
}
