using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class LinkScoreItem : BaseScoreItem
{
	private enum EChildType
	{
		ScoreNiagara,
		PointItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadNiagara_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LinkScoreItem _003C_003E4__this;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected Obj, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					LinkScoreItem linkScoreItem = _003C_003E4__this;
					CustomPromise promise = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(path, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagara, string _) =>
					{
						linkScoreItem.ScoreNiagara = niagara;
						promise.SetResult();
					}), 103, "js_undefined");
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadNiagara_003Ed__27>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LinkScoreItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LinkScoreItem linkScoreItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = linkScoreItem.LoadNiagara("/Game/Aki/Effect/UI/Niagaras/RouGe/NS_Fx_LGUI_WhiteCat_Button_Panner.NS_Fx_LGUI_WhiteCat_Button_Panner");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__22>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int LINK_SCORE_GROUP_ID = 2;

	private const string SCORE_NIAGARA_PATH = "/Game/Aki/Effect/UI/Niagaras/RouGe/NS_Fx_LGUI_WhiteCat_Button_Panner.NS_Fx_LGUI_WhiteCat_Button_Panner";

	private const int MAX_SMOOTH_TIME = 200;

	[StaticVariableRuleIgnore]
	private static readonly Stat TickStatsObject = Stat.Create("[BattleView]LinkScoreItemTick", "", "");

	private LevelSequencePlayer? LevelSequencePlayer;

	private UNiagaraSystem? ScoreNiagara;

	private UUINiagara? ScoreUiNiagara;

	private UUIItem? PointItem;

	private bool HasValidConfig;

	private bool IsShowFull;

	private int TickStartScore;

	private int TickEndScore;

	private int TickScore;

	private int MaxScore;

	private float SmoothTime;

	private IReadOnlyList<BattleScoreLevelConf>? CurScoreLevelConfigList;

	private Nullable CurScoreLevelConfig;

	private Nullable MinScoreLevelConfig;

	private Nullable MaxScoreLevelConfig;

	private bool ScoreInitFlag;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUINiagara));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__22))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		ScoreUiNiagara = GetUiNiagara(0);
		if (ScoreNiagara != null)
		{
			UUINiagara? scoreUiNiagara = ScoreUiNiagara;
			if (scoreUiNiagara != null)
			{
				((UUIItem)scoreUiNiagara).SetUIActive(false);
			}
			UUINiagara? scoreUiNiagara2 = ScoreUiNiagara;
			if (scoreUiNiagara2 != null)
			{
				scoreUiNiagara2.SetNiagaraSystem(ScoreNiagara);
			}
		}
		PointItem = GetItem(1);
		if (WeeklyRogueModel.Instance.CheckIsInWeeklyRogue())
		{
			if (!(IsScoreEnable = WeeklyRogueModel.Instance.CurrentActivityId != 0))
			{
				EventSystem.Instance.Add(EEventName.WeeklyRogueCycleRefresh, (Action)OnCycleRefresh);
				return;
			}
			InitScore(WeeklyRogueModel.Instance.CycleId);
			ShowScore();
		}
		else
		{
			InitScore(2);
		}
	}

	private void InitScore(int groupId)
	{
		ScoreInitFlag = true;
		CurScoreLevelConfigList = BattleScoreConfig.Instance.GetBattleScoreActionConfigByGroupId(groupId);
		UpdateMaxAndMinScore();
		foreach (var (scoreId, num3) in BattleScoreModel.Instance.GetScoreMap())
		{
			if (num3 > 0)
			{
				OnBattleScoreChanged(scoreId, num3);
			}
		}
	}

	private void OnCycleRefresh()
	{
		EventSystem.Instance.Remove(EEventName.WeeklyRogueCycleRefresh, (Action)OnCycleRefresh);
		IsScoreEnable = true;
		int cycleId = WeeklyRogueModel.Instance.CycleId;
		InitScore(cycleId);
		ShowScore();
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		if (EventSystem.Instance.Has(EEventName.WeeklyRogueCycleRefresh, OnCycleRefresh))
		{
			EventSystem.Instance.Remove(EEventName.WeeklyRogueCycleRefresh, (Action)OnCycleRefresh);
		}
		base.OnBeforeDestroy();
	}

	[AsyncStateMachine(typeof(_003CLoadNiagara_003Ed__27))]
	private UniTask LoadNiagara(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadNiagara_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadNiagara_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBattleScoreChanged(int scoreId, int score)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (!ScoreInitFlag)
		{
			return;
		}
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
		else if (score >= MaxScore && !IsShowFull)
		{
			IsShowFull = true;
			LevelSequencePlayer?.StopSequenceByKey("Restart");
			LevelSequencePlayer?.PlaySequencePurely("Full");
		}
		else if (score != MaxScore && IsShowFull)
		{
			IsShowFull = false;
			LevelSequencePlayer?.StopSequenceByKey("Full");
			LevelSequencePlayer?.PlaySequencePurely("Restart");
		}
	}

	public override void OnTick(float delta)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (!HasValidConfig || TickScore == TickEndScore || !GetActive())
		{
			return;
		}
		SmoothTime = Math.Min(200f, SmoothTime + delta);
		float num = SmoothTime / 200f;
		TickScore = (int)((float)TickStartScore * (1f - num) + (float)TickEndScore * num);
		if (MaxScore > 0)
		{
			float num2 = (float)TickScore / (float)MaxScore;
			UUINiagara? scoreUiNiagara = ScoreUiNiagara;
			if (scoreUiNiagara != null)
			{
				scoreUiNiagara.SetNiagaraVarFloat("Dissolve", num2);
			}
			UUIItem? pointItem = PointItem;
			if (pointItem != null)
			{
				FRotator val = new FRotator
				{
					Yaw = num2 * -360f
				};
				pointItem.SetUIRelativeRotation(ref val);
			}
		}
	}

	private void SetTickEndScore(int score)
	{
		if (score > 0)
		{
			TickStartScore = TickScore;
			TickEndScore = score;
			SmoothTime = 0f;
		}
		else
		{
			TickStartScore = TickScore;
			TickEndScore = 0;
			SmoothTime = 200f;
		}
	}

	private void UpdateMaxAndMinScore()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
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
		_ = MaxScore;
		_ = 0;
	}

	public override bool IsValidScore(int scoreId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable scoreConfig = BattleScoreModel.Instance.GetScoreConfig(scoreId, cache: true);
		if (scoreConfig.HasValue)
		{
			BattleScoreConf value = scoreConfig.Value;
			if (value.Type != 4)
			{
				value = scoreConfig.Value;
				if (value.Type != 7)
				{
					goto IL_003a;
				}
			}
			return true;
		}
		goto IL_003a;
		IL_003a:
		return false;
	}

	public override void ShowScore()
	{
		base.ShowScore();
		Show();
		UUINiagara? scoreUiNiagara = ScoreUiNiagara;
		if (scoreUiNiagara != null)
		{
			((UUIItem)scoreUiNiagara).SetUIActive(true);
		}
		UUINiagara? scoreUiNiagara2 = ScoreUiNiagara;
		if (scoreUiNiagara2 != null)
		{
			scoreUiNiagara2.ActivateSystem(true);
		}
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlaySequencePurely("Start");
	}

	public override void HideScore()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		base.HideScore();
		UUINiagara? scoreUiNiagara = ScoreUiNiagara;
		if (scoreUiNiagara != null)
		{
			((UUIItem)scoreUiNiagara).SetUIActive(false);
		}
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		if (levelSequencePlayer == null)
		{
			return;
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(levelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>()), (Action)(() =>
		{
			if (!IsScoreEnable)
			{
				Hide();
			}
		})));
	}
}
