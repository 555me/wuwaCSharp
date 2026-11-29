using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleArrowScore : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int SpriteExpress = 0;

		public const int ArtTextScore = 1;

		public const int TextTime = 2;

		public const int EffectDouble = 3;
	}

	private static class ELevelSequence
	{
		public const string None = "None";

		public const string Start = "Start";

		public const string Score = "Score";

		public const string Scoring = "Scoring";

		public const string Double = "Double";

		public const string Close = "Close";

		public const string Loop = "Loop";
	}

	private static class EExpressDefine
	{
		public const string None = "None";

		public const string Close = "SP_ScoreExpress1";

		public const string Double = "SP_ScoreExpress2";

		public const string Open = "SP_ScoreExpress3";
	}

	private const int CONSECUTIVE_SCORE_DURATION = 5000;

	private const int SCORE_ANIM_DURATION = 500;

	protected UUISprite? SpriteExpress;

	protected UUIArtText? ArtTextScore;

	protected UUIText? TextTime;

	protected UUIItem? EffectDouble;

	private LevelSequencePlayer? SequencePlayer;

	private int BigScoreThreshold = 10;

	private string CurSeqState = "None";

	private float EndSeqTime;

	private string ExpressState = "None";

	private bool NeedDoubleEffect;

	private readonly DigitScroll DigitScroll = new DigitScroll();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceCloseEvent(OnCloseEvent);
		SpriteExpress = GetSprite(0);
		ArtTextScore = GetArtText(1);
		TextTime = GetText(2);
		EffectDouble = GetItem(3);
		InstanceDungeon value = GameModeModel.Instance.InstanceDungeon.Value;
		int id = value.Id;
		Nullable levelByInstId = MotorcycleArrowConfig.Instance.GetLevelByInstId(id);
		int bigScoreThreshold;
		if (!levelByInstId.HasValue)
		{
			bigScoreThreshold = 10;
		}
		else
		{
			MotorFightMainLevel valueOrDefault = levelByInstId.GetValueOrDefault();
			bigScoreThreshold = valueOrDefault.BigScore;
		}
		BigScoreThreshold = bigScoreThreshold;
		UUIArtText? artTextScore = ArtTextScore;
		if (artTextScore != null)
		{
			artTextScore.SetText("0");
		}
		DigitScroll.Init(0f, 0f, 500f);
		SetExpressState("SP_ScoreExpress1");
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer.Clear();
		SequencePlayer = null;
	}

	protected override void OnBeforeShow()
	{
		OnAddEventListener();
		MotorcycleArrowSubModel motorcycleArrowSubModel = (MotorcycleArrowSubModel)KuroSimpleCombatController.Instance.CurSubModel;
		OnMotorArrowScoreUpdate(motorcycleArrowSubModel.Score);
		PlayLevelSequence("Start", bRestart: false);
	}

	protected override void OnBeforeHide()
	{
		OnRemoveEventListener();
	}

	protected void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MotorArrowScoreUpdate, (Delegate)new Action<int>(OnMotorArrowScoreUpdate));
	}

	protected void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MotorArrowScoreUpdate, (Delegate)new Action<int>(OnMotorArrowScoreUpdate));
	}

	protected void OnMotorArrowScoreUpdate(int score)
	{
		float num = DigitScroll.SetTarget(score);
		if (num <= 0f)
		{
			return;
		}
		if (num > (float)BigScoreThreshold)
		{
			NeedDoubleEffect = true;
			PlayLevelSequence("Double", bRestart: true);
		}
		else if (!(CurSeqState == "Double"))
		{
			if (CurSeqState == "Score")
			{
				PlayLevelSequence("Scoring", bRestart: false);
			}
			else if (CurSeqState == "Loop")
			{
				PlayLevelSequence("Score", bRestart: false);
			}
		}
	}

	public void OnTick(float delta)
	{
		MotorcycleArrowSubModel motorcycleArrowSubModel = (MotorcycleArrowSubModel)KuroSimpleCombatController.Instance.CurSubModel;
		if (motorcycleArrowSubModel == null)
		{
			return;
		}
		TextTime.SetText(MotorcycleUtil.TimeFormat((float)(Time.Instance.WorldTimeSeconds - (double)motorcycleArrowSubModel.LevelStartTime)), true);
		if (!DigitScroll.IsFinished())
		{
			float num = DigitScroll.Tick(delta);
			UUIArtText? artTextScore = ArtTextScore;
			if (artTextScore != null)
			{
				artTextScore.SetText(MotorcycleUtil.CompactNumberFormat((float)Math.Floor(num)));
			}
		}
		else if (NeedDoubleEffect)
		{
			PlayerEffectDouble();
			NeedDoubleEffect = false;
		}
		if (EndSeqTime > 0f && (float)Time.Instance.WorldTimeSeconds >= EndSeqTime)
		{
			EndSeqTime = 0f;
			PlayLevelSequence("Loop", bRestart: false);
		}
	}

	private void OnCloseEvent(string sequenceName)
	{
		if (sequenceName == "Start" || sequenceName == "Double")
		{
			PlayLevelSequence("Loop", bRestart: false);
		}
	}

	private void PlayLevelSequence(string state, bool bRestart)
	{
		if (CurSeqState == state && !bRestart)
		{
			UpdateEndSeqTime(state);
			return;
		}
		CurSeqState = state;
		switch (state)
		{
		case "Double":
		case "Scoring":
		case "Score":
			SetExpressState("SP_ScoreExpress2");
			break;
		case "Start":
		case "Close":
			SetExpressState("SP_ScoreExpress1");
			break;
		default:
			if (DigitScroll.Target > 0f)
			{
				SetExpressState("SP_ScoreExpress3");
			}
			break;
		}
		UpdateEndSeqTime(state);
		SequencePlayer.StopPlayingSequence();
		SequencePlayer.PlayOrReplaySequenceByName(state);
	}

	private void UpdateEndSeqTime(string state)
	{
		if (state == "Scoring" || state == "Score")
		{
			EndSeqTime = (float)Time.Instance.WorldTimeSeconds + 5000f;
		}
		else
		{
			EndSeqTime = 0f;
		}
	}

	private void SetExpressState(string state)
	{
		if (!(ExpressState == state))
		{
			ExpressState = state;
			SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(state), SpriteExpress, setSize: false);
		}
	}

	private void PlayerEffectDouble()
	{
		EffectDouble.SetUIActive(false);
		EffectDouble.SetUIActive(true);
	}
}
