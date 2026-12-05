using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class StartMotorCruise : ActionParams
{
	private IStartMotorCruise Instance;

	private ISplineWayPoint? _StartPointCache;

	private bool _StartPointInited;

	private ISplineWayPoint? _EndPointCache;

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
			_StartPointCache = ISplineWayPoint.Create(Instance.StartPoint);
			return _StartPointCache;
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
			_EndPointCache = ISplineWayPoint.Create(Instance.EndPoint);
			return _EndPointCache;
		}
	}

	public virtual bool AllowSkip => Instance.AllowSkip;

	public static StartMotorCruise Create(IStartMotorCruise? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new StartMotorCruise
		{
			Instance = instance.Value
		};
	}
}
