using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameEntryLockPanel : UiPanelBase
{
	private class EComponents
	{
		public const int SprLock = 0;

		public const int TxtActivated = 1;

		public const int BtnFunctionA = 2;
	}

	internal Action? OpenRankRequested;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, (Action)(() =>
		{
			OpenRankRequested?.Invoke();
		}));
		BtnBindInfo = list2;
	}

	internal void Refresh(bool show, string text)
	{
		SetUiActive(show);
		SetButtonActive(active: false);
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	internal void RefreshLocked(string unlockDescId, bool showButton)
	{
		SetUiActive(visibility: true);
		SetButtonActive(showButton);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), unlockDescId);
	}

	private void SetButtonActive(bool active)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(active);
			}
		}
	}
}
