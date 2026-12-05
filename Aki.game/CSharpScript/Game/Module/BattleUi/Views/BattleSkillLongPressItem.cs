using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillLongPressItem : UiPanelBase
{
	private enum ESkillLongPressItem
	{
		ProgressTex
	}

	public bool TargetActive;

	private UUITexture? ProgressTex;

	private bool IsBindEvent;

	private EInputAction? Action;

	private float Duration;

	private TimerHandle? Timer;

	private float StartTime;

	private bool IsFirstShow = true;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ProgressTex = GetTexture(0);
		UUITexture? progressTex = ProgressTex;
		if (progressTex != null)
		{
			progressTex.SetFillAmount(0f);
		}
		SetComponentActive(TargetActive);
	}

	protected override void OnBeforeShow()
	{
		BindEvents();
	}

	protected override void OnAfterHide()
	{
		UnbindEvents();
		ClearTimer();
	}

	protected override void OnBeforeDestroy()
	{
		UnbindEvents();
		ClearTimer();
	}

	private void BindEvents()
	{
		if (!IsBindEvent)
		{
			IsBindEvent = true;
			EventSystem.Instance.Add(EEventName.SkillLongPressStart, (Delegate)new Action<EInputAction>(OnSkillLongPressStart));
			EventSystem.Instance.Add(EEventName.SkillLongPressEnd, (Delegate)new Action<EInputAction>(OnSkillLongPressEnd));
		}
	}

	private void UnbindEvents()
	{
		if (IsBindEvent)
		{
			IsBindEvent = false;
			EventSystem.Instance.Remove(EEventName.SkillLongPressStart, (Delegate)new Action<EInputAction>(OnSkillLongPressStart));
			EventSystem.Instance.Remove(EEventName.SkillLongPressEnd, (Delegate)new Action<EInputAction>(OnSkillLongPressEnd));
		}
	}

	private void ClearTimer()
	{
		if (Timer != null)
		{
			TimerSystem.Instance.Remove(Timer);
			Timer = null;
		}
	}

	public void SetComponentActive(bool visibility)
	{
		if (TargetActive == visibility && !IsFirstShow)
		{
			return;
		}
		TargetActive = visibility;
		if (!InAsyncLoading())
		{
			IsFirstShow = false;
			SetActive(visibility);
			UUITexture? progressTex = ProgressTex;
			if (progressTex != null)
			{
				progressTex.SetFillAmount(0f);
			}
		}
	}

	public void SetAction(in EInputAction action)
	{
		Action = action;
	}

	public void SetDuration(float duration)
	{
		Duration = duration * (float)TimeUtil.Instance.InverseMillisecond;
	}

	private void OnSkillLongPressStart(EInputAction action)
	{
		EInputAction? action2 = Action;
		if (action2.HasValue && !(action2.GetValueOrDefault() != action) && !(Duration <= 0f))
		{
			StartProgress();
		}
	}

	private void OnSkillLongPressEnd(EInputAction action)
	{
		if (!(Action != action))
		{
			StopProgress();
			UUITexture? progressTex = ProgressTex;
			if (progressTex != null)
			{
				progressTex.SetFillAmount(0f);
			}
		}
	}

	public void StartProgress()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		ClearTimer();
		StartTime = (float)Time.Instance.WorldTime;
		int num = 20;
		Timer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			float num2 = (float)Time.Instance.WorldTime - StartTime;
			float num3 = Math.Min(1f, num2 / Duration);
			UUITexture? progressTex = ProgressTex;
			if (progressTex != null)
			{
				progressTex.SetFillAmount(num3);
			}
			if (num3 == 1f)
			{
				StopProgress();
			}
		}), (float)num, 1f, (Stat)null, (string)null, true);
	}

	private void StopProgress()
	{
		ClearTimer();
	}
}
