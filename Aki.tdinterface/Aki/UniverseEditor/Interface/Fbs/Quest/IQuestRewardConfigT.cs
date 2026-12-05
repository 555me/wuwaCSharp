using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestRewardConfigT
{
	public int RewardId { get; set; }

	public EItemGetUiType RewardGetUiType { get; set; }

	public IItemGetUiConfigSpecialQuestT UiConfig { get; set; }

	public byte NullMask { get; set; }

	public IQuestRewardConfigT()
	{
		RewardId = 0;
		RewardGetUiType = EItemGetUiType.None;
		UiConfig = null;
		NullMask = 0;
	}
}
