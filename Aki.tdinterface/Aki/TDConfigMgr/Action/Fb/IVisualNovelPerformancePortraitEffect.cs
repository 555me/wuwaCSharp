using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPerformancePortraitEffect : IVisualNovelPerformanceBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformancePortraitEffect Instance;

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

	public virtual int WhoId => Instance.WhoId;

	public virtual EVisualNovelPortraitEffectType EffectType => (EVisualNovelPortraitEffectType)Instance.EffectType;

	public virtual EVisualNovelAmplitude? Amplitude
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return (EVisualNovelAmplitude)Instance.Amplitude;
		}
	}

	public static IVisualNovelPerformancePortraitEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformancePortraitEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPerformancePortraitEffect
		{
			Instance = instance.Value
		};
	}
}
