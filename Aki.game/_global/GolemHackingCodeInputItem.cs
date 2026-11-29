using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class GolemHackingCodeInputItem : GridProxyAbstract<GolemHackingInputInfo>
{
	private enum EDefine
	{
		PanelEmpty,
		PanelEnterCode,
		TxtEnter,
		PanelReadyEnter,
		TxtReadyCode,
		PanelLockState
	}

	private const int INTERVAL_TIME = 80;

	public Action? OnBarAnimEnd;

	protected GolemHackingInputInfo? InputData;

	protected LevelSequencePlayer? SequencePlayer;

	protected TimerHandle? TimerHandle;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		SequencePlayer.BindSequenceCloseEvent(OnSequenceEnded);
	}

	public override void Refresh(GolemHackingInputInfo data, bool isSelected, int gridIndex)
	{
		EGolemHackingInputState? oldState = InputData?.State;
		InputData = data;
		if (TimerHandle != null)
		{
			if (TimerHandle.Valid())
			{
				TimerSystem.Instance.Remove(TimerHandle);
			}
			TimerHandle = null;
		}
		PlayAnim(oldState);
		UpdateInfo();
	}

	protected void PlayAnim(EGolemHackingInputState? oldState)
	{
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		LevelSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsPlayingSequence("Sle"))
		{
			SequencePlayer?.StopSequenceByKey("Sle", needEvent: false, toLastFrame: true);
		}
		LevelSequencePlayer? sequencePlayer2 = SequencePlayer;
		if (sequencePlayer2 != null && sequencePlayer2.IsPlayingSequence("Reset"))
		{
			SequencePlayer?.StopSequenceByKey("Reset", needEvent: false, toLastFrame: true);
		}
		LevelSequencePlayer? sequencePlayer3 = SequencePlayer;
		if (sequencePlayer3 != null && sequencePlayer3.IsPlayingSequence("Success"))
		{
			SequencePlayer?.StopSequenceByKey("Success", needEvent: false, toLastFrame: true);
		}
		LevelSequencePlayer? sequencePlayer4 = SequencePlayer;
		if (sequencePlayer4 != null && sequencePlayer4.IsPlayingSequence("Fail"))
		{
			SequencePlayer?.StopSequenceByKey("Fail", needEvent: false, toLastFrame: true);
		}
		if (InputData.AnimIndex > 0)
		{
			int num = 80 * (InputData.AnimIndex - 1);
			if (num == 0)
			{
				SequencePlayer?.PlayOrReplaySequenceByName(InputData.AnimName);
				return;
			}
			TimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				SequencePlayer?.PlayOrReplaySequenceByName(InputData.AnimName);
			}), (float)num, (Stat)null, (string)null, true, 1f);
		}
		else if (oldState.HasValue && oldState == EGolemHackingInputState.Enterring && InputData.State == EGolemHackingInputState.Occupy)
		{
			SequencePlayer?.PlayOrReplaySequenceByName("Sle");
		}
	}

	public void UpdateInfo()
	{
		EGolemHackingInputState state = InputData.State;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(state == EGolemHackingInputState.Empty);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(state == EGolemHackingInputState.Enterring);
		}
		UUIItem? item3 = GetItem(1);
		if (item3 != null)
		{
			item3.SetUIActive(state == EGolemHackingInputState.Occupy);
		}
		UUIItem? item4 = GetItem(5);
		if (item4 != null)
		{
			item4.SetUIActive(state == EGolemHackingInputState.Block);
		}
		switch (state)
		{
		case EGolemHackingInputState.Empty:
		case EGolemHackingInputState.Block:
			break;
		case EGolemHackingInputState.Occupy:
		{
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(InputData.Code, true);
			}
			break;
		}
		default:
		{
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.SetText(InputData.Code, true);
			}
			break;
		}
		}
	}

	public void EnterInputCode(string code)
	{
		if (InputData.State == EGolemHackingInputState.Enterring)
		{
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.SetText(code, true);
			}
		}
	}

	public void ClearInputCode()
	{
		if (InputData.State == EGolemHackingInputState.Enterring)
		{
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.SetText("", true);
			}
		}
	}

	private void OnSequenceEnded(string sequenceName)
	{
		if (sequenceName == "Success" || sequenceName == "Fail")
		{
			OnBarAnimEnd?.Invoke();
		}
	}
}
