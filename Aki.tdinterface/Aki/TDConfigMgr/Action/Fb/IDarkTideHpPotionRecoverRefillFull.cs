using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDarkTideHpPotionRecoverRefillFull : IDarkTideHpPotionRecoverBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDarkTideHpPotionRecoverRefillFull Instance;

	public override EDarkTideHpPotionRecoverType Type => (EDarkTideHpPotionRecoverType)Instance.Type;

	public static IDarkTideHpPotionRecoverRefillFull Create(Aki.UniverseEditor.Interface.Fbs.Action.IDarkTideHpPotionRecoverRefillFull? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideHpPotionRecoverRefillFull
		{
			Instance = instance.Value
		};
	}
}
