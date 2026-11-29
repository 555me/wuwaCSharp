using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views;

public class MechaSyncRewardTabItem : UiPanelBase
{
	private enum EComponents
	{
		TogSelf,
		TxtName,
		RedDot
	}

	private int Index;

	private string Text = string.Empty;

	private Action<int>? SelectedCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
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
		span2[num] = (0, new Action<EToggleState>(OnClickTog));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle toggle = GetExtendToggle(0);
		toggle.CanExecuteChange.Bind((Func<bool>)(() =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)toggle.ToggleState != 1;
		}));
		RefreshText();
	}

	public void SetData(int index, string text, Action<int> callBack)
	{
		Index = index;
		Text = text;
		SelectedCallBack = callBack;
		RefreshText();
	}

	public void SetSelected(bool isOn, bool fireEvent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isOn ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, fireEvent, false, false);
		}
	}

	public void SetRedDotVisible(bool visible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	private void RefreshText()
	{
		if (!string.IsNullOrEmpty(Text))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), Text);
		}
	}

	private void OnClickTog(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectedCallBack?.Invoke(Index);
		}
	}
}
