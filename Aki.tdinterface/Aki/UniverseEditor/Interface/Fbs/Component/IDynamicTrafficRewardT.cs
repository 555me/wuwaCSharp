using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicTrafficRewardT
{
	public EDynamicEntityRewardType Type { get; set; }

	public int RewardId { get; set; }

	public IDynamicTrafficRewardT()
	{
		Type = EDynamicEntityRewardType.Traffic;
		RewardId = 0;
	}
}
