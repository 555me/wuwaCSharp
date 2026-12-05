using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IQuantityRefillCondition : ISpawnMonsterCompleteCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IQuantityRefillCondition Instance;

	public override ESpawnMonsterCompleteCondition Type => (ESpawnMonsterCompleteCondition)Instance.Type;

	public virtual int Quantity => Instance.Quantity;

	public virtual float? DelayRefill
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayRefill;
		}
	}

	public static IQuantityRefillCondition Create(Aki.UniverseEditor.Interface.Fbs.Component.IQuantityRefillCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuantityRefillCondition
		{
			Instance = instance.Value
		};
	}
}
