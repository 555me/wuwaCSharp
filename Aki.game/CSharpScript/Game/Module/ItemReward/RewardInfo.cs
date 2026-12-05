using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardInfo : IRewardInfo
{
	public ERewardInfoType Type { get; set; }

	public EUiViewName ViewName { get; set; }

	public string? AudioId { get; set; }
}
