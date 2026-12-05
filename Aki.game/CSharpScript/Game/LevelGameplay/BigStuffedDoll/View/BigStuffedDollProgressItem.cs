using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll.View;

public class BigStuffedDollProgressItem : UiPanelBase
{
	private class EViewComponent
	{
		public const int ProgressSprite = 0;

		public const int AdditionItem = 1;

		public const int ProgressText = 2;

		public const int Effect = 3;
	}

	private const string ADD_SCORE_ANIMNAME = "Add";

	private const string SUB_SCORE_ANIMNAME = "Subtract";

	private const string QTE_EVENTKEY1 = "BrokenRockEventKey1";

	private const string QTE_EVENTKEY2 = "BrokenRockEventKey2";

	private const string QTE_EVENTKEY3 = "BrokenRockEventKey3";

	private const string QTE_EVENTKEY4 = "BrokenRockEventKey4";

	private const string QTE_EVENTKEY5 = "BrokenRockEventKey5";

	private const float QTE_EVENTKEY_PROGRESS2 = 0.2f;

	private const float QTE_EVENTKEY_PROGRESS3 = 0.4f;

	private const float QTE_EVENTKEY_PROGRESS4 = 0.6f;

	private const float QTE_EVENTKEY_PROGRESS5 = 0.8f;

	private float ProgressBarWidth;

	private float CurrentPerformanceScore;

	public float ScoreMax;

	public float AutoIncreaseScore;

	private float LastProgress;

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUIItem item = GetItem(1);
		ProgressBarWidth = item.GetWidth();
		item.SetStretchLeft(0f);
		item.SetStretchRight(ProgressBarWidth);
		item.SetUIActive(true);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		CurrentPerformanceScore = 0f;
	}

	public void Init(BrokenRockConfig config)
	{
		ScoreMax = ((config.ScoreMax != 0) ? config.ScoreMax : 100);
		AutoIncreaseScore = config.ScoreUp;
		LevelGeneralNetworks.RequestEntitySendEvent(BigStuffedDollModel.Instance.BrokenRockEntityCreatureDataId, "BrokenRockEventKey1");
		UpdateProgressText();
		GetSprite(0).SetFillAmount(0f);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetAnchorOffsetX(ProgressBarWidth * -0.5f);
		}
	}

	public void Init(BrokenRockConfig config)
	{
		ScoreMax = ((config.ScoreMax != 0) ? config.ScoreMax : 100);
		AutoIncreaseScore = config.ScoreUp;
		LevelGeneralNetworks.RequestEntitySendEvent(BigStuffedDollModel.Instance.BrokenRockEntityCreatureDataId, "BrokenRockEventKey1");
		UpdateProgressText();
		GetSprite(0).SetFillAmount(0f);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetAnchorOffsetX(ProgressBarWidth * -0.5f);
		}
	}

	public void OnTick(float delta)
	{
		if (BigStuffedDollModel.Instance.GetGameStage() == EGameStage.GamePlaying)
		{
			float num = delta / 1000f;
			if (AutoIncreaseScore != 0f)
			{
				AddScore(num * AutoIncreaseScore, playAnim: false);
			}
			UpdateAddItem(num);
			ProcessProgressEvent();
		}
	}

	public void AddScore(float score, bool playAnim = true)
	{
		BigStuffedDollModel instance = BigStuffedDollModel.Instance;
		if (playAnim)
		{
			CurrentPerformanceScore = instance.CurrentScore;
		}
		instance.CurrentScore = MathCommon.Clamp(instance.CurrentScore + score, 0f, ScoreMax);
		float num = UpdateProgressText();
		if (playAnim)
		{
			UUIItem? item = GetItem(1);
			float progress = GetProgress(CurrentPerformanceScore);
			item.SetStretchLeft(ProgressBarWidth * progress);
			item.SetStretchRight(ProgressBarWidth * (1f - num));
			LevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
			LevelSequencePlayer.PlayLevelSequenceByName((score >= 0f) ? "Add" : "Subtract");
		}
		else
		{
			GetSprite(0).SetFillAmount(num);
		}
	}

	private void UpdateAddItem(float deltaSecond)
	{
		float currentProgress = GetCurrentProgress();
		CurrentPerformanceScore = MathCommon.Clamp(CurrentPerformanceScore + deltaSecond * 10f, 0f, BigStuffedDollModel.Instance.CurrentScore);
		float progress = GetProgress(CurrentPerformanceScore);
		GetSprite(0).SetFillAmount(progress);
		UUIItem? item = GetItem(1);
		item.SetStretchLeft(ProgressBarWidth * progress);
		item.SetStretchRight(ProgressBarWidth * (1f - currentProgress));
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetAnchorOffsetX(ProgressBarWidth * (progress - 0.5f));
		}
	}

	private void ProcessProgressEvent()
	{
		BigStuffedDollModel instance = BigStuffedDollModel.Instance;
		float currentProgress = GetCurrentProgress();
		if (currentProgress > 0.2f && LastProgress <= 0.2f)
		{
			LevelGeneralNetworks.RequestEntitySendEvent(instance.BrokenRockEntityCreatureDataId, "BrokenRockEventKey2");
		}
		else if (currentProgress > 0.4f && LastProgress <= 0.4f)
		{
			LevelGeneralNetworks.RequestEntitySendEvent(instance.BrokenRockEntityCreatureDataId, "BrokenRockEventKey3");
		}
		else if (currentProgress > 0.6f && LastProgress <= 0.6f)
		{
			LevelGeneralNetworks.RequestEntitySendEvent(instance.BrokenRockEntityCreatureDataId, "BrokenRockEventKey4");
		}
		else if (currentProgress > 0.8f && LastProgress <= 0.8f)
		{
			LevelGeneralNetworks.RequestEntitySendEvent(instance.BrokenRockEntityCreatureDataId, "BrokenRockEventKey5");
		}
		if (currentProgress >= 1f)
		{
			instance.GameResult = true;
			instance.EnterNextGameStage();
		}
		LastProgress = currentProgress;
	}

	private float UpdateProgressText()
	{
		UUIText text = GetText(2);
		LguiUtil.Instance.SetLocalTextNew(text, "TeddyBear_Progress");
		string text2 = text.GetText();
		float currentProgress = GetCurrentProgress();
		int currentProgressPercent = GetCurrentProgressPercent();
		text.SetText($"{text2}:{currentProgressPercent}%", true);
		return currentProgress;
	}

	public float GetCurrentProgress()
	{
		if (ScoreMax == 0f)
		{
			return 1f;
		}
		return GetProgress(BigStuffedDollModel.Instance.CurrentScore);
	}

	public int GetCurrentProgressPercent()
	{
		if (ScoreMax == 0f)
		{
			return 100;
		}
		return Math.Min(100, (int)Math.Floor(GetCurrentProgress() * 100f));
	}

	private float GetProgress(float score)
	{
		if (ScoreMax == 0f)
		{
			return 1f;
		}
		return score / ScoreMax;
	}
}
