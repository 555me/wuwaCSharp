using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class HandBookQuestItem : GridProxyAbstract<PlotType>
{
	private GenericLayout<HandBookQuestChildItem, HandBookCommonItemData>? ContentGenericLayout;

	private List<PhotographHandBook> QuestHandBookList;

	private List<HandBookCommonItemData> HandBookCommonItemDataList;

	public HandBookQuestItem()
	{
		QuestHandBookList = new List<PhotographHandBook>();
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIGridLayout))
		};
	}

	protected override void OnStart()
	{
		ContentGenericLayout = new GenericLayout<HandBookQuestChildItem, HandBookCommonItemData>((UUILayoutBase)(object)GetGridLayout(1), InitChildItem);
	}

	public override void Refresh(PlotType data, bool isSelected, int gridIndex)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		PlotType val = data;
		int id = val.Id;
		List<PhotographHandBook> list = ConfigCommon.ToList<PhotographHandBook>(HandBookConfig.Instance.GetPlotHandBookConfigByType(id));
		if (list != null)
		{
			QuestHandBookList = list;
			QuestHandBookList.Sort((PhotographHandBook a, PhotographHandBook b) => a.Id - b.Id);
		}
		else
		{
			QuestHandBookList = new List<PhotographHandBook>();
		}
		GetText(0).ShowTextNew(val.TypeDescription);
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		int count = QuestHandBookList.Count;
		for (int num = 0; num < count; num++)
		{
			PhotographHandBook val2 = QuestHandBookList[num];
			HandBookCommonItemData handBookCommonItemData = new HandBookCommonItemData();
			HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo((EHandBookTabType)val.Type, val2.Id);
			bool flag = handBookInfo == null;
			if (!flag)
			{
				bool isNew = handBookInfo != null && !handBookInfo.IsRead;
				handBookCommonItemData.ConfigId = val2.Id;
				handBookCommonItemData.Config = val2;
				handBookCommonItemData.IsLock = flag;
				handBookCommonItemData.IsNew = isNew;
				HandBookCommonItemDataList.Add(handBookCommonItemData);
			}
		}
		ContentGenericLayout?.SetActive(HandBookCommonItemDataList.Count > 0);
		ContentGenericLayout?.RefreshByData(HandBookCommonItemDataList);
	}

	private HandBookQuestChildItem InitChildItem()
	{
		return new HandBookQuestChildItem();
	}

	public List<HandBookQuestChildItem> GetChildItemList()
	{
		return ContentGenericLayout.GetLayoutItemList();
	}

	protected override void OnBeforeDestroy()
	{
		if (ContentGenericLayout != null)
		{
			ContentGenericLayout.ClearChildren();
			ContentGenericLayout = null;
		}
		QuestHandBookList = new List<PhotographHandBook>();
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
	}
}
