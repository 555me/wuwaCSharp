using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Common;

public class PopupCaption : UiPanelBase
{
	public static class EComponents
	{
		public const int SprTitleIcon = 0;

		public const int TxtTitle = 1;

		public const int BtnHelpInfo = 2;

		public const int BtnBack = 3;

		public const int PnlCost = 4;

		public const int PnlTabInfo = 5;
	}

	public Action? OnCloseCall { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickCloseBtn));
		BtnBindInfo = list2;
	}

	private void OnClickCloseBtn()
	{
		OnCloseCall?.Invoke();
	}

	public void SetTitleIcon(string resourceId)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(0), setSize: false);
	}

	public void SetTitleLocalTxt(string txtId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), txtId);
	}
}
