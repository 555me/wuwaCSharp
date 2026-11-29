using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class StartMotorCruise : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.StartMotorCruise? FbInstance;

	protected StartMotorCruise_SetValue? PocoInterface;

	private ISplineWayPoint _StartPointCache;

	private bool _StartPointInited;

	private ISplineWayPoint _EndPointCache;

	private bool _EndPointInited;

	public virtual ISplineWayPoint StartPoint
	{
		get
		{
			if (_StartPointInited)
			{
				return _StartPointCache;
			}
			_StartPointInited = true;
			if (FbInstance != null)
			{
				_StartPointCache = ISplineWayPoint.Create(FbInstance.StartPoint);
			}
			else
			{
				_StartPointCache = PocoInterface?.StartPoint;
			}
			return _StartPointCache;
		}
		set
		{
			GetOrCreatePoco().StartPoint = value;
			_StartPointInited = false;
		}
	}

	public virtual ISplineWayPoint EndPoint
	{
		get
		{
			if (_EndPointInited)
			{
				return _EndPointCache;
			}
			_EndPointInited = true;
			if (FbInstance != null)
			{
				_EndPointCache = ISplineWayPoint.Create(FbInstance.EndPoint);
			}
			else
			{
				_EndPointCache = PocoInterface?.EndPoint;
			}
			return _EndPointCache;
		}
		set
		{
			GetOrCreatePoco().EndPoint = value;
			_EndPointInited = false;
		}
	}

	public virtual bool AllowSkip
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AllowSkip;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.AllowSkip;
		}
		set
		{
			GetOrCreatePoco().AllowSkip = value;
		}
	}

	private StartMotorCruise_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("StartMotorCruise 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new StartMotorCruise_SetValue());
	}

	public static StartMotorCruise Create(Aki.TDConfigMgr.Action.Fb.StartMotorCruise? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new StartMotorCruise
		{
			FbInstance = instance
		};
	}

	public static StartMotorCruise CreateFromSetValue(StartMotorCruise_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new StartMotorCruise
		{
			PocoInterface = value
		};
	}

	public StartMotorCruise_SetValue ToSetValue()
	{
		return new StartMotorCruise_SetValue
		{
			StartPoint = StartPoint,
			EndPoint = EndPoint,
			AllowSkip = AllowSkip
		};
	}
}
