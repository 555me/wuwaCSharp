using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ScratchTicketTabItem : GridProxyAbstract<ScratchTicketRoundData>
{
	private class EComponent
	{
		public const int TabToggle = 0;

		public const int RoundIcon = 1;

		public const int LockItem = 2;

		public const int FinishItem = 3;
	}

	private ScratchTicketRoundData? RoundData;

	private Action<ScratchTicketRoundData, ScratchTicketTabItem>? ClickToggleCallBack;

	public UiBehaviorLevelSequence? UiLevelSequence;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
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
		span2[num] = (0, new Action<EToggleState>(OnClickTabToggle));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreateImplement()
	{
		UiLevelSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiLevelSequence);
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)(() =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Invalid comparison between Unknown and I4
			return (int)GetExtendToggle(0).GetToggleState() == 0;
		}));
	}

	public override void Refresh(ScratchTicketRoundData data, bool isSelected, int gridIndex)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RoundData = data;
		ScratchCardRoundRe value = data.Config.Value;
		SetSpriteByPath(value.TogRoundIcon, GetSprite(1), setSize: false);
		EScratchTicketRoundState roundState = data.GetRoundState();
		GetItem(2).SetUIActive(roundState == EScratchTicketRoundState.Lock);
		GetItem(3).SetUIActive(roundState == EScratchTicketRoundState.Finish);
	}

	public void SetSelect(bool state, bool isFireEvent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleStateForce(val, isFireEvent, false, false);
	}

	private void OnClickTabToggle(EToggleState toggleState)
	{
		ClickToggleCallBack?.Invoke(RoundData, this);
	}

	public void SetClickToggleCallback(Action<ScratchTicketRoundData, ScratchTicketTabItem> callback)
	{
		ClickToggleCallBack = callback;
	}
}
