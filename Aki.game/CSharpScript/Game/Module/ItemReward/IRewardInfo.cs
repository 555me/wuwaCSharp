using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.ItemReward;

public interface IRewardInfo
{
	ERewardInfoType Type { get; set; }

	EUiViewName ViewName { get; set; }

	string? AudioId { get; set; }
}
