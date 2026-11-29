using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDarkTideHpPotionRecoverBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDarkTideHpPotionRecoverBase Instance;

	public virtual EDarkTideHpPotionRecoverType Type => (EDarkTideHpPotionRecoverType)Instance.Type;

	public static IDarkTideHpPotionRecoverBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IDarkTideHpPotionRecoverBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideHpPotionRecoverBase
		{
			Instance = instance.Value
		};
	}
}
