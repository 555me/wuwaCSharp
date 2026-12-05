using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class InfluenceSearchGrid : UiPanelBase
{
	private enum EInfluenceSearchGrid
	{
		Title,
		NoSearchText,
		Layout,
		LayoutItem
	}

	private GenericLayoutNew<InfluenceSearchItem>? Layout;

	private int CountryId;

	public InfluenceSearchGrid(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayoutNew<InfluenceSearchItem>((UUILayoutBase)(object)GetVerticalLayout(2), InitItem, GetItem(3));
	}

	private ILayoutItem<InfluenceSearchItem> InitItem(object influenceId, UUIItem uiItem, int index)
	{
		InfluenceSearchItem influenceSearchItem = new InfluenceSearchItem(uiItem);
		influenceSearchItem.UpdateItem((int)influenceId, CountryId);
		return new LayoutItem<InfluenceSearchItem>
		{
			Key = index,
			Value = influenceSearchItem
		};
	}

	public void UpdateGrid(int countryId, int[] influenceIdList)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		CountryId = countryId;
		Country value = InfluenceConfig.Instance.GetCountryConfig(countryId).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), value.Title);
		UUIItem? item = GetItem(1);
		bool flag = influenceIdList.Length != 0;
		item.SetUIActive(!flag);
		Layout.RebuildLayoutByDataNew(influenceIdList);
	}

	protected override void OnBeforeDestroy()
	{
		Layout.ClearChildren();
		Layout = null;
	}
}
