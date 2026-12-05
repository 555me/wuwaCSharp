using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class StartRoadNetworkNavigation : ActionParams
{
	private IStartRoadNetworkNavigation Instance;

	private ISceneItemRoadNetworkNavigation? _TargetCache;

	private bool _TargetInited;

	private ISplineWayPoint? _StartCache;

	private bool _StartInited;

	private ISplineWayPoint? _EndCache;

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
			_TargetCache = ISceneItemRoadNetworkNavigation.Create(Instance.Target);
			return _TargetCache;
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
			_StartCache = ISplineWayPoint.Create(Instance.Start);
			return _StartCache;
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
			_EndCache = ISplineWayPoint.Create(Instance.End);
			return _EndCache;
		}
	}

	public static StartRoadNetworkNavigation Create(IStartRoadNetworkNavigation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new StartRoadNetworkNavigation
		{
			Instance = instance.Value
		};
	}
}
