using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Mechanics;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public class GameplayResolver
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDriveAsync_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ResolveContext ctx;

		public GameplayResolver _003C_003E4__this;

		private List<IJob> _003Ccurrent_003E5__2;

		private int _003CsegIndex_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameplayResolver gameplayResolver = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Ccurrent_003E5__2 = ctx.FirstSegment;
					_003CsegIndex_003E5__3 = 0;
					goto IL_00f7;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00d3;
				IL_00d3:
				val.GetResult();
				gameplayResolver.Board.RotateRecycleBuffer();
				_003CsegIndex_003E5__3++;
				goto IL_00f7;
				IL_00f7:
				if (_003Ccurrent_003E5__2 != null && !gameplayResolver.Aborted)
				{
					gameplayResolver.OnSegmentPlay?.Invoke(ctx.Solved.SegmentTrailCharge);
					UniTask val2 = gameplayResolver.Player.RunAsync(_003Ccurrent_003E5__2);
					_003Ccurrent_003E5__2 = gameplayResolver.ComputeNext(ctx);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDriveAsync_003Ed__55>(ref val, ref this);
						return;
					}
					goto IL_00d3;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccurrent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccurrent_003E5__2 = null;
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
	private struct _003CRunExchangeAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int?> _003C_003Et__builder;

		public GameplayResolver _003C_003E4__this;

		public GridPosition a;

		public GridPosition b;

		private ResolveContext _003Cctx_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameplayResolver gameplayResolver = _003C_003E4__this;
			int? result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d7;
				}
				if (num != 1)
				{
					_003Cctx_003E5__2 = gameplayResolver.BeginExchange(a, b);
					UniTask val2;
					if (_003Cctx_003E5__2 == null)
					{
						gameplayResolver.SwapFailJob.Set(a, b);
						gameplayResolver.FirstJobs.Clear();
						gameplayResolver.FirstJobs.Add(gameplayResolver.SwapFailJob);
						val2 = gameplayResolver.Player.RunAsync(gameplayResolver.FirstJobs);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunExchangeAsync_003Ed__47>(ref val, ref this);
							return;
						}
						goto IL_00d7;
					}
					val2 = gameplayResolver.DriveAsync(_003Cctx_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunExchangeAsync_003Ed__47>(ref val, ref this);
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
				if (gameplayResolver.Aborted)
				{
					result = null;
				}
				else
				{
					bool hadCascade = _003Cctx_003E5__2.CascadeSegments > 0;
					gameplayResolver.FillStrategy.NotifyTurnResolved(hadCascade);
					result = _003Cctx_003E5__2.Solved.MovesDelta;
				}
				goto end_IL_000e;
				IL_00d7:
				val.GetResult();
				result = null;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cctx_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cctx_003E5__2 = null;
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

	private readonly SequenceDetector Detector;

	private readonly CascadeResolver CascadeResolver;

	private readonly SkillRunner SkillRunner;

	private readonly Reshuffler Reshuffler;

	private readonly JobsPlayer Player;

	private readonly EnergyPool Energy;

	private readonly BoardFillStrategy FillStrategy;

	private readonly List<ISolvedSequencesConsumer> Consumers;

	private readonly MatchThreeStatsKeeper Stats;

	private readonly IReadOnlyList<LevelMechanic> Mechanics;

	private readonly int ExchangeEnergy;

	private int Round;

	private bool Aborted;

	private bool Deadlocked;

	private readonly List<ValidMove> ValidMoves = new List<ValidMove>();

	public Action<int>? OnSegmentPlay;

	public Func<bool>? AllGoalsAchieved;

	public Func<int, bool>? IsFinalTurn;

	private readonly List<ItemSequence> SwapBuffer = new List<ItemSequence>();

	private readonly HashSet<int> SwapCols = new HashSet<int>();

	private readonly SwapJob SwapJob = new SwapJob();

	private readonly SwapFailJob SwapFailJob = new SwapFailJob();

	private readonly List<IJob> FirstJobs = new List<IJob>();

	public Board Board { get; }

	public bool IsAborted => Aborted;

	public bool IsDeadlocked => Deadlocked;

	public IReadOnlyList<ValidMove> LastValidMoves => ValidMoves;

	public int CurrentRound => Round;

	public IReadOnlyList<LevelMechanic> LevelMechanics => Mechanics;

	public int CurrentEnergy => Energy.Energy;

	public int FullEnergy => SkillRunner.FullNode;

	public void CollectSkillPoints(List<SkillPointDisplayData> buffer, int displayEnergy)
	{
		SkillRunner.CollectDisplays(buffer, displayEnergy);
	}

	public GameplayResolver(Board board, List<ISkill> skills, List<ISolvedSequencesConsumer> consumers, IReadOnlyList<LevelMechanic> mechanics, int exchangeEnergy, int[]? fillRuleIds, GameRandom rng, MatchThreeStatsKeeper stats)
	{
		Board = board;
		Detector = new SequenceDetector();
		BoardFillStrategy fillStrategy = (FillStrategy = new BoardFillStrategy(Detector, fillRuleIds, rng));
		Energy = new EnergyPool();
		CascadeResolver = new CascadeResolver(board, Detector, fillStrategy, Energy, rng, stats);
		SkillRunner = new SkillRunner(Energy, skills);
		Reshuffler = new Reshuffler(Detector, rng);
		Player = new JobsPlayer();
		Consumers = consumers;
		Mechanics = mechanics;
		ExchangeEnergy = exchangeEnergy;
		Stats = stats;
	}

	public void BindPresenter(IMatchThreePresentation presenter)
	{
		Player.BindPresenter(presenter);
	}

	public void MutePresentation(bool muted)
	{
		Player.Muted = muted;
	}

	public void RefreshValidMove()
	{
		Detector.CollectValidMoves(Board, ValidMoves);
	}

	public void AbortResolve()
	{
		Aborted = true;
	}

	public void Reset()
	{
		Aborted = false;
		Deadlocked = false;
		ValidMoves.Clear();
		Round = 0;
		Energy.Reset();
		SkillRunner.Reset();
		FillStrategy.Reset();
	}

	[AsyncStateMachine(typeof(_003CRunExchangeAsync_003Ed__47))]
	public UniTask<int?> RunExchangeAsync(GridPosition a, GridPosition b)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRunExchangeAsync_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int?>.Create();
		obj._003C_003E4__this = this;
		obj.a = a;
		obj.b = b;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunExchangeAsync_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public ResolveContext? BeginExchange(GridPosition a, GridPosition b)
	{
		if (Math.Abs(a.Row - b.Row) + Math.Abs(a.Col - b.Col) != 1)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("A", $"({a.Row},{a.Col})");
			buffer[1] = ("B", $"({b.Row},{b.Col})");
			instance.Error((ELogModule)349, (ELogAuthor)88, "[BeginExchange] 交换门禁拒绝（非相邻格）", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		Piece piece = Board.GetPiece(a.Row, a.Col);
		Piece piece2 = Board.GetPiece(b.Row, b.Col);
		if (piece == null || !piece.Has(EPieceCaps.Swappable) || piece2 == null || !piece2.Has(EPieceCaps.Swappable))
		{
			return null;
		}
		Board.SwapPiece(a, b);
		ResolveContext resolveContext = new ResolveContext
		{
			IsPlayerTurn = true
		};
		ConfigureRecycleTracking(resolveContext.Solved);
		(Piece, Piece)? swapEffectPair = CascadeResolver.FindSwapEffectPair(a, b);
		int rowStart = ((a.Row < b.Row) ? a.Row : b.Row);
		int rowEnd = ((a.Row > b.Row) ? a.Row : b.Row);
		SwapCols.Clear();
		SwapCols.Add(a.Col);
		SwapCols.Add(b.Col);
		SwapBuffer.Clear();
		Detector.DetectInto(Board, rowStart, rowEnd, SwapCols, SwapBuffer);
		List<IJob> list;
		if (SwapBuffer.Count > 0)
		{
			list = ResolveMatchedSwap(resolveContext, a, b, swapEffectPair);
		}
		else
		{
			list = CascadeResolver.ResolveSwap(resolveContext.Solved, a, b, b, a);
			if (list == null)
			{
				Board.SwapPiece(a, b);
				return null;
			}
		}
		SwapJob.Set(a, b);
		FirstJobs.Clear();
		FirstJobs.Add(SwapJob);
		if (list != null)
		{
			FirstJobs.AddRange(list);
			resolveContext.PendingLandedCols.AddRange(CascadeResolver.LandedCols);
			NotifyConsumers(resolveContext);
		}
		RegisterExchangedLandedPiece(resolveContext, b, piece);
		RegisterExchangedLandedPiece(resolveContext, a, piece2);
		AdvanceOrDrain(resolveContext, EResolvePhase.Cascade);
		if (ExchangeEnergy > 0)
		{
			Energy.Charge(ExchangeEnergy);
		}
		resolveContext.FirstSegment = FirstJobs;
		return resolveContext;
	}

	private List<IJob>? ResolveMatchedSwap(ResolveContext ctx, GridPosition a, GridPosition b, (Piece Self, Piece Other)? swapEffectPair)
	{
		RewriteCentersToSwap(SwapBuffer, a, b);
		ctx.Solved.Sequences.AddRange(SwapBuffer);
		if (!swapEffectPair.HasValue)
		{
			return CascadeResolver.ResolveOneSegment(ctx.Solved, b, a);
		}
		Piece item = swapEffectPair.Value.Self;
		Piece item2 = swapEffectPair.Value.Other;
		GridPosition swapEffectPosition = ((Board.GetPiece(a.Row, a.Col) == item) ? a : b);
		GridPosition otherPosition = ((Board.GetPiece(a.Row, a.Col) == item2) ? a : b);
		return CascadeResolver.ResolveMatchedSwapEffect(ctx.Solved, item, swapEffectPosition, item2, otherPosition, b, a);
	}

	private void RegisterExchangedLandedPiece(ResolveContext ctx, GridPosition target, Piece piece)
	{
		int num = 6;
		if (target.Row == num && piece.Has(EPieceCaps.Land) && !ctx.PendingLandedCols.Contains(target.Col))
		{
			ctx.PendingLandedCols.Add(target.Col);
		}
	}

	private void ConfigureRecycleTracking(SolvedData solved)
	{
		for (int i = 0; i < Mechanics.Count; i++)
		{
			if (Mechanics[i] is RecycleSpecialPieceMechanic recycleSpecialPieceMechanic && Round >= recycleSpecialPieceMechanic.MountRound)
			{
				if (recycleSpecialPieceMechanic.TargetType == EPieceType.Charger)
				{
					solved.TrackRecycleCharger = true;
				}
				else if (recycleSpecialPieceMechanic.TargetType == EPieceType.Hourglass)
				{
					solved.TrackRecycleHourglass = true;
				}
			}
		}
	}

	private static void RewriteCentersToSwap(List<ItemSequence> sequences, GridPosition a, GridPosition b)
	{
		for (int i = 0; i < sequences.Count; i++)
		{
			ItemSequence value = sequences[i];
			if (value.Covers(a.Row, a.Col))
			{
				value.CenterRow = a.Row;
				value.CenterCol = a.Col;
			}
			else
			{
				if (!value.Covers(b.Row, b.Col))
				{
					continue;
				}
				value.CenterRow = b.Row;
				value.CenterCol = b.Col;
			}
			sequences[i] = value;
		}
	}

	public List<IJob>? ComputeNext(ResolveContext ctx)
	{
		while (true)
		{
			switch (ctx.Phase)
			{
			case EResolvePhase.Cascade:
			{
				List<IJob> list3 = CascadeResolver.ResolveOneSegment(ctx.Solved);
				if (list3 != null)
				{
					ctx.PendingLandedCols.AddRange(CascadeResolver.LandedCols);
					NotifyConsumers(ctx);
					ctx.CascadeSegments++;
					AdvanceOrDrain(ctx, EResolvePhase.Cascade);
					return list3;
				}
				AdvanceOrDrain(ctx, EResolvePhase.Skill);
				break;
			}
			case EResolvePhase.Land:
			{
				List<IJob> list4 = CascadeResolver.ResolveLandedBottom(ctx.Solved, ctx.PendingLandedCols);
				ctx.PendingLandedCols.Clear();
				if (list4 != null)
				{
					ctx.PendingLandedCols.AddRange(CascadeResolver.LandedCols);
					NotifyConsumers(ctx);
					ctx.Solved.Sequences.Clear();
					Detector.DetectAll(Board, ctx.Solved.Sequences);
					AdvanceOrDrain(ctx, EResolvePhase.Cascade);
					return list4;
				}
				ctx.Phase = ctx.LandReturnPhase;
				break;
			}
			case EResolvePhase.Skill:
			{
				Func<bool>? allGoalsAchieved = AllGoalsAchieved;
				if (allGoalsAchieved != null && allGoalsAchieved())
				{
					ctx.Phase = EResolvePhase.Done;
					break;
				}
				ISkill skill = SkillRunner.TakeReleasable();
				if (skill == null)
				{
					AdvanceOrDrain(ctx, EResolvePhase.TurnSettle);
					break;
				}
				bool isUltimate = SkillRunner.IsUltimate(skill);
				List<IJob> result2 = CascadeResolver.ResolveSkill(ctx.Solved, skill, isUltimate);
				Stats.AddSkillCast(isUltimate);
				SkillRunner.CompleteRelease(skill);
				if (ctx.Solved.ClearedThisSegment.Count > 0)
				{
					NotifyConsumers(ctx);
				}
				ctx.PendingLandedCols.AddRange(CascadeResolver.LandedCols);
				EResolvePhase next = ((ctx.Solved.Sequences.Count <= 0) ? EResolvePhase.Skill : EResolvePhase.Cascade);
				AdvanceOrDrain(ctx, next);
				return result2;
			}
			case EResolvePhase.TurnSettle:
				if (ctx != null && ctx.IsPlayerTurn && !ctx.TurnSettled)
				{
					ctx.TurnSettled = true;
					Round++;
					List<IJob> list = CascadeResolver.ResolveTurnSettle(ctx.Solved);
					if (list != null && ctx.Solved.ClearedThisSegment.Count > 0)
					{
						ctx.PendingLandedCols.AddRange(CascadeResolver.LandedCols);
						NotifyConsumers(ctx);
						AdvanceOrDrain(ctx, EResolvePhase.Cascade);
						return list;
					}
					if (list != null)
					{
						return list;
					}
				}
				if (ctx != null && ctx.IsPlayerTurn && !ctx.MechanicsResolved)
				{
					Func<int, bool>? isFinalTurn = IsFinalTurn;
					if (isFinalTurn != null && isFinalTurn(ctx.Solved.MovesDelta))
					{
						ctx.MechanicsResolved = true;
					}
				}
				if (ctx != null && ctx.IsPlayerTurn && !ctx.MechanicsResolved)
				{
					ctx.MechanicsResolved = true;
					List<IJob> list2 = CascadeResolver.ResolveMechanics(ctx.Solved, Round, Mechanics);
					if (list2 != null)
					{
						ctx.Phase = ((ctx.Solved.Sequences.Count <= 0) ? EResolvePhase.ValidMoveCheck : EResolvePhase.Cascade);
						return list2;
					}
				}
				AdvanceOrDrain(ctx, EResolvePhase.ValidMoveCheck);
				break;
			case EResolvePhase.ValidMoveCheck:
				ctx.Phase = EResolvePhase.Done;
				Detector.CollectValidMoves(Board, ValidMoves);
				if (ValidMoves.Count == 0)
				{
					List<IJob> result = Reshuffler.Reshuffle(Board);
					if (!Reshuffler.LastLayoutFailed)
					{
						Detector.CollectValidMoves(Board, ValidMoves);
						Deadlocked = false;
						return result;
					}
					Deadlocked = true;
					Log.Instance.Error((ELogModule)349, (ELogAuthor)88, "[ComputeNext] ValidMoveCheck 重排凑不出可玩盘面，放弃重排并收口结算", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					Deadlocked = false;
				}
				break;
			default:
				return null;
			}
		}
	}

	private static void AdvanceOrDrain(ResolveContext ctx, EResolvePhase next)
	{
		if (ctx.PendingLandedCols.Count > 0)
		{
			ctx.LandReturnPhase = next;
			ctx.Phase = EResolvePhase.Land;
		}
		else
		{
			ctx.Phase = next;
		}
	}

	[AsyncStateMachine(typeof(_003CDriveAsync_003Ed__55))]
	private UniTask DriveAsync(ResolveContext ctx)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CDriveAsync_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ctx = ctx;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDriveAsync_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void NotifyConsumers(ResolveContext ctx)
	{
		ctx.EliminationSegments++;
		SolvedData solved = ctx.Solved;
		if (solved.SegmentCharge > 0)
		{
			Energy.Charge(solved.SegmentCharge);
		}
		foreach (ISolvedSequencesConsumer consumer in Consumers)
		{
			consumer.OnSequencesSolved(solved);
		}
	}
}
