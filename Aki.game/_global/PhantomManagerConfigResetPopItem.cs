using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class PhantomManagerConfigResetPopItem : UiViewBase
{
	private enum EDefine
	{
		BtnCancel,
		BtnConfirm,
		ResetToggle1,
		ResetToggle2
	}

	private int CurrentSelectId;

	private Action? OnSuccessCb;

	public PhantomManagerConfigResetPopItem(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedCancel));
		num++;
		span2[num] = (1, new Action(OnClickedConfirm));
		num++;
		span2[num] = (2, new Action<EToggleState>(OnClickedReset1));
		num++;
		span2[num] = (3, new Action<EToggleState>(OnClickedReset2));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(2).SetToggleState((EToggleState)1, false, false, false);
		OnSuccessCb = OpenParam as Action;
	}

	private void OnClickedReset1(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(3).SetToggleState((EToggleState)0, false, false, false);
		CurrentSelectId = 0;
	}

	private void OnClickedReset2(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(2).SetToggleState((EToggleState)0, false, false, false);
		CurrentSelectId = 1;
	}

	private void OnClickedCancel()
	{
		CloseMe();
	}

	private void OnClickedConfirm()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(PhantomBattleModel.Instance.GetPhantomConfigData().ResetAllFetterOpen(CurrentSelectId == 1), (Action<bool>)((bool value) =>
		{
			if (value)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_CleanPlan_Des_6");
				OnSuccessCb?.Invoke();
				CloseMe();
			}
		})));
	}
}
