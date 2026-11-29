using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillDpadItem : UiPanelBase
{
	private enum EChildType
	{
		BgItem,
		UpItem,
		LeftItem,
		DownItem,
		RightItem
	}

	private readonly List<UUIItem> ItemList = new List<UUIItem>();

	private readonly List<bool> EnableList = new List<bool>();

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ItemList.Add(GetItem(1));
		ItemList.Add(GetItem(2));
		ItemList.Add(GetItem(3));
		ItemList.Add(GetItem(4));
		for (int i = 0; i < 4; i++)
		{
			EnableList.Add(item: true);
		}
	}

	public void SetVisible(bool bVisible)
	{
		if (bVisible)
		{
			if (!IsShowOrShowing)
			{
				Show();
			}
		}
		else if (IsShowOrShowing)
		{
			Hide();
		}
	}

	public void SetArrowVisible(int index, bool visible)
	{
		ItemList[index].SetUIActive(visible);
	}

	public void SetBgVisible(bool visible)
	{
		GetItem(0).SetUIActive(visible);
	}

	public void SetArrowEnable(int index, bool bEnable, bool bForce = false)
	{
		if (EnableList[index] != bEnable || bForce)
		{
			if (bEnable)
			{
				ItemList[index].SetAlpha(1f);
			}
			else
			{
				ItemList[index].SetAlpha(0.2f);
			}
			EnableList[index] = bEnable;
		}
	}
}
