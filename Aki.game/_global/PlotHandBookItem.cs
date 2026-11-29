using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using UnrealEngine;

public class PlotHandBookItem : GridProxyAbstract<PlotType>
{
	private class EGeographyHandBookItemDefine
	{
		public const int TitleText = 0;

		public const int GirdLayout = 1;
	}

	private GenericLayoutNew<PlotHandBookChildItem>? ContentGenericLayout;

	private List<PhotographHandBook> GeographyHandBookList;

	private List<HandBookCommonItemData> HandBookCommonItemDataList;

	public PlotHandBookItem(UUIItem? uiItem = null)
	{
		GeographyHandBookList = new List<PhotographHandBook>();
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		if (uiItem != null)
		{
			CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIGridLayout))
		};
	}

	public override void Refresh(PlotType data, bool isSelected, int gridIndex)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		PlotType val = data;
		int id = val.Id;
		IReadOnlyList<PhotographHandBook> plotHandBookConfigByType = HandBookConfig.Instance.GetPlotHandBookConfigByType(id);
		GeographyHandBookList = ConfigCommon.ToList<PhotographHandBook>(plotHandBookConfigByType);
		GetText(0).ShowTextNew(val.TypeDescription);
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		int count = GeographyHandBookList.Count;
		for (int i = 0; i < count; i++)
		{
			PhotographHandBook val2 = GeographyHandBookList[i];
			HandBookCommonItemData handBookCommonItemData = new HandBookCommonItemData();
			HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Quest, val2.Id);
			bool isLock = handBookInfo == null;
			bool isNew = handBookInfo != null && !handBookInfo.IsRead;
			handBookCommonItemData.Config = val2;
			handBookCommonItemData.IsLock = isLock;
			handBookCommonItemData.IsNew = isNew;
			HandBookCommonItemDataList.Add(handBookCommonItemData);
		}
		ContentGenericLayout = new GenericLayoutNew<PlotHandBookChildItem>((UUILayoutBase)(object)GetGridLayout(1), InitChildItem);
		ContentGenericLayout.RebuildLayoutByDataNew(HandBookCommonItemDataList);
	}

	private ILayoutItem<PlotHandBookChildItem> InitChildItem(object data, UUIItem uiItem, int index)
	{
		PlotHandBookChildItem plotHandBookChildItem = new PlotHandBookChildItem(uiItem);
		plotHandBookChildItem.Refresh((HandBookCommonItemData)data, isSelected: false, index);
		return new LayoutItem<PlotHandBookChildItem>
		{
			Key = index,
			Value = plotHandBookChildItem
		};
	}

	public List<PlotHandBookChildItem> GetChildItemList()
	{
		if (ContentGenericLayout == null)
		{
			return new List<PlotHandBookChildItem>();
		}
		return ContentGenericLayout.GetLayoutItemList();
	}

	protected override void OnBeforeDestroy()
	{
		GeographyHandBookList = new List<PhotographHandBook>();
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
	}
}
