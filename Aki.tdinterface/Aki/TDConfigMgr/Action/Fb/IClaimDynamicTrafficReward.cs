using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClaimDynamicTrafficReward : IClaimDynamicEntityRewardType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClaimDynamicTrafficReward Instance;

	public override EDynamicEntityRewardType Type => (EDynamicEntityRewardType)Instance.Type;

	public static IClaimDynamicTrafficReward Create(Aki.UniverseEditor.Interface.Fbs.Action.IClaimDynamicTrafficReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClaimDynamicTrafficReward
		{
			Instance = instance.Value
		};
	}
}
