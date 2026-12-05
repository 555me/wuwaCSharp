using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class ShipTowerScoreItem : BaseScoreItem
{
	private enum EComponent
	{
		ProgressSprite,
		BuffIconTexture,
		ProgressText,
		Button,
		PointItem
	}

	private const int MAX_SMOOTH_TIME = 200;

	private const int SHIP_TOWER_SCORE_GROUP_ID = 2304;

	[StaticVariableRuleIgnore]
	private static readonly Stat TickStatsObject = Stat.Create("[BattleView]ShipTowerScoreItemTick", "", "");

	private LevelSequencePlayer? LevelSequencePlayer;

	private UUIText ProgressText;

	private IReadOnlyList<BattleScoreLevelConf>? CurScoreLevelConfigList;

	private Nullable CurScoreLevelConfig;

	private Nullable MinScoreLevelConfig;

	private Nullable MaxScoreLevelConfig;

	private bool HasValidConfig;

	private float TickStartScore;

	private float TickEndScore;

	private float TickScore;

	private int MaxScore;

	private float SmoothTime;

	private UUIItem? PointItem;

	private FRotator PointRotator;

	private float MaxSmoothTime;

	private TimerHandle? ScoreTextHandle;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
		PointItem = GetItem(4);
		PointRotator = new FRotator(0f, 0f, 0f);
		ProgressText = GetText(2);
		ProgressText.SetText("0%", true);
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			sprite.SetFillAmount(0f);
		}
		if (!ShipTowerModel.Instance.CurSeasonCfg.HasValue)
		{
			return;
		}
		int num = 2304;
		Log.Instance.Info((ELogModule)35, (ELogAuthor)79, "ShipTower评分组ID", new ReadOnlySpan<(string, object)>(("scoreGroupId", (object)num)));
		CurScoreLevelConfigList = BattleScoreConfig.Instance.GetBattleScoreActionConfigByGroupId(num);
		UpdateMaxAndMinScore();
		foreach (var (scoreId, num4) in BattleScoreModel.Instance.GetScoreMap())
		{
			if (num4 > 0)
			{
				OnBattleScoreChanged(scoreId, num4);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		RemoveScoreTextTimer();
		base.OnBeforeDestroy();
	}

	protected override void OnBattleScoreChanged(int scoreId, int score)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (IsHideOrHiding)
		{
			ShowScore();
		}
		BattleScoreLevelConf value = MinScoreLevelConfig.Value;
		if (score < value.LowerUpperLimits(0))
		{
			CurScoreLevelConfig = null;
		}
		else
		{
			value = MaxScoreLevelConfig.Value;
			if (score >= value.LowerUpperLimits(1))
			{
				CurScoreLevelConfig = MaxScoreLevelConfig;
			}
			else
			{
				CurScoreLevelConfig = MinScoreLevelConfig;
			}
		}
		UpdateScore(score, CurScoreLevelConfig);
	}

	private void UpdateScore(int score, Nullable scoreLevelConfig)
	{
		HasValidConfig = scoreLevelConfig.HasValue;
		SetTickEndScore(score);
		if (!IsShowOrShowing)
		{
			ShowScore();
		}
		if (MaxScore > 0)
		{
			int num = (int)Math.Floor((float)score / (float)MaxScore * 100f);
			ProgressText.SetText(num + "%", true);
		}
	}

	private void UpdateMaxAndMinScore()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		MinScoreLevelConfig = null;
		MaxScoreLevelConfig = null;
		if (CurScoreLevelConfigList == null)
		{
			return;
		}
		int num = int.MaxValue;
		int num2 = 0;
		foreach (BattleScoreLevelConf curScoreLevelConfig in CurScoreLevelConfigList)
		{
			BattleScoreLevelConf current = curScoreLevelConfig;
			int level = current.Level;
			if (num > level)
			{
				num = level;
				MinScoreLevelConfig = current;
			}
			if (num2 < level)
			{
				num2 = level;
				MaxScoreLevelConfig = current;
			}
		}
		BattleScoreLevelConf value = MaxScoreLevelConfig.Value;
		MaxScore = value.LowerUpperLimits(0);
		if (MaxScore <= 0)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)79, "ShipTower评分最大值不合法", new ReadOnlySpan<(string, object)>(("MaxScore", (object)MaxScore)));
		}
	}

	public override void OnTick(float delta)
	{
		if (!HasValidConfig || TickScore == TickEndScore || !GetActive() || Time.Instance.TimeDilation == 0f)
		{
			return;
		}
		SmoothTime = Math.Min(MaxSmoothTime, SmoothTime + delta);
		float num = SmoothTime / MaxSmoothTime;
		TickScore = TickStartScore * (1f - num) + TickEndScore * num;
		if (MaxScore > 0)
		{
			float num2 = TickScore / (float)MaxScore;
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				sprite.SetFillAmount(num2);
			}
			PointRotator.Yaw = num2 * -360f;
			UUIItem? pointItem = PointItem;
			if (pointItem != null)
			{
				pointItem.SetUIRelativeRotation(ref PointRotator);
			}
		}
	}

	private float GetMaxSmoothTime()
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		int valueOrDefault = ((ShipTowerModel.Instance.GetInTheBattleBuffInfo().ItemInfo as PropSmallItemGrid)?.ItemConfigId).GetValueOrDefault();
		Nullable buffCfgByItemId;
		SlashBuffToItem val;
		bool flag;
		if (valueOrDefault != 0)
		{
			buffCfgByItemId = ShipTowerConfig.Instance.GetBuffCfgByItemId(valueOrDefault);
			int? num;
			if (!buffCfgByItemId.HasValue)
			{
				num = null;
			}
			else
			{
				val = buffCfgByItemId.GetValueOrDefault();
				num = val.BuffTime;
			}
			int? num2 = num;
			if (num2.HasValue)
			{
				int valueOrDefault2 = num2.GetValueOrDefault();
				if (valueOrDefault2 > 0 || valueOrDefault2 == -1)
				{
					flag = true;
					goto IL_008c;
				}
			}
			flag = false;
			goto IL_008c;
		}
		goto IL_00a2;
		IL_00a2:
		ref Nullable curScoreLevelConfig = ref CurScoreLevelConfig;
		int num3;
		if (!curScoreLevelConfig.HasValue)
		{
			num3 = 0;
		}
		else
		{
			BattleScoreLevelConf valueOrDefault3 = curScoreLevelConfig.GetValueOrDefault();
			num3 = valueOrDefault3.BuffTime;
		}
		return num3;
		IL_008c:
		if (flag)
		{
			val = buffCfgByItemId.Value;
			return val.BuffTime;
		}
		goto IL_00a2;
	}

	private void ScoreTextSmoothToZero()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		RemoveScoreTextTimer();
		ScoreTextHandle = TimerSystem.FlowTimeInstance.Forever((TTimerAction)((float _) =>
		{
			int num = (int)Math.Floor((1f - SmoothTime / MaxSmoothTime) * 100f);
			ProgressText.SetText(num + "%", true);
			if (num <= 0)
			{
				RemoveScoreTextTimer();
			}
		}), 200f, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveScoreTextTimer()
	{
		if (ScoreTextHandle != null)
		{
			LevelSequencePlayer?.StopSequenceByKey("Back", needEvent: true, toLastFrame: true);
			TimerSystem.FlowTimeInstance.Remove(ScoreTextHandle);
			ScoreTextHandle = null;
		}
	}

	private void SetTickEndScore(int score)
	{
		if (score > 0)
		{
			TickStartScore = TickScore;
			TickEndScore = score;
			SmoothTime = 0f;
			if (score >= MaxScore)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)79, "焚潮开始", new ReadOnlySpan<(string, object)>(("score", (object)score)));
				EventSystem.Instance.Emit(EEventName.ShipTowerBattleTip, "ShipTower_BurningTide_Start");
				float maxSmoothTime = GetMaxSmoothTime();
				if (maxSmoothTime > 0f)
				{
					PlayLevelSequence("Start");
					MaxSmoothTime = maxSmoothTime;
					TickEndScore = 0f;
					ScoreTextSmoothToZero();
				}
				else
				{
					PlayLevelSequence("Immortal");
					MaxSmoothTime = 200f;
				}
			}
			else
			{
				MaxSmoothTime = 200f;
			}
		}
		else
		{
			RemoveScoreTextTimer();
			TickStartScore = TickScore;
			TickEndScore = 0f;
			SmoothTime = 200f;
			MaxSmoothTime = 200f;
			PlayLevelSequence("Start2");
			Log.Instance.Info((ELogModule)35, (ELogAuthor)79, "焚潮结束", new ReadOnlySpan<(string, object)>(("score", (object)score)));
			EventSystem.Instance.Emit(EEventName.ShipTowerBattleTip, "ShipTower_BurningTide_End");
		}
	}

	public override bool IsValidScore(int scoreId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable scoreConfig = BattleScoreModel.Instance.GetScoreConfig(scoreId, cache: true);
		if (scoreConfig.HasValue)
		{
			BattleScoreConf value = scoreConfig.Value;
			if (value.Type == 9)
			{
				return true;
			}
		}
		return false;
	}

	private void PlayLevelSequence(string sequenceName)
	{
		Log.Instance.Info((ELogModule)35, (ELogAuthor)79, "播放序列", new ReadOnlySpan<(string, object)>(("sequenceName", (object)sequenceName)));
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlaySequencePurely(sequenceName);
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Start")
		{
			if (TickEndScore <= 0f)
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Back", blockClick: false, 1000f / MaxSmoothTime);
			}
		}
		else if (sequenceName == "Start2")
		{
			PlayLevelSequence("Loop1");
		}
	}

	private void OnButtonClick()
	{
		ShipTowerScoreItemViewParams param = new ShipTowerScoreItemViewParams
		{
			CurScore = (int)TickScore,
			MaxScore = MaxScore
		};
		UiManager.Instance.OpenView(EUiViewName.ShipTowerLevelInfoView, param);
	}

	public override void ShowScore()
	{
		base.ShowScore();
		Show();
		PlayLevelSequence("Start2");
	}

	public override void HideScore()
	{
		base.HideScore();
		Hide();
	}
}
