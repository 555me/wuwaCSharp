using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DrinksDialogBubble : UiPanelBase
{
	private static class EItem
	{
		public const int TexIcon = 0;

		public const int Txt = 1;

		public const int PanelGood = 2;
	}

	protected int EventHandle;

	protected TimerHandle? TimerDelay;

	protected LevelSequencePlayer? LevelSequence;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		LevelSequence = new LevelSequencePlayer(RootItem);
		LevelSequence.BindSequenceCloseEvent(OnSequenceStop);
		int roleId = DrinksModel.Instance.GetRoleId();
		SetRoleIcon("", GetTexture(0), roleId);
		SetUiActive(visibility: false);
	}

	public void ActivateBubble(string configId, bool isLike)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		SetUiActive(visibility: true);
		if (LevelSequence.IsPlayingSequence("Close"))
		{
			LevelSequence?.StopSequenceByKey("Close");
		}
		LevelSequence?.PlayOrReplaySequenceByName("Start");
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(isLike);
		}
		Nullable dialog = DrinksConfig.Instance.GetDialog(configId);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(configId);
		}
		if (EventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(EventHandle, (EAudioActionType)0, (Nullable)null);
		}
		AudioSystem instance = AudioSystem.Instance;
		DrinksDialog value = dialog.Value;
		EventHandle = instance.PostEvent(value.AudioEvent);
		if (TimerDelay != null)
		{
			TimerSystem.Instance.Remove(TimerDelay);
		}
		TimerSystemInstance instance2 = TimerSystem.Instance;
		TTimerAction val = (float _) =>
		{
			if (LevelSequence.IsPlayingSequence("Start"))
			{
				LevelSequence?.StopSequenceByKey("Start");
			}
			LevelSequence?.PlayOrReplaySequenceByName("Close");
			TimerDelay = null;
		};
		value = dialog.Value;
		TimerDelay = instance2.Delay(val, (float)value.Delay, (Stat)null, (string)null, true, 1f);
	}

	public void DeactivateBubble(bool force = false)
	{
		if (EventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(EventHandle, (EAudioActionType)0, (Nullable)null);
		}
		EventHandle = 0;
		if (TimerDelay != null)
		{
			TimerSystem.Instance.Remove(TimerDelay);
			TimerDelay = null;
		}
		if (IsUiActiveInHierarchy())
		{
			if (LevelSequence.IsPlayingSequence("Start"))
			{
				LevelSequence?.StopSequenceByKey("Start");
			}
			if (LevelSequence.IsPlayingSequence("Close"))
			{
				LevelSequence?.StopSequenceByKey("Close");
			}
			SetUiActive(visibility: false);
		}
	}

	private void OnSequenceStop(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			SetUiActive(visibility: false);
		}
	}
}
