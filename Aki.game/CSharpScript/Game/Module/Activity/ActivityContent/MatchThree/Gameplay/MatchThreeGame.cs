using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Goals;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic.Skills;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Mechanics;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public class MatchThreeGame
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayerSwapInput_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeGame _003C_003E4__this;

		public GridPosition a;

		public GridPosition b;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGame matchThreeGame = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0058;
				}
				matchThreeGame.LastTurnCostDelta = 0;
				matchThreeGame.LastSwapAccepted = false;
				if (!matchThreeGame.InputLocked && matchThreeGame.State != EMatchThreeGameState.Win && matchThreeGame.State != EMatchThreeGameState.Lose)
				{
					matchThreeGame.InputLocked = true;
					matchThreeGame.State = EMatchThreeGameState.Resolving;
					matchThreeGame.Stats.BeginTurn();
					goto IL_0058;
				}
				goto end_IL_000e;
				IL_0058:
				try
				{
					Awaiter<int?> val;
					if (num != 0)
					{
						val = matchThreeGame.Resolver.RunExchangeAsync(a, b).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnPlayerSwapInput_003Ed__68>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					int? result = val.GetResult();
					if (!matchThreeGame.Resolver.IsAborted)
					{
						if (!result.HasValue)
						{
							matchThreeGame.State = EMatchThreeGameState.WaitingInput;
						}
						else
						{
							matchThreeGame.State = EMatchThreeGameState.Settling;
							matchThreeGame.LastSwapAccepted = true;
							matchThreeGame.AcceptedSwaps.Add((a, b));
							matchThreeGame.Stats.CountTurnGrade();
							matchThreeGame.SettleOutcome(result.Value);
							if (matchThreeGame.State == EMatchThreeGameState.Settling)
							{
								matchThreeGame.State = EMatchThreeGameState.WaitingInput;
							}
						}
					}
				}
				catch (Exception ex)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("A", $"({a.Row},{a.Col})");
					buffer[1] = ("B", $"({b.Row},{b.Col})");
					buffer[2] = ("State", matchThreeGame.State);
					buffer[3] = ("Exception", ex.ToString());
					instance.Error((ELogModule)349, (ELogAuthor)88, "[OnPlayerSwapInput] 解算异常", (ReadOnlySpan<(string, object)>)buffer);
					if (matchThreeGame.State == EMatchThreeGameState.Resolving || matchThreeGame.State == EMatchThreeGameState.Settling)
					{
						matchThreeGame.State = EMatchThreeGameState.WaitingInput;
					}
				}
				finally
				{
					if (num < 0)
					{
						matchThreeGame.InputLocked = false;
					}
				}
				end_IL_000e:;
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
	private struct _003CRewindAsync_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MatchThreeGame _003C_003E4__this;

		public int turns;

		private int _003Ctarget_003E5__2;

		private int _003Cseed_003E5__3;

		private Action _003ConWin_003E5__4;

		private Action _003ConLose_003E5__5;

		private Action<int> _003ConSegmentPlay_003E5__6;

		private int _003Ci_003E5__7;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeGame matchThreeGame = _003C_003E4__this;
			bool result;
			try
			{
				if (num != 0)
				{
					matchThreeGame.ReplayBuffer.Clear();
					matchThreeGame.ReplayBuffer.AddRange(matchThreeGame.AcceptedSwaps);
					_003Ctarget_003E5__2 = Math.Max(0, matchThreeGame.ReplayBuffer.Count - Math.Max(1, turns));
					_003Cseed_003E5__3 = matchThreeGame.Rng.Seed;
					_003ConWin_003E5__4 = matchThreeGame.OnWin;
					_003ConLose_003E5__5 = matchThreeGame.OnLose;
					_003ConSegmentPlay_003E5__6 = matchThreeGame.OnSegmentPlay;
					matchThreeGame.OnWin = null;
					matchThreeGame.OnLose = null;
					matchThreeGame.OnSegmentPlay = null;
					matchThreeGame.Resolver.MutePresentation(muted: true);
				}
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0159;
					}
					if (matchThreeGame.Reset(_003Cseed_003E5__3))
					{
						_003Ci_003E5__7 = 0;
						goto IL_0172;
					}
					result = false;
					goto end_IL_000e;
					IL_0172:
					if (_003Ci_003E5__7 < _003Ctarget_003E5__2)
					{
						UniTask val2 = matchThreeGame.OnPlayerSwapInput(matchThreeGame.ReplayBuffer[_003Ci_003E5__7].A, matchThreeGame.ReplayBuffer[_003Ci_003E5__7].B);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRewindAsync_003Ed__62>(ref val, ref this);
							return;
						}
						goto IL_0159;
					}
					goto end_IL_00ab;
					IL_0159:
					val.GetResult();
					_003Ci_003E5__7++;
					goto IL_0172;
					end_IL_00ab:;
				}
				finally
				{
					if (num < 0)
					{
						matchThreeGame.Resolver.MutePresentation(muted: false);
						matchThreeGame.OnWin = _003ConWin_003E5__4;
						matchThreeGame.OnLose = _003ConLose_003E5__5;
						matchThreeGame.OnSegmentPlay = _003ConSegmentPlay_003E5__6;
					}
				}
				if (matchThreeGame.AcceptedSwaps.Count != _003Ctarget_003E5__2)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("Seed", _003Cseed_003E5__3);
					buffer[1] = ("目标回合数", _003Ctarget_003E5__2);
					buffer[2] = ("实到回合数", matchThreeGame.AcceptedSwaps.Count);
					instance.Error((ELogModule)349, (ELogAuthor)88, "[RewindAsync] 重放分叉，盘面与原局不一致", (ReadOnlySpan<(string, object)>)buffer);
				}
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ConWin_003E5__4 = null;
				_003ConLose_003E5__5 = null;
				_003ConSegmentPlay_003E5__6 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ConWin_003E5__4 = null;
			_003ConLose_003E5__5 = null;
			_003ConSegmentPlay_003E5__6 = null;
			_003C_003Et__builder.SetResult(result);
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

	private readonly GameplayResolver Resolver;

	private readonly ResultKeeper ResultKeeper;

	private readonly GameRandom Rng;

	private readonly List<(GridPosition A, GridPosition B)> AcceptedSwaps = new List<(GridPosition, GridPosition)>();

	private readonly List<(GridPosition A, GridPosition B)> ReplayBuffer = new List<(GridPosition, GridPosition)>();

	public readonly IReadOnlyList<LevelGoal> Goals;

	private readonly int BoardId;

	private int AchievedGoals;

	public Action? OnWin;

	public Action? OnLose;

	public Action<int>? OnSegmentPlay;

	public int MaxTurns { get; }

	public int Score => ResultKeeper.Score;

	public MatchThreeStatsKeeper Stats { get; }

	public EMatchThreeGameState State { get; private set; }

	public bool InputLocked { get; private set; }

	public bool IsResolveAborted => Resolver.IsAborted;

	public int RemainingTurns { get; private set; }

	public int LastTurnCostDelta { get; private set; }

	public Board Board => Resolver.Board;

	public IReadOnlyList<LevelMechanic> Mechanics => Resolver.LevelMechanics;

	public int Round => Resolver.CurrentRound;

	public int Energy => Resolver.CurrentEnergy;

	public int FullEnergy => Resolver.FullEnergy;

	public IReadOnlyList<ValidMove> LastValidMoves => Resolver.LastValidMoves;

	public bool LastSwapAccepted { get; private set; }

	public bool CanRewind
	{
		get
		{
			if (AcceptedSwaps.Count > 0 && State != EMatchThreeGameState.Win)
			{
				return State != EMatchThreeGameState.Lose;
			}
			return false;
		}
	}

	public bool CanLowerGoalDifficulty
	{
		get
		{
			foreach (LevelGoal goal in Goals)
			{
				if (goal.CanLowerDifficulty)
				{
					return true;
				}
			}
			return false;
		}
	}

	public int ClearedCountOf(EPieceType type)
	{
		return ResultKeeper.ClearedCountOf(type);
	}

	public void AbortResolve()
	{
		Resolver.AbortResolve();
	}

	public void CollectSkillPoints(List<SkillPointDisplayData> buffer, int displayEnergy)
	{
		Resolver.CollectSkillPoints(buffer, displayEnergy);
	}

	public static MatchThreeGame? Create(int level, int roleId, int seed = 0)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayConfig = MatchThreeConfig.Instance.GetGameplayConfig(level);
		if (!gameplayConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)349, (ELogAuthor)88, "局内配置缺失: MatchThreeGameplay", new ReadOnlySpan<(string, object)>(("Id", (object)level)));
			return null;
		}
		Board board = new Board();
		MatchThreeGameplay value = gameplayConfig.Value;
		if (!board.Apply(value.Board))
		{
			return null;
		}
		IReadOnlyList<LevelGoal> levelGoals = LevelGoalsProvider.GetLevelGoals(level);
		ResultKeeper resultKeeper = new ResultKeeper();
		List<ISolvedSequencesConsumer> list = new List<ISolvedSequencesConsumer>(levelGoals.Count + 2) { resultKeeper };
		foreach (LevelGoal item in levelGoals)
		{
			list.Add(item);
		}
		IReadOnlyList<LevelMechanic> levelMechanics = LevelMechanicProvider.GetLevelMechanics(level);
		GameRandom rng = new GameRandom((seed != 0) ? seed : Environment.TickCount);
		value = gameplayConfig.Value;
		int[] fillRulesArray = value.GetFillRulesArray();
		MatchThreeStatsKeeper matchThreeStatsKeeper = new MatchThreeStatsKeeper();
		list.Add(matchThreeStatsKeeper);
		List<ISkill> skills = CreateSkills(roleId);
		value = gameplayConfig.Value;
		GameplayResolver resolver = new GameplayResolver(board, skills, list, levelMechanics, value.ExchangeEnergy, fillRulesArray, rng, matchThreeStatsKeeper);
		value = gameplayConfig.Value;
		int turnCount = value.TurnCount;
		value = gameplayConfig.Value;
		return new MatchThreeGame(resolver, levelGoals, turnCount, resultKeeper, matchThreeStatsKeeper, rng, value.Board);
	}

	private static List<ISkill> CreateSkills(int roleId)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		List<ISkill> list = new List<ISkill>();
		if (roleId <= 0)
		{
			return list;
		}
		Nullable roleConfig = MatchThreeConfig.Instance.GetRoleConfig(roleId);
		if (!roleConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)349, (ELogAuthor)88, "角色配置缺失: MatchThreeRole", new ReadOnlySpan<(string, object)>(("Id", (object)roleId)));
			return list;
		}
		MatchThreeRole value = roleConfig.Value;
		int[] skillsArray = value.GetSkillsArray();
		if (skillsArray == null)
		{
			return list;
		}
		int[] array = skillsArray;
		foreach (int num in array)
		{
			Nullable skillConfig = MatchThreeConfig.Instance.GetSkillConfig(num);
			if (!skillConfig.HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Id", num);
				buffer[1] = ("RoleId", roleId);
				instance.Error((ELogModule)349, (ELogAuthor)88, "技能配置缺失: MatchThreeSkill", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				ISkill skill = SkillFactory.Create(skillConfig.Value);
				if (skill != null)
				{
					list.Add(skill);
				}
			}
		}
		return list;
	}

	public MatchThreeGame(GameplayResolver resolver, IReadOnlyList<LevelGoal> goals, int maxTurns, ResultKeeper resultKeeper, MatchThreeStatsKeeper stats, GameRandom rng, int boardId)
	{
		Resolver = resolver;
		Goals = goals;
		MaxTurns = maxTurns;
		RemainingTurns = maxTurns;
		BoardId = boardId;
		ResultKeeper = resultKeeper;
		Stats = stats;
		Rng = rng;
		Resolver.OnSegmentPlay = RaiseSegmentPlay;
		Resolver.AllGoalsAchieved = HasAchievedAllGoals;
		Resolver.IsFinalTurn = WillExhaustTurns;
		Resolver.RefreshValidMove();
		foreach (LevelGoal goal in Goals)
		{
			goal.Achieved = (Action<LevelGoal>)Delegate.Combine(goal.Achieved, new Action<LevelGoal>(HandleGoalAchieved));
		}
	}

	public bool Reset(int seed = 0)
	{
		if (InputLocked)
		{
			Log.Instance.Error((ELogModule)349, (ELogAuthor)88, "[Reset] 解算未结束，拒绝重开", new ReadOnlySpan<(string, object)>(("State", (object)State)));
			return false;
		}
		Rng.Reseed((seed != 0) ? seed : Environment.TickCount);
		if (!Board.Apply(BoardId))
		{
			return false;
		}
		Resolver.Reset();
		Resolver.RefreshValidMove();
		ResultKeeper.Reset();
		Stats.Reset();
		foreach (LevelGoal goal in Goals)
		{
			goal.Reset();
		}
		AchievedGoals = 0;
		RemainingTurns = MaxTurns;
		LastTurnCostDelta = 0;
		LastSwapAccepted = false;
		AcceptedSwaps.Clear();
		State = EMatchThreeGameState.WaitingInput;
		return true;
	}

	[AsyncStateMachine(typeof(_003CRewindAsync_003Ed__62))]
	public UniTask<bool> RewindAsync(int turns)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRewindAsync_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.turns = turns;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRewindAsync_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void LowerGoalDifficulty()
	{
		foreach (LevelGoal goal in Goals)
		{
			goal.LowerDifficulty();
		}
	}

	private void RaiseSegmentPlay(int trailCharge)
	{
		OnSegmentPlay?.Invoke(trailCharge);
	}

	public void BindPresenter(IMatchThreePresentation presenter)
	{
		Resolver.BindPresenter(presenter);
	}

	[AsyncStateMachine(typeof(_003COnPlayerSwapInput_003Ed__68))]
	public UniTask OnPlayerSwapInput(GridPosition a, GridPosition b)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayerSwapInput_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.a = a;
		obj.b = b;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayerSwapInput_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SettleOutcome(int turnCostDelta)
	{
		if (State == EMatchThreeGameState.Win || State == EMatchThreeGameState.Lose)
		{
			return;
		}
		LastTurnCostDelta = turnCostDelta;
		if (HasAchievedAllGoals())
		{
			State = EMatchThreeGameState.Win;
			OnWin?.Invoke();
			return;
		}
		RemainingTurns -= 1 + turnCostDelta;
		if (RemainingTurns < 0)
		{
			RemainingTurns = 0;
		}
		if (RemainingTurns <= 0 || Resolver.IsDeadlocked)
		{
			if (AnyGoalUnachieved())
			{
				State = EMatchThreeGameState.Lose;
				OnLose?.Invoke();
			}
			else
			{
				State = EMatchThreeGameState.Win;
				OnWin?.Invoke();
			}
		}
	}

	private void HandleGoalAchieved(LevelGoal goal)
	{
		AchievedGoals++;
	}

	private bool HasAchievedAllGoals()
	{
		if (Goals.Count > 0)
		{
			return AchievedGoals >= Goals.Count;
		}
		return false;
	}

	private bool WillExhaustTurns(int turnCostDelta)
	{
		return RemainingTurns - (1 + turnCostDelta) <= 0;
	}

	private bool AnyGoalUnachieved()
	{
		foreach (LevelGoal goal in Goals)
		{
			if (!goal.IsAchieved)
			{
				return true;
			}
		}
		return false;
	}

	public void Dispose()
	{
		Resolver.OnSegmentPlay = null;
		Resolver.AllGoalsAchieved = null;
		Resolver.IsFinalTurn = null;
		foreach (LevelGoal goal in Goals)
		{
			goal.Achieved = (Action<LevelGoal>)Delegate.Remove(goal.Achieved, new Action<LevelGoal>(HandleGoalAchieved));
		}
	}
}
