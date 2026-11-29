using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using UnrealEngine;

public class GeographyHandBookItem : GridProxyAbstract<IGeographyHandBookItemData>
{
	private GenericLayoutNew<GeographyHandBookChildItem>? ContentGenericLayout;

	private List<GeographyHandBook> GeographyHandBookList;

	private List<HandBookCommonItemData> HandBookCommonItemDataList;

	private List<GeographyHandBookChildItem> GeographyHandBookChildItemList;

	public GeographyHandBookItem()
	{
		GeographyHandBookList = new List<GeographyHandBook>();
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		GeographyHandBookChildItemList = new List<GeographyHandBookChildItem>();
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
		ContentGenericLayout = new GenericLayoutNew<GeographyHandBookChildItem>((UUILayoutBase)(object)GetGridLayout(1), InitChildItem);
	}

	public override void Refresh(IGeographyHandBookItemData data, bool isSelected, int gridIndex)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		GeographyHandBookList = data.HandBookList;
		GeographyHandBookList.Sort((GeographyHandBook a, GeographyHandBook b) => a.Id - b.Id);
		UUIText? text = GetText(0);
		GeographyType type = data.Type;
		text.ShowTextNew(type.TypeDescription);
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		int count = GeographyHandBookList.Count;
		for (int num = 0; num < count; num++)
		{
			GeographyHandBook val = GeographyHandBookList[num];
			HandBookCommonItemData handBookCommonItemData = new HandBookCommonItemData();
			HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Geography, val.Id);
			bool isLock = handBookInfo == null;
			bool isNew = handBookInfo != null && !handBookInfo.IsRead;
			handBookCommonItemData.Config = val;
			handBookCommonItemData.IsLock = isLock;
			handBookCommonItemData.IsNew = isNew;
			HandBookCommonItemDataList.Add(handBookCommonItemData);
		}
		GeographyHandBookChildItemList = new List<GeographyHandBookChildItem>();
		ContentGenericLayout.RebuildLayoutByDataNew(HandBookCommonItemDataList);
	}

	private ILayoutItem<GeographyHandBookChildItem> InitChildItem(object data, UUIItem uiItem, int index)
	{
		GeographyHandBookChildItem geographyHandBookChildItem = new GeographyHandBookChildItem(uiItem);
		geographyHandBookChildItem.Refresh((HandBookCommonItemData)data, isSelected: false, index);
		GeographyHandBookChildItemList.Add(geographyHandBookChildItem);
		return new LayoutItem<GeographyHandBookChildItem>
		{
			Key = index,
			Value = geographyHandBookChildItem
		};
	}

	public List<GeographyHandBookChildItem> GetChildItemList()
	{
		return GeographyHandBookChildItemList;
	}

	protected override void OnBeforeDestroy()
	{
		if (ContentGenericLayout != null)
		{
			ContentGenericLayout.ClearChildren();
			ContentGenericLayout = null;
		}
		GeographyHandBookList = new List<GeographyHandBook>();
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		GeographyHandBookChildItemList = new List<GeographyHandBookChildItem>();
	}
}
