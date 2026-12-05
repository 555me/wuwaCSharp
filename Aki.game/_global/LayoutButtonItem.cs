using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class LayoutButtonItem : GridProxyAbstract<ButtonItemData>
{
	private class EButtonItemDefine
	{
		public const int Button = 0;

		public const int ButtonText = 1;

		public const int RedDot = 2;
	}

	private ButtonItemData? CurrentData;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	private void ButtonClick()
	{
		if (CurrentData != null)
		{
			CurrentData.OnClickCallback(CurrentData.Index);
		}
	}

	public override void Refresh(ButtonItemData data, bool isSelected, int gridIndex)
	{
		if (CurrentData != null && CurrentData.RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(CurrentData.RedDotName.Value, GetItem(2));
			RedDotController.Instance.BindRedDot(data.RedDotName.Value, GetItem(2));
		}
		CurrentData = data;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(data.ButtonText);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (CurrentData != null && CurrentData.RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(CurrentData.RedDotName.Value, GetItem(2));
		}
	}

	public void SetEnableClick(bool state)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(state);
		}
	}

	public void SetShowText(string text)
	{
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.ShowTextNew(text);
		}
	}

	public void SetLocalText(string textId, string[]? textParams = null)
	{
		if (textParams != null)
		{
			LguiUtil.Instance.SetLocalText(GetText(1), textId, textParams);
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(1), textId);
		}
	}

	public void SetRedDotVisible(bool bVisible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}
}
