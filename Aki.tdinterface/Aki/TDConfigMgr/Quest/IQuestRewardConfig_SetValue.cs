using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Quest;

public class IQuestRewardConfig_SetValue
{
	public int RewardId;

	public EItemGetUiType? RewardGetUiType;

	public IItemGetUiConfigSpecialQuest? UiConfig;
}
