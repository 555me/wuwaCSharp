using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcFollowConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcFollowConfig Instance;

	private IPerformerRangeBoundaryActionTrigger? _PerformerWhenEnterCache;

	private bool _PerformerWhenEnterInited;

	private IPerformerRangeBoundaryActionTrigger? _PerformerWhenExitCache;

	private bool _PerformerWhenExitInited;

	public virtual IPerformerRangeBoundaryActionTrigger PerformerWhenEnter
	{
		get
		{
			if (_PerformerWhenEnterInited)
			{
				return _PerformerWhenEnterCache;
			}
			_PerformerWhenEnterInited = true;
			_PerformerWhenEnterCache = IPerformerRangeBoundaryActionTrigger.Create(Instance.PerformerWhenEnter);
			return _PerformerWhenEnterCache;
		}
	}

	public virtual IPerformerRangeBoundaryActionTrigger PerformerWhenExit
	{
		get
		{
			if (_PerformerWhenExitInited)
			{
				return _PerformerWhenExitCache;
			}
			_PerformerWhenExitInited = true;
			_PerformerWhenExitCache = IPerformerRangeBoundaryActionTrigger.Create(Instance.PerformerWhenExit);
			return _PerformerWhenExitCache;
		}
	}

	public static INpcFollowConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcFollowConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcFollowConfig
		{
			Instance = instance.Value
		};
	}
}
