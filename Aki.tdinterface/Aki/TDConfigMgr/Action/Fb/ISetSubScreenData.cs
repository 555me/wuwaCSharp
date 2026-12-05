using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetSubScreenData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetSubScreenData Instance;

	private Aki.TDConfigMgr.Action.IScreenType _TargetScreenCache;

	private bool _TargetScreenInited;

	private ISubScreenConfig? _TargetSubScreenConfigCache;

	private bool _TargetSubScreenConfigInited;

	private ISubScreenTransition? _TransitionCache;

	private bool _TransitionInited;

	public virtual Aki.TDConfigMgr.Action.IScreenType TargetScreen
	{
		get
		{
			if (_TargetScreenInited)
			{
				return _TargetScreenCache;
			}
			_TargetScreenInited = true;
			_TargetScreenCache = ActionReadHelper.ReadISetSubScreenData_TargetScreen(Instance);
			return _TargetScreenCache;
		}
	}

	public virtual ISubScreenConfig TargetSubScreenConfig
	{
		get
		{
			if (_TargetSubScreenConfigInited)
			{
				return _TargetSubScreenConfigCache;
			}
			_TargetSubScreenConfigInited = true;
			_TargetSubScreenConfigCache = ISubScreenConfig.Create(Instance.TargetSubScreenConfig);
			return _TargetSubScreenConfigCache;
		}
	}

	public virtual ISubScreenTransition Transition
	{
		get
		{
			if (_TransitionInited)
			{
				return _TransitionCache;
			}
			_TransitionInited = true;
			_TransitionCache = ISubScreenTransition.Create(Instance.Transition);
			return _TransitionCache;
		}
	}

	public static ISetSubScreenData Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetSubScreenData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetSubScreenData
		{
			Instance = instance.Value
		};
	}
}
