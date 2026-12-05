using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

public class MoraleLevelDecreaseView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EChildType
	{
		LevelText
	}

	private const float LEVEL_ANIM_DURATION = 500f;

	private const float LEVEL_ANIM_EXPIRED_TIME = 5000f;

	[StaticVariableRuleIgnore]
	private static readonly Stat TickStatsObject = Stat.Create("[MoraleLevelDecreaseView]OnTick", "", "");

	private UUIArtText? LevelText;

	private int StartLevel = 1;

	private int EndLevel = 1;

	private int CurrentLevel = 1;

	private float ProgressLevel = 1f;

	private float AnimSpeed;

	private bool IsEnableTick;

	private bool IsLevelAnimFinished;

	private float PassTime;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIArtText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelText = GetArtText(0);
		StartLevel = MoraleBattleModel.Instance.GetLastMoraleLevel();
		EndLevel = 1;
		UUIArtText? levelText = LevelText;
		if (levelText != null)
		{
			levelText.SetText(StartLevel.ToString());
		}
		CurrentLevel = StartLevel;
		ProgressLevel = CurrentLevel;
		int num = EndLevel - StartLevel;
		if (num != 0)
		{
			AnimSpeed = (float)num / 500f;
		}
	}

	protected override void OnBeforeDestroy()
	{
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, OnSequenceNetworkStart);
		UiViewSequence?.AddSequenceFinishEvent("Start", OnStartAnimEnd);
		UiViewSequence?.AddSequenceFinishEvent("Close", OnCloseAnimEnd);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PlotNetworkStart, (Delegate)new Action<PlotInfo>(OnSequenceNetworkStart));
		UiViewSequence.RemoveSequenceFinishEvent("Start", OnStartAnimEnd);
		UiViewSequence?.RemoveSequenceFinishEvent("Close", OnCloseAnimEnd);
	}

	protected override void OnTick(float delta)
	{
		if (IsEnableTick)
		{
			float num = delta * AnimSpeed;
			PassTime += delta;
			ProgressLevel += num;
			CurrentLevel = Math.Max(EndLevel, (int)Math.Round(ProgressLevel));
			UUIArtText? levelText = LevelText;
			if (levelText != null)
			{
				levelText.SetText(CurrentLevel.ToString());
			}
			if (CurrentLevel == EndLevel || PassTime > 5000f)
			{
				AnimSpeed = 0f;
				IsEnableTick = false;
				IsLevelAnimFinished = true;
				TryCloseMe();
			}
		}
	}

	private void OnStartAnimEnd(string s)
	{
		if (AnimSpeed < 0f)
		{
			IsEnableTick = true;
		}
		else
		{
			TryCloseMe();
		}
	}

	private void OnCloseAnimEnd(string s)
	{
		if (IsLevelAnimFinished && MoraleBattleModel.Instance.GetMoraleIndomitableLevel() > 1)
		{
			UiManager.Instance.OpenView(EUiViewName.MoraleIndomitableLevelView);
		}
	}

	private void OnSequenceNetworkStart(PlotInfo plotInfo)
	{
		TryCloseMe();
	}

	private void TryCloseMe()
	{
		IsEnableTick = false;
		if (!IsHideOrHiding)
		{
			CloseMe();
		}
	}
}
