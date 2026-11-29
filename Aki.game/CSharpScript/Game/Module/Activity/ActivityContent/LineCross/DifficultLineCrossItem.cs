using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LineCross;

internal class DifficultLineCrossItem : UiPanelBase
{
	private class EDifficultItem
	{
		public const int Toggle = 0;

		public const int Text = 1;

		public const int FinishItem = 2;

		public const int RedDot = 3;
	}

	private LineCrossDetailViewModel? LineCrossDetailViewModel;

	private int? Data;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
	}

	private bool OnCanExecuteChange()
	{
		bool? flag = LineCrossDetailViewModel?.GetChallengeLockState(Data.Value);
		if (flag.HasValue && flag.Value)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("LineCross_Locked");
			return false;
		}
		return true;
	}

	public void SetModel(LineCrossDetailViewModel vm)
	{
		LineCrossDetailViewModel = vm;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		LineCrossDetailViewModel?.OnSelectChallenge(Data.Value);
	}

	public void Refresh(int data, int selectData)
	{
		Data = data;
		string text = LineCrossDetailViewModel?.GetChallengeTitleId(data);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), text ?? string.Empty);
		RefreshToggle(selectData);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.LineCrossChallengeRedDot, GetItem(3), data);
		RedDotController.Instance.BindRedDot(ERedDotName.LineCrossChallengeRedDot, GetItem(3), null, data);
		bool? flag = LineCrossDetailViewModel?.GetChallengeFinishState(data);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag.HasValue && flag.Value);
		}
	}

	public void RefreshToggle(int data)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		bool? flag = LineCrossDetailViewModel?.GetChallengeLockState(Data.Value);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
		EToggleState val = (EToggleState)((Data == data) ? 1 : 0);
		EToggleState val2 = (EToggleState)((flag.HasValue && flag.Value) ? 2 : ((int)val));
		UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleState(val2, false, false, false);
		}
		UUIExtendToggle? extendToggle3 = GetExtendToggle(0);
		if (extendToggle3 != null)
		{
			extendToggle3.CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
		}
	}
}
