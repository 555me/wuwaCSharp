using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class StarLayoutItem : UiPanelBase
{
	private enum EStarDefine
	{
		Layout,
		StarItem
	}

	protected GenericLayoutNew<StarItem>? StarLayout;

	public StarLayoutItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIVerticalLayout)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		StarLayout = new GenericLayoutNew<StarItem>((UUILayoutBase)(object)GetVerticalLayout(0), InitStarItem, GetItem(1));
	}

	private ILayoutItem<StarItem> InitStarItem(object? data, UUIItem uiItem, int index)
	{
		StarItem value = new StarItem(uiItem);
		return new LayoutItem<StarItem>
		{
			Key = index,
			Value = value
		};
	}

	public void RefreshStar(int[]? starNum)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		int num = starNum?.Length ?? 0;
		((ULGUIBehaviour)GetVerticalLayout(0)).RootUIComp.Get().SetUIActive(num > 0);
		if (num > 0)
		{
			StarLayout.RebuildLayoutByDataNew(starNum);
		}
	}

	protected override void OnBeforeDestroy()
	{
		StarLayout.ClearChildren();
	}
}
