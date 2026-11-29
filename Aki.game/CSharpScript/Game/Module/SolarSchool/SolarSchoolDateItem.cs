using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolDateItem : UiPanelBase
{
	private class EComponents
	{
		public const int TexBg = 0;

		public const int TxtWeek = 1;

		public const int TxtTime = 2;

		public const int ArtTxtMonth = 3;

		public const int ArtTxtDay = 4;

		public const int PnlTxtTime = 5;
	}

	private const string ANIM_TO_DAY = "ToDay";

	private const string ANIM_TO_DUSK = "ToDusk";

	private const string ANIM_DAY = "Day";

	private const string ANIM_DUSK = "Dusk";

	private LevelSequencePlayer? SequencePlayer;

	private ESolarSchoolMapTimePhase? TimePhase;

	private Action? TransitionFinish;

	private string? PlayingAnim;

	private bool DateChangePending;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIArtText));
		num2++;
		span[num2] = (4, typeof(UUIArtText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceCloseEvent(OnSequenceFinish);
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
		}
		SetTimeText(string.Empty);
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
	}

	public void Refresh()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (!instance.IsInGamePlay)
		{
			SetTimeText(string.Empty);
			return;
		}
		SolarSchoolTimeData timeData = instance.TimeData;
		ESolarSchoolMapTimePhase displayMapTimePhase = timeData.DisplayMapTimePhase;
		if (TimePhase != displayMapTimePhase && instance.HasDaySmallTransitionUnplayed)
		{
			DateChangePending = true;
			instance.ClearDaySmallTransitionUnplayed();
			PlayPhaseAnim(displayMapTimePhase);
		}
		else
		{
			RefreshTimeText(timeData);
			PlayPhaseAnim(displayMapTimePhase);
		}
	}

	private void RefreshTimeText(SolarSchoolTimeData time)
	{
		DateChangePending = false;
		RefreshDate(time.Month, time.Day);
		RefreshWeekday(time.DayOfWeek);
		SetTimeText(GetDayIndexText(time.DayIndex));
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (!(eventName != "Sequence_Date_Change") && DateChangePending)
		{
			RefreshTimeText(SolarSchoolGamePlayModel.Instance.TimeData);
		}
	}

	private void PlayPhaseAnim(ESolarSchoolMapTimePhase phase)
	{
		if (TimePhase != phase && SolarSchoolGamePlayModel.Instance.GetSlotTransitionUnplayed())
		{
			PlayTimeSlotTransition(phase, null);
		}
		else
		{
			SnapBgIfNeeded(phase);
		}
	}

	public bool PlayTimeSlotTransition(ESolarSchoolMapTimePhase phase, Action? onFinish)
	{
		if (TimePhase == phase || SequencePlayer == null)
		{
			return false;
		}
		FinishTransition();
		TimePhase = phase;
		TransitionFinish = onFinish;
		PlayingAnim = ((phase == ESolarSchoolMapTimePhase.Dusk) ? "ToDusk" : "ToDay");
		SequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
		SequencePlayer.PlaySequencePurely(PlayingAnim, blockClick: true);
		return true;
	}

	public void StopTimeSlotTransition()
	{
		if (PlayingAnim != null)
		{
			TransitionFinish = null;
			SequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
			PlayingAnim = null;
			FlushDateChangeIfPending();
		}
	}

	private void SnapBgIfNeeded(ESolarSchoolMapTimePhase phase)
	{
		if (TimePhase != phase && PlayingAnim == null)
		{
			TimePhase = phase;
			SequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
			SequencePlayer?.PlaySequencePurely((phase == ESolarSchoolMapTimePhase.Dusk) ? "Dusk" : "Day", blockClick: false, playReverse: false, null, null, bJumpToLastFrame: true);
		}
	}

	private void OnSequenceFinish(string sequenceName)
	{
		if (!(sequenceName != PlayingAnim))
		{
			PlayingAnim = null;
			FlushDateChangeIfPending();
			FinishTransition();
		}
	}

	private void FlushDateChangeIfPending()
	{
		if (DateChangePending)
		{
			RefreshTimeText(SolarSchoolGamePlayModel.Instance.TimeData);
		}
	}

	private void FinishTransition()
	{
		Action? transitionFinish = TransitionFinish;
		TransitionFinish = null;
		transitionFinish?.Invoke();
	}

	public void SetDate(int month, int day, int periodId)
	{
		RefreshDate(month, day);
		RefreshWeekday(SolarSchoolUtils.GetDayOfWeek(month, day));
		SetUiActive(visibility: true);
		SetTimeText(string.Empty);
		PlayPhaseAnim(SolarSchoolTimeData.GetMapTimePhase((ESolarSchoolTimeSlot)periodId));
	}

	public void SetDateByDayIndex(int dayIndex, ESolarSchoolTimeSlot slot)
	{
		RefreshDateByDayIndex(dayIndex);
		SnapBgIfNeeded(SolarSchoolTimeData.GetMapTimePhase(slot));
	}

	public void SetDateByDayIndexDuringDayTransition(int dayIndex, ESolarSchoolTimeSlot slot)
	{
		RefreshDateByDayIndex(dayIndex);
		TimePhase = SolarSchoolTimeData.GetMapTimePhase(slot);
	}

	private void RefreshDateByDayIndex(int dayIndex)
	{
		var (month, day) = SolarSchoolUtils.GetMonthDay(dayIndex);
		RefreshDate(month, day);
		RefreshWeekday(SolarSchoolUtils.GetDate(dayIndex).DayOfWeek);
		SetTimeText(GetDayIndexText(dayIndex));
	}

	private void SetTimeText(string text)
	{
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(!string.IsNullOrEmpty(text));
		}
	}

	private void RefreshDate(int month, int day)
	{
		UUIArtText? artText = GetArtText(3);
		if (artText != null)
		{
			artText.SetText(month.ToString("D2") + "/");
		}
		UUIArtText? artText2 = GetArtText(4);
		if (artText2 != null)
		{
			artText2.SetText(day.ToString("D2"));
		}
	}

	private void RefreshWeekday(DayOfWeek? dayOfWeek)
	{
		if (dayOfWeek.HasValue)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(SolarSchoolUtils.GetWeekdayText(dayOfWeek.Value), true);
			}
		}
	}

	private string GetDayIndexText(int dayIndex)
	{
		return string.Empty;
	}
}
