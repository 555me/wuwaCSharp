using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PerformerAiMoveTo : ActionParams
{
	private IPerformerAiMoveTo Instance;

	private Aki.TDConfigMgr.Action.IPerformerAiMoveConfig _ConfigCache;

	private bool _ConfigInited;

	public virtual Aki.TDConfigMgr.Action.IPerformerAiMoveConfig Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadPerformerAiMoveTo_Config(Instance);
			return _ConfigCache;
		}
	}

	public virtual float? StopDistance
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.StopDistance;
		}
	}

	public static PerformerAiMoveTo Create(IPerformerAiMoveTo? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PerformerAiMoveTo
		{
			Instance = instance.Value
		};
	}
}
