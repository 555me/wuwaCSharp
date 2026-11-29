using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDurationCondition : ISpawnMonsterCompleteCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDurationCondition Instance;

	public override ESpawnMonsterCompleteCondition Type => (ESpawnMonsterCompleteCondition)Instance.Type;

	public virtual float Duration => Instance.Duration;

	public virtual bool? Refill
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Refill;
		}
	}

	public static IDurationCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.IDurationCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDurationCondition
		{
			Instance = instance.Value
		};
	}
}
