using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollGrabMachineCountDownView : UiViewBase
{
	private enum EViewComponent
	{
		PnlTips
	}

	private UUIItem? PnlTips;

	public DollGrabMachineCountDownView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		PnlTips = GetItem(0);
		UUIItem? pnlTips = PnlTips;
		if (pnlTips != null)
		{
			pnlTips.SetAnchorOffsetY(0f);
		}
		EventSystem.Instance.Add<EDollGrabMachineEndReason>(EEventName.OnDollGrabMachineEnd, OnDollGrabMachineEnd);
	}

	protected override void OnAfterPlayStartSequence()
	{
		EventSystem.Instance.Emit(EEventName.OnDollGrabMachineEndCoolDown);
		EventSystem.Instance.Remove<EDollGrabMachineEndReason>(EEventName.OnDollGrabMachineEnd, OnDollGrabMachineEnd);
		CloseMe();
	}

	private void OnDollGrabMachineEnd(EDollGrabMachineEndReason reason)
	{
		UiBehaviorLevelSequence? uiViewSequence = UiViewSequence;
		if (uiViewSequence != null && uiViewSequence.IsInSequence())
		{
			UiViewSequence?.StopSequenceByKey("Start");
		}
	}
}
