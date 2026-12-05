using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDarkTideApplyRewardEffectRefreshDyingCount : IDarkTideApplyRewardEffectBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDarkTideApplyRewardEffectRefreshDyingCount Instance;

	public override EDarkTideApplyRewardEffectType Type => (EDarkTideApplyRewardEffectType)Instance.Type;

	public static IDarkTideApplyRewardEffectRefreshDyingCount Create(Aki.UniverseEditor.Interface.Fbs.Action.IDarkTideApplyRewardEffectRefreshDyingCount? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideApplyRewardEffectRefreshDyingCount
		{
			Instance = instance.Value
		};
	}
}
