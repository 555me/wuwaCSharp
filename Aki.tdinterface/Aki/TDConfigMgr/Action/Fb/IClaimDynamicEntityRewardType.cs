using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClaimDynamicEntityRewardType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClaimDynamicEntityRewardType Instance;

	public virtual EDynamicEntityRewardType Type => (EDynamicEntityRewardType)Instance.Type;

	public static IClaimDynamicEntityRewardType Create(Aki.UniverseEditor.Interface.Fbs.Action.IClaimDynamicEntityRewardType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClaimDynamicEntityRewardType
		{
			Instance = instance.Value
		};
	}
}
