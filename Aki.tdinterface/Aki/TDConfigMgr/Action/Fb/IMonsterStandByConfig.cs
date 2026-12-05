using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMonsterStandByConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMonsterStandByConfig Instance;

	public virtual string Tag => Instance.Tag;

	public virtual float? Duration
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Duration;
		}
	}

	public virtual int? RepeatTimes
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.RepeatTimes;
		}
	}

	public virtual int? EmotionId
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.EmotionId;
		}
	}

	public static IMonsterStandByConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IMonsterStandByConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterStandByConfig
		{
			Instance = instance.Value
		};
	}
}
