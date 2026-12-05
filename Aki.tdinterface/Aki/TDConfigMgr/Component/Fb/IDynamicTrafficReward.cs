using Aki.TDConfigMgr.Action;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDynamicTrafficReward : IDynamicEntityRewardType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDynamicTrafficReward Instance;

	public override EDynamicEntityRewardType Type => (EDynamicEntityRewardType)Instance.Type;

	public virtual int RewardId => Instance.RewardId;

	public static IDynamicTrafficReward Create(Aki.UniverseEditor.Interface.Fbs.Component.IDynamicTrafficReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDynamicTrafficReward
		{
			Instance = instance.Value
		};
	}
}
