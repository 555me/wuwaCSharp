using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class ActivityEntranceSelectItemData
{
	private List<ActivityEntranceSelectItemBaseData> MainDataList;

	private List<ActivityEntranceItemData> CurrentEntranceData;

	public static ActivityEntranceSelectItemData Create(List<ActivityEntranceSelectItemBaseData> mainDataList)
	{
		ActivityEntranceSelectItemData activityEntranceSelectItemData = new ActivityEntranceSelectItemData();
		activityEntranceSelectItemData.MainDataList = mainDataList;
		activityEntranceSelectItemData.InitEntranceData();
		return activityEntranceSelectItemData;
	}

	public ActivityEntranceItemData GetCurrentSelectData()
	{
		ActivityEntranceItemData activityEntranceItemData = null;
		foreach (ActivityEntranceItemData currentEntranceDatum in CurrentEntranceData)
		{
			if (currentEntranceDatum.MainData != null)
			{
				if (currentEntranceDatum.MainData.GetSelectState())
				{
					activityEntranceItemData = currentEntranceDatum;
				}
			}
			else if (currentEntranceDatum.SubData != null && currentEntranceDatum.SubData.GetSelectState())
			{
				activityEntranceItemData = currentEntranceDatum;
			}
		}
		if (activityEntranceItemData == null)
		{
			activityEntranceItemData = CurrentEntranceData[0];
		}
		return activityEntranceItemData;
	}

	private void InitEntranceData()
	{
		CurrentEntranceData = new List<ActivityEntranceItemData>(MainDataList.Count * 2);
		for (int i = 0; i < MainDataList.Count; i++)
		{
			ActivityEntranceItemData activityEntranceItemData = new ActivityEntranceItemData();
			activityEntranceItemData.MainData = MainDataList[i];
			CurrentEntranceData.Add(activityEntranceItemData);
			ActivityEntranceSelectItemSubData[] subDataList = MainDataList[i].GetSubDataList();
			if (subDataList != null)
			{
				for (int j = 0; j < subDataList.Length; j++)
				{
					ActivityEntranceItemData activityEntranceItemData2 = new ActivityEntranceItemData();
					activityEntranceItemData2.SubData = subDataList[j];
					CurrentEntranceData.Add(activityEntranceItemData2);
				}
			}
		}
	}

	public IReadOnlyList<ActivityEntranceItemData> GetShowDataBySelectElement(int selectMainLogicIndex, int selectSubLogicIndex)
	{
		CurrentEntranceData = new List<ActivityEntranceItemData>(MainDataList.Count * 2);
		for (int i = 0; i < MainDataList.Count; i++)
		{
			bool flag = MainDataList[i].GetUiLogicIndex() == selectMainLogicIndex;
			MainDataList[i].SetSelectState(flag);
			ActivityEntranceItemData activityEntranceItemData = new ActivityEntranceItemData();
			activityEntranceItemData.MainData = MainDataList[i];
			CurrentEntranceData.Add(activityEntranceItemData);
			if (!flag)
			{
				continue;
			}
			ActivityEntranceSelectItemSubData[] subDataList = MainDataList[i].GetSubDataList();
			if (subDataList != null)
			{
				for (int j = 0; j < subDataList.Length; j++)
				{
					bool selectState = subDataList[j].GetUiLogicIndex() == selectSubLogicIndex;
					subDataList[j].SetSelectState(selectState);
					ActivityEntranceItemData activityEntranceItemData2 = new ActivityEntranceItemData();
					activityEntranceItemData2.SubData = subDataList[j];
					CurrentEntranceData.Add(activityEntranceItemData2);
				}
			}
		}
		return CurrentEntranceData;
	}
}
