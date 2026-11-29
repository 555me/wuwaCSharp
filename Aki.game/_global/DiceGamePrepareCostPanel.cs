using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGamePrepareCostPanel : UiPanelBase
{
	private class EComponents
	{
		public const int BtnCommon3 = 0;

		public const int TexIcon = 1;

		public const int TxtCost = 2;

		public const int TxtCostNum = 3;
	}

	internal Action? OnClick;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClicked));
		BtnBindInfo = list2;
	}

	internal void Refresh(string? icon, string textId, long value)
	{
		UUITexture texture = GetTexture(1);
		bool flag = DiceGamePresentationConfig.IsValidAssetPath(icon);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag && texture != null)
		{
			SetTextureByPath(icon, texture);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textId, new _003C_003Ez__ReadOnlySingleElementList<object>(value));
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(value.ToString(), true);
		}
	}

	private void OnClicked()
	{
		OnClick?.Invoke();
	}
}
