using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class DangoBrawlBattleBuffDetailTogItem : GridProxyAbstract<EDangoBrawlBuffType>
{
	private enum EComp
	{
		TogItem,
		TxtToggle,
		RedDotItem
	}

	public Action<EDangoBrawlBuffType>? OnClickType;

	private EDangoBrawlBuffType CurBuffType = EDangoBrawlBuffType.Buff;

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
		span2[num] = (0, new Action<EToggleState>(OnClickTogItem));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
		}
	}

	public override void Refresh(EDangoBrawlBuffType buffType, bool isSelected, int gridIndex)
	{
		CurBuffType = buffType;
		string textStringId = ((buffType == EDangoBrawlBuffType.Buff) ? "DangoBrawlGeneral_1009" : "DangoBrawlGeneral_1010");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true, fireEvent);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false, fireEvent);
	}

	private void SetToggleState(bool state, bool fireEvent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, fireEvent, false, false);
		}
	}

	private void OnClickTogItem(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)toggleState == 1)
		{
			OnClickType?.Invoke(CurBuffType);
		}
	}

	private bool OnCanExecuteChange()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			return (int)extendToggle.GetToggleState() != 1;
		}
		return true;
	}
}
