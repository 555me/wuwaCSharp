using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPerformanceStopScreenEffect : IVisualNovelPerformanceBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceStopScreenEffect Instance;

	private IVisualNovelStopScreenEffectPersistent? _EffectConfigCache;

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

	public virtual IVisualNovelStopScreenEffectPersistent EffectConfig
	{
		get
		{
			if (_EffectConfigInited)
			{
				return _EffectConfigCache;
			}
			_EffectConfigInited = true;
			_EffectConfigCache = IVisualNovelStopScreenEffectPersistent.Create(Instance.EffectConfig);
			return _EffectConfigCache;
		}
	}

	public static IVisualNovelPerformanceStopScreenEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceStopScreenEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPerformanceStopScreenEffect
		{
			Instance = instance.Value
		};
	}
}
