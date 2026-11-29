using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

public class DropCatchGameplayLeftMsgView : UiPanelBase
{
	private UiSequencePlayer? SequencePlayer;

	private TimerHandle? TimerHandle;

	public Action<bool>? ActiveCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		SequencePlayer.BindOnEndSequenceEvent(OnEndSequence);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	protected override void OnBeforeShow()
	{
		IDropCatchGameplayLeftMsgParams dropCatchGameplayLeftMsgParams = OpenParam as IDropCatchGameplayLeftMsgParams;
		switch (dropCatchGameplayLeftMsgParams.Type)
		{
		case EDropCatchGameplayLeftMsgType.Gameplay:
		{
			UUIItem? item3 = GetItem(1);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUIItem? item4 = GetItem(2);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			break;
		}
		case EDropCatchGameplayLeftMsgType.DropItem:
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			break;
		}
		}
		LguiUtil.Instance.TrySetLocalTextNew(GetText(0), dropCatchGameplayLeftMsgParams.TextId);
		if (!StringUtils.IsEmpty(dropCatchGameplayLeftMsgParams.Icon))
		{
			TrySetSpriteByPath(dropCatchGameplayLeftMsgParams.Icon, GetSprite(3), setSize: true);
		}
	}

	protected override void OnAfterShow()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		UiSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsSequenceInPlaying("Start"))
		{
			SequencePlayer?.ReplaySequence("Start");
		}
		else
		{
			SequencePlayer?.StopSequenceByKey("Close");
			SequencePlayer?.PlaySequence("Start");
		}
		ActiveCallback?.Invoke(obj: true);
		ClearTimer();
		IDropCatchGameplayLeftMsgParams dropCatchGameplayLeftMsgParams = OpenParam as IDropCatchGameplayLeftMsgParams;
		if (dropCatchGameplayLeftMsgParams.Duration.HasValue)
		{
			TimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				SequencePlayer?.PlaySequence("Close");
			}), dropCatchGameplayLeftMsgParams.Duration.Value * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
		}
	}

	private void OnEndSequence(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			Hide();
		}
	}

	private void ClearTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(TimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
		}
		TimerHandle = null;
	}

	protected override void OnAfterHide()
	{
		ActiveCallback?.Invoke(obj: false);
	}

	protected override void OnBeforeDestroy()
	{
		ClearTimer();
	}
}
