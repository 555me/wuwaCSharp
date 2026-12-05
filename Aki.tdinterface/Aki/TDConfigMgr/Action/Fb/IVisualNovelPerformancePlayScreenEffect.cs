using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPerformancePlayScreenEffect : IVisualNovelPerformanceBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformancePlayScreenEffect Instance;

	private Aki.TDConfigMgr.Action.IVisualNovelPlayScreenEffectConfigBase _EffectConfigCache;

	private bool _EffectConfigInited;

	public override EVisualNovelPerformanceType Type => (EVisualNovelPerformanceType)Instance.Type;

	public override float? StartTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.StartTime;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IVisualNovelPlayScreenEffectConfigBase EffectConfig
	{
		get
		{
			if (_EffectConfigInited)
			{
				return _EffectConfigCache;
			}
			_EffectConfigInited = true;
			_EffectConfigCache = ActionReadHelper.ReadIVisualNovelPerformancePlayScreenEffect_EffectConfig(Instance);
			return _EffectConfigCache;
		}
	}

	public static IVisualNovelPerformancePlayScreenEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformancePlayScreenEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPerformancePlayScreenEffect
		{
			Instance = instance.Value
		};
	}
}
