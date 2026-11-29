using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.MingSu.View;

public class CollectSmallItemGrid : LoopScrollSmallItemGrid<IRewardItemData>
{
	protected override void OnRefresh(IRewardItemData data, bool isSelected, int gridIndex)
	{
		bool value = false;
		MingSuModel instance = MingSuModel.Instance;
		int currentDragonPoolId = instance.GetCurrentDragonPoolId();
		int currentPreviewLevel = instance.CurrentPreviewLevel;
		int targetDragonPoolLevelById = instance.GetTargetDragonPoolLevelById(currentDragonPoolId);
		int targetDragonPoolMaxLevelById = instance.GetTargetDragonPoolMaxLevelById(currentDragonPoolId);
		if (currentPreviewLevel == targetDragonPoolLevelById + 1 || (currentPreviewLevel == targetDragonPoolLevelById && currentPreviewLevel == targetDragonPoolMaxLevelById))
		{
			if (instance.GetTargetDragonPoolActiveById(currentDragonPoolId) == 2)
			{
				value = true;
			}
		}
		else if (currentPreviewLevel <= targetDragonPoolLevelById)
		{
			value = true;
		}
		ItemConfig itemInfo = data.ItemInfo;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = (itemInfo?.Id ?? 0),
			BottomText = data.Count.ToString(),
			IsReceivedVisible = value
		};
		Apply(parameters);
	}
}
