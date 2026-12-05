using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDarkTideApplyRewardEffectBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDarkTideApplyRewardEffectBase Instance;

	public virtual EDarkTideApplyRewardEffectType Type => (EDarkTideApplyRewardEffectType)Instance.Type;

	public static IDarkTideApplyRewardEffectBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IDarkTideApplyRewardEffectBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideApplyRewardEffectBase
		{
			Instance = instance.Value
		};
	}
}
