using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class AiGearStrategyComponent : IComponentBase
{
	private IAiGearStrategyComponent Instance;

	private Aki.TDConfigMgr.Component.IAiGearStrategy _StrategyTypeCache;

	private bool _StrategyTypeInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual Aki.TDConfigMgr.Component.IAiGearStrategy StrategyType
	{
		get
		{
			if (_StrategyTypeInited)
			{
				return _StrategyTypeCache;
			}
			_StrategyTypeInited = true;
			_StrategyTypeCache = ComponentReadHelper.ReadAiGearStrategyComponent_StrategyType(Instance);
			return _StrategyTypeCache;
		}
	}

	public static AiGearStrategyComponent Create(IAiGearStrategyComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AiGearStrategyComponent
		{
			Instance = instance.Value
		};
	}
}
