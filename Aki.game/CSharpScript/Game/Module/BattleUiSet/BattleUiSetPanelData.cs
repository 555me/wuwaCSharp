using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUiSet;

public class BattleUiSetPanelData
{
	public readonly int PanelIndex;

	private readonly Dictionary<int, BattleUiSetPanelItemData> ItemDataMap = new Dictionary<int, BattleUiSetPanelItemData>();

	public readonly bool IsOnlyPanelEdit;

	public BattleUiSetPanelData(int panelIndex, IReadOnlyList<BattleUiSetPanelItemData> panelItemDataList)
	{
		PanelIndex = panelIndex;
		foreach (BattleUiSetPanelItemData panelItemData in panelItemDataList)
		{
			int panelItemIndex = panelItemData.PanelItemIndex;
			if (panelItemIndex == -1)
			{
				IsOnlyPanelEdit = true;
				ItemDataMap.Clear();
				ItemDataMap[panelItemIndex] = panelItemData;
				break;
			}
			ItemDataMap[panelItemIndex] = panelItemData;
		}
	}

	public BattleUiSetPanelItemData? GetPanelItemData(int index)
	{
		return ItemDataMap.GetValueOrDefault(index);
	}

	public IReadOnlyDictionary<int, BattleUiSetPanelItemData> GetPanelItemDataMap()
	{
		return ItemDataMap;
	}
}
