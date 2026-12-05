using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public interface ITotalTopUpPreviewViewParam
{
	TotalTopUpReward RewardConfig { get; set; }

	TotalTopUpRewardData RewardData { get; set; }
}
