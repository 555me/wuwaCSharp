using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerElementLayoutItem : UiPanelBase
{
	private enum EChildType
	{
		ElementLayout,
		ElementItem
	}

	private GenericLayout<TowerElementItem, int>? ElementLayout;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ElementLayout = new GenericLayout<TowerElementItem, int>((UUILayoutBase)(object)GetHorizontalLayout(0), InitElementItem);
	}

	public void Refresh(int[] recommendElement)
	{
		bool uiActive = recommendElement != null && recommendElement.Length != 0;
		SetUiActive(uiActive);
		ElementLayout.RefreshByData(recommendElement);
	}

	private TowerElementItem InitElementItem()
	{
		return new TowerElementItem();
	}

	protected override void OnBeforeDestroy()
	{
		ElementLayout = null;
	}
}
