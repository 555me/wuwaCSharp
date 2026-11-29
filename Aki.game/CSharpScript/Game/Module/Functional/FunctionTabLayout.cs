using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Functional;

public class FunctionTabLayout : UiPanelBase
{
	private class EFunctionTabLayoutDefine
	{
		public const int TabRoot = 0;

		public const int TabItem = 1;
	}

	private GenericLayoutNew<FunctionTabItem>? TabLayout;

	private int CurrentSelect = -1;

	private int ShowNum;

	public FunctionTabLayout(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILayoutBase));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TabLayout = new GenericLayoutNew<FunctionTabItem>(GetLayoutBase(0), InitTabItem, GetItem(1));
	}

	private ILayoutItem<FunctionTabItem> InitTabItem(object data, UUIItem uiItem, int index)
	{
		FunctionTabItem value = new FunctionTabItem(uiItem);
		return new LayoutItem<FunctionTabItem>
		{
			Key = index,
			Value = value
		};
	}

	protected override void OnBeforeDestroy()
	{
		TabLayout.ClearChildren();
	}

	public void RefreshTab(int showNum)
	{
		ShowNum = showNum;
		if (showNum > 1)
		{
			SetActive(visibility: true);
			TabLayout.RebuildLayoutByDataNew<FunctionTabItem>(null, showNum);
		}
		else
		{
			SetActive(visibility: false);
		}
	}

	public void SetToggleSelectByIndex(int index)
	{
		if (ShowNum > 1 && CurrentSelect != index)
		{
			if (CurrentSelect != -1)
			{
				TabLayout.GetLayoutItemByKey(CurrentSelect).SetToggleState(bSelected: false);
			}
			TabLayout.GetLayoutItemByKey(index).SetToggleState(bSelected: true);
			CurrentSelect = index;
		}
	}
}
