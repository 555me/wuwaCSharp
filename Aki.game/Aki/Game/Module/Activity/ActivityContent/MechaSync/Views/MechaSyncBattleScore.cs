using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.InstanceDungeon;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views;

public class MechaSyncBattleScore : BaseScoreItem
{
	private enum EcomponentsNew
	{
		NiaLight,
		TxtScore,
		PnlScoreDone,
		TxtProgress
	}

	private const string DefScoreMat = "MI_LGUI_TextMaterial_Texture_MechaSyncFor_03";

	private const string SucScoreMat = "MI_LGUI_TextMaterial_Texture_MechaSyncFor_Green";

	private const int ScoreScrollDuration = 500;

	private int Score;

	private int TargetScore;

	private int NormalWaveCount;

	private int ScoreMatHandleId = -1;

	private string CurScoreMatKey = string.Empty;

	private BaseBehaviorTree? WaveTree;

	private readonly ScrollingNumberTool ScoreScrollTool = new ScrollingNumberTool();

	private UUIText? ScoreText => GetText(1);

	private UUIText? ProgressText => GetText(3);

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUINiagara));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		Nullable currentLevelConfig = GetCurrentLevelConfig();
		int targetScore;
		MechaSyncLevels valueOrDefault;
		if (!currentLevelConfig.HasValue)
		{
			targetScore = 0;
		}
		else
		{
			valueOrDefault = currentLevelConfig.GetValueOrDefault();
			targetScore = valueOrDefault.TargetScore;
		}
		TargetScore = targetScore;
		int normalWaveCount;
		if (!currentLevelConfig.HasValue)
		{
			normalWaveCount = 0;
		}
		else
		{
			valueOrDefault = currentLevelConfig.GetValueOrDefault();
			normalWaveCount = valueOrDefault.NormalWaveCount;
		}
		NormalWaveCount = normalWaveCount;
		InitScoreFromModel();
		InitWaveProgress();
		RefreshScoreView();
		EventSystem.Instance.Add(EEventName.GeneralLogicTreeWakeUp, (Action)InitWaveProgress);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.GeneralLogicTreeWakeUp, (Action)InitWaveProgress);
		ScoreScrollTool.Clear();
		CancelScoreMatLoad();
		ClearWaveProgress();
		base.OnBeforeDestroy();
	}

	public override bool IsValidScore(int scoreId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable scoreConfig = BattleScoreModel.Instance.GetScoreConfig(scoreId, cache: true);
		if (scoreConfig.HasValue)
		{
			BattleScoreConf value = scoreConfig.Value;
			return value.Type == 12;
		}
		return false;
	}

	public override void ShowScore()
	{
		base.ShowScore();
		RefreshScoreView();
		Show();
	}

	public override void HideScore()
	{
		base.HideScore();
		Hide();
	}

	protected override void OnBattleScoreChanged(int scoreId, int score)
	{
		if (Score != score)
		{
			Score = score;
			PlayScoreScroll();
		}
	}

	private static Nullable GetCurrentLevelConfig()
	{
		int instanceId = CreatureModel.Instance.GetInstanceId();
		return MechaSyncConfig.Instance.GetMechaSyncLevelsByInstId(instanceId);
	}

	private void InitScoreFromModel()
	{
		BattleScoreModel instance = BattleScoreModel.Instance;
		Score = 0;
		foreach (KeyValuePair<int, bool> item in instance.GetScoreEnableMap())
		{
			if (item.Value && IsValidScore(item.Key))
			{
				Score = instance.GetScore(item.Key);
				return;
			}
		}
		foreach (KeyValuePair<int, int> item2 in instance.GetScoreMap())
		{
			if (item2.Value != 0 && IsValidScore(item2.Key))
			{
				Score = item2.Value;
				break;
			}
		}
	}

	private void RefreshScoreView()
	{
		ScoreScrollTool.Init(Score, Score, SetScoreText);
		RefreshScoreDone();
	}

	private void PlayScoreScroll()
	{
		ScoreScrollTool.Init(ScoreScrollTool.GetCurrentValue(), Score, SetScoreText, 500, RefreshScoreDone);
		ScoreScrollTool.StartScrolling();
	}

	private void SetScoreText(float value)
	{
		UUIText? scoreText = ScoreText;
		if (scoreText != null)
		{
			scoreText.SetText(((int)value).ToString(), true);
		}
	}

	private void RefreshScoreDone()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = TargetScore > 0 && Score >= TargetScore;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUINiagara uiNiagara = GetUiNiagara(0);
		if (uiNiagara != null)
		{
			bool flag2 = flag;
			Nullable val = ((UUIItem)uiNiagara).changeColor;
			((UUIItem)uiNiagara).SetChangeColor(flag2, ref val);
		}
		ApplyScoreMaterial(flag ? "MI_LGUI_TextMaterial_Texture_MechaSyncFor_Green" : "MI_LGUI_TextMaterial_Texture_MechaSyncFor_03");
	}

	private void ApplyScoreMaterial(string matKey)
	{
		if (CurScoreMatKey == matKey)
		{
			return;
		}
		CurScoreMatKey = matKey;
		CancelScoreMatLoad();
		ScoreMatHandleId = ResourceSystem.Instance.LoadAsync<UMaterialInterface>(UiResourceConfig.Instance.GetResourcePath(matKey), (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
		{
			UUIText? scoreText = ScoreText;
			if (scoreText != null)
			{
				((UUIBatchGeometryRenderable)scoreText).SetCustomUIMaterial(material);
			}
		}), 102, "js_undefined");
	}

	private void CancelScoreMatLoad()
	{
		if (ScoreMatHandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(ScoreMatHandleId);
			ScoreMatHandleId = -1;
		}
	}

	private void InitWaveProgress()
	{
		BaseBehaviorTree baseBehaviorTree = InstanceDungeonModel.Instance.GetInstanceDungeonInfo()?.Tree;
		if (baseBehaviorTree == null)
		{
			return;
		}
		Blackboard blackBoard = baseBehaviorTree.GetBlackBoard();
		if (!blackBoard.IsSleeping && blackBoard.DungeonId == CreatureModel.Instance.GetInstanceId())
		{
			if (WaveTree != baseBehaviorTree)
			{
				ClearWaveProgress();
				WaveTree = baseBehaviorTree;
				WaveTree.AddTreeVarUpdateDelegate("WaveCount", OnWaveCountChanged);
			}
			RefreshWaveProgress();
		}
	}

	private void ClearWaveProgress()
	{
		WaveTree?.RemoveTreeVarUpdateDelegate("WaveCount", OnWaveCountChanged);
		WaveTree = null;
	}

	private void RefreshWaveProgress()
	{
		BaseBehaviorTree? waveTree = WaveTree;
		long? num;
		if (waveTree == null)
		{
			num = null;
		}
		else
		{
			VarDefinePb? treeVarByKey = waveTree.GetTreeVarByKey("WaveCount");
			num = ((treeVarByKey != null) ? new long?(treeVarByKey.Int) : ((long?)null));
		}
		long? num2 = num;
		int num3 = (int)num2.GetValueOrDefault();
		int num4 = ((NormalWaveCount > 0) ? Math.Min(num3, NormalWaveCount) : num3);
		LguiUtil.Instance.SetLocalTextNew(ProgressText, "MechaSync_NormalWaveCount", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num4, NormalWaveCount }));
	}

	private void OnWaveCountChanged(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		RefreshWaveProgress();
	}
}
