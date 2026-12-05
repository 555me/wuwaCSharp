using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackMarksIconItem : UiPanelBase
{
	private class EComponentType
	{
		public const int IconItem = 0;

		public const int ProgressSprite = 1;

		public const int SkillIconTexture = 2;

		public const int SkillIconMaskTexture = 3;

		public const int BgSprite = 4;
	}

	private UiSequencePlayer? SequencePlayer;

	private QuickHackMarkInstance? Mark;

	private int MarkId;

	private Action<int>? OnFinish;

	private TimerHandle? Timer;

	private int LoopAudioEventHandle;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		StopLoopAudio();
		TimerHandle? timer = Timer;
		if (timer != null)
		{
			timer.Remove();
		}
		Timer = null;
		OnFinish = null;
		Mark?.UnRegisterOnProgressChange();
		Mark = null;
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public int GetMarkId()
	{
		return MarkId;
	}

	public void StartPerform(QuickHackMarkInstance mark, Action<int> onFinish)
	{
		Mark = mark;
		MarkId = mark.GetId();
		string iconPath = mark.GetIconPath();
		bool flag = !StringUtils.IsBlank(iconPath);
		UUITexture iconTexture = GetTexture(2);
		UUITexture iconMaskTexture = GetTexture(3);
		SequencePlayer.PlaySequencePurely("Start");
		UpdateColorStyle(isRed: true);
		((UUIItem)iconTexture).SetUIActive(false);
		((UUIItem)iconMaskTexture).SetUIActive(false);
		if (flag)
		{
			SetTextureByPath(iconPath, iconTexture, null, (bool result) =>
			{
				if (result)
				{
					((UUIItem)iconTexture).SetUIActive(true);
				}
			});
			SetTextureByPath(iconPath, iconMaskTexture, null, (bool result) =>
			{
				if (result)
				{
					((UUIItem)iconMaskTexture).SetUIActive(true);
				}
			});
		}
		OnFinish = onFinish;
		mark.RegisterOnProgressChange(UpdateProgress);
		mark.RegisterOnStateChange(OnStateChange);
		UpdateState(null, mark.GetCurrentState());
		UpdateProgress(mark.GetCurrentProgress());
	}

	private void UpdateProgress(double progress)
	{
		GetSprite(1).SetFillAmount((float)progress);
		GetTexture(3).SetFillAmount((float)progress);
	}

	private void OnStateChange(EQuickHackMarkState lastState, EQuickHackMarkState state)
	{
		UpdateState(lastState, state);
	}

	private void UpdateState(EQuickHackMarkState? lastState, EQuickHackMarkState state)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		if (state == EQuickHackMarkState.Upload)
		{
			StartLoopAudio();
			return;
		}
		if (lastState == EQuickHackMarkState.Upload)
		{
			StopLoopAudio();
			AudioSystem.Instance.PostEvent("play_ui_focus_mode_scanning_qh_done");
		}
		if (state == EQuickHackMarkState.Duration)
		{
			QuickHackMarkInstance? mark = Mark;
			object obj;
			if (mark == null)
			{
				obj = null;
			}
			else
			{
				EntityHandle? owner = mark.GetOwner();
				if (owner == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = owner.Entity;
					obj = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemQuickHackComponent>() : null);
				}
			}
			if (obj != null)
			{
				UpdateColorStyle(isRed: false);
			}
		}
		if (state == EQuickHackMarkState.Finish)
		{
			Mark?.UnRegisterOnProgressChange();
			Mark?.UnRegisterOnStateChange();
			Timer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				FinishPerform();
			}), 100f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void FinishPerform()
	{
		Timer = null;
		SequencePlayer?.StopSequenceByKey("Start");
		OnFinish?.Invoke(MarkId);
		OnFinish = null;
		Mark = null;
	}

	private void StartLoopAudio()
	{
		if (LoopAudioEventHandle == 0)
		{
			int num = AudioSystem.Instance.PostEvent("play_ui_focus_mode_scanning_loop");
			if (num != 0)
			{
				LoopAudioEventHandle = num;
				EventSystem.Instance.Add(EEventName.OnQuickHackClose, (Action)OnQuickHackClose);
			}
		}
	}

	private void OnQuickHackClose()
	{
		StopLoopAudio();
	}

	private void StopLoopAudio()
	{
		if (LoopAudioEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(LoopAudioEventHandle, (EAudioActionType)0, (Nullable)null);
			LoopAudioEventHandle = 0;
			EventSystem.Instance.Remove(EEventName.OnQuickHackClose, (Action)OnQuickHackClose);
		}
	}

	private void UpdateColorStyle(bool isRed)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		string text = (isRed ? "#FF4F4BFF" : "#6CF4F8FF");
		((UUIItem)GetTexture(2)).SetColor(FColor.FromHex(text));
		SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(isRed ? "QuickHackMarkBackgroundRed" : "QuickHackMarkBackgroundBlue"), GetSprite(4), setSize: false);
		SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(isRed ? "QuickHackMarkProgressRed" : "QuickHackMarkProgressBlue"), GetSprite(1), setSize: false);
	}
}
