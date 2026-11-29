using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleHonamiStoryLeaveButton : BattleEntranceButton
{
	private enum EComponentType
	{
		LeaveButton
	}

	private UiSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		index = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(index);
		CollectionsMarshal.SetCount(list2, index);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnLeaveClick));
		BtnBindInfo = list2;
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.TopButton);
		bool flag = CanSafeLeave();
		SequencePlayer = new UiSequencePlayer(RootItem);
		SequencePlayer.PlaySequencePurely(flag ? "Sucs" : "Start");
		AddEvents();
	}

	public override void Reset()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
		RemoveEvents();
		base.Reset();
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnHonamiStoryLeaveButtonUpdate, (Action)OnSafeLeaveUpdate);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnHonamiStoryLeaveButtonUpdate, (Action)OnSafeLeaveUpdate);
	}

	private void OnSafeLeaveUpdate()
	{
		if (CanSafeLeave())
		{
			SequencePlayer?.StopPrevSequence(needEvent: false, toLastFrame: true);
			SequencePlayer?.PlaySequencePurely("Sucs");
		}
	}

	private static void OnLeaveClick()
	{
		HonamiStoryController.Instance.TryHonamiStoryInstLeave();
	}

	private static bool CanSafeLeave()
	{
		return HonamiStoryModel.Instance.CanSafeLeave;
	}
}
