using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRegressMainTabTitlePanel : UiPanelBase
{
	private class EComponents
	{
		public const int SprTitleIcon = 0;

		public const int TxtTitle = 1;

		public const int BtnHelpInfo = 2;

		public const int BtnBack = 3;

		public const int PnlCost = 4;
	}

	public Action? OnBackBtnCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnBackBtnClick));
		BtnBindInfo = list2;
	}

	public void UpdateIcon(string iconPath)
	{
		if (!StringUtils.IsEmpty(iconPath))
		{
			SetSpriteByPath(iconPath, GetSprite(0), setSize: false);
		}
	}

	public void UpdateTitle(CommonTabTitleData? titleData)
	{
		UUIText text = GetText(1);
		if (titleData != null)
		{
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text, titleData.TextId, titleData.Args);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void OnBackBtnClick()
	{
		OnBackBtnCallBack?.Invoke();
	}
}
