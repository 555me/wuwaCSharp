using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class LifePointDrawDetailItem : GridProxyAbstract<int>
{
	private class EItemComponent
	{
		public const int Toggle = 0;

		public const int TitleText = 1;

		public const int LockItem = 2;

		public const int FinishItem = 3;

		public const int RedDotItem = 4;
	}

	private LifePointDrawViewModel? LifePointDrawDetailViewModel;

	private int? Data;

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		num2++;
		span[num2] = (4, typeof(UUIItem));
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
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
		if (extendToggle2 != null)
		{
			extendToggle2.CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
		}
	}

	private bool OnCanExecuteChange()
	{
		if (LifePointDrawDetailViewModel?.GetChallengeLockState(Data.GetValueOrDefault()) == true)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Colorful_Locked");
			return false;
		}
		return true;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		LifePointDrawDetailViewModel?.OnSelectChallenge(Data.GetValueOrDefault());
	}

	public void SetModel(LifePointDrawViewModel vm)
	{
		LifePointDrawDetailViewModel = vm;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		EToggleState val = (EToggleState)((LifePointDrawDetailViewModel?.CheckChallengeIfSelect(data) == true) ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		bool? flag = LifePointDrawDetailViewModel?.GetChallengeLockState(Data.GetValueOrDefault());
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag == true);
		}
		bool? flag2 = LifePointDrawDetailViewModel?.GetChallengeFinishState(data);
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(flag2 == true);
		}
		string textStringId = LifePointDrawDetailViewModel?.GetChallengeTitleId(data);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.LifePointDrawChallengeRedDot, GetItem(4), data);
		RedDotController.Instance.BindRedDot(ERedDotName.LifePointDrawChallengeRedDot, GetItem(4), null, data);
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.LifePointDrawChallengeRedDot, GetItem(4), Data.Value);
	}
}
