using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Battle;

public class PinballBattleRoleDetailTabItem : GridProxyAbstract<EPinballBattleRoleDetailTabType>
{
	private enum EPinballBattleRoleDetailTabItemComp
	{
		Toggle,
		Name
	}

	private EPinballBattleRoleDetailTabType Data;

	public Action<EPinballBattleRoleDetailTabType>? OnSelectCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleStateChange));
		BtnBindInfo = list2;
	}

	public override void Refresh(EPinballBattleRoleDetailTabType data, bool isSelected, int gridIndex)
	{
		Data = data;
		string textStringId = null;
		switch (data)
		{
		case EPinballBattleRoleDetailTabType.Buff:
			textStringId = "Pinaball_inside_State";
			break;
		case EPinballBattleRoleDetailTabType.Attr:
			textStringId = "Pinaball_inside_Attribute";
			break;
		case EPinballBattleRoleDetailTabType.Skill:
			textStringId = "Pinaball_inside_Skill";
			break;
		}
		LguiUtil.Instance.TrySetLocalTextNew(GetText(1), textStringId);
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: true);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, fireEvent, false, false);
		}
		OnSelectCallBack?.Invoke(Data);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, fireEvent, false, false);
		}
	}
}
