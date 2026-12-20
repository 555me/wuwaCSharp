using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterHallBtn : UiPanelBase
{
	private enum EComponents
	{
		BtnSelf,
		TxtContent,
		ItemRedDot,
		PnlLevel01,
		PnlLevel02
	}

	private Action? OnClick;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		OnClick = null;
	}

	public void SetFunction(Action onClick)
	{
		OnClick = onClick;
	}

	public void SetTextKey(string textKey)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textKey);
	}

	public void SetRedDotVisible(bool visible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	public void SetLevel(int bossId)
	{
		int item = RedNameMonsterUtil.GetBossLevelAndNeedCount(bossId).Level;
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(item == 1);
		}
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(item >= 2);
		}
	}

	public void SetEnableClick(bool enable)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(enable);
		}
	}

	private void OnClickButton()
	{
		OnClick?.Invoke();
	}
}
