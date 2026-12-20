using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.AI;

public sealed class DartsAiTurnPlanner
{
	private readonly struct DartsStageAttempt(EDartsAiStage stage, in DartsTargetSelection targetSelection, in DartsAccuracyResult accuracy, DartsHitResult hit, DartsThrowJudgeResult judge, bool hasCheckoutRoute, DartsCheckoutRoute? checkoutRoute)
	{
		public EDartsAiStage Stage { get; } = stage;

		public DartsTargetSelection TargetSelection { get; } = targetSelection;

		public DartsAccuracyResult Accuracy { get; } = accuracy;

		public DartsHitResult Hit { get; } = hit;

		public DartsThrowJudgeResult Judge { get; } = judge;

		public bool HasCheckoutRoute { get; } = hasCheckoutRoute;

		public DartsCheckoutRoute? CheckoutRoute { get; } = checkoutRoute;
	}

	private readonly struct DartsProjectileAbilityCandidate(in DartsEffectCommand command, DartsTargetZone? forcedTarget = null, DartsBoardLocal? forcedBoardLocal = null, bool skipsStagePlanning = false)
	{
		public DartsEffectCommand Command { get; } = command;

		public DartsTargetZone? ForcedTarget { get; } = forcedTarget;

		public DartsBoardLocal? ForcedBoardLocal { get; } = forcedBoardLocal;

		public bool SkipsStagePlanning { get; } = skipsStagePlanning;
	}

	private sealed class DartsTurnStartAbilitySchedule
	{
		public bool UseTripleThrowAction { get; set; }

		public List<DartsProjectileAbilityCandidate>?[] CandidatesByProjectile { get; }

		public DartsTurnStartAbilitySchedule(int projectileCount)
		{
			CandidatesByProjectile = new List<DartsProjectileAbilityCandidate>[projectileCount];
		}

		public void AddCandidate(int projectileIndex, in DartsProjectileAbilityCandidate candidate)
		{
			List<DartsProjectileAbilityCandidate> list = CandidatesByProjectile[projectileIndex];
			if (list == null)
			{
				list = new List<DartsProjectileAbilityCandidate>();
				CandidatesByProjectile[projectileIndex] = list;
			}
			list.Add(candidate);
		}
	}

	private readonly DartsAbilityEngine AbilityEngine = new DartsAbilityEngine();

	private readonly DartsTargetSelector TargetSelector = new DartsTargetSelector();

	private readonly DartsAccuracyResolver AccuracyResolver = new DartsAccuracyResolver();

	private readonly List<DartsEffectCommand> TriggeredCommandScratch = new List<DartsEffectCommand>();

	public DartsValueResult<DartsTurnPlan> PlanTurn(DartsTurnPlanningRequest request)
	{
		string text = ValidateRequest(request);
		if (text != null)
		{
			return DartsResult.FailValue<DartsTurnPlan>(EDartsResultCode.InvalidConfig, text);
		}
		DartsCheckoutSolver checkoutSolver = request.RuntimeConfig.CheckoutSolver;
		int num = ((request.Round != request.RoundLimit) ? 1 : request.RuntimeConfig.Ai.FinalRoundReplanMaxAttempts);
		for (int i = 0; i < num; i++)
		{
			DartsValueResult<DartsTurnPlan> dartsValueResult = BuildPlan(request, checkoutSolver, i + 1);
			if (!dartsValueResult.Success || dartsValueResult.Value == null)
			{
				return dartsValueResult;
			}
			if (!IsFinalRoundTie(dartsValueResult.Value, request))
			{
				return dartsValueResult;
			}
		}
		return DartsResult.FailValue<DartsTurnPlan>(EDartsResultCode.AiPlanFailed, $"Unable to build a non-tie final-round plan after {num} attempts");
	}

	private DartsValueResult<DartsTurnPlan> BuildPlan(DartsTurnPlanningRequest request, DartsCheckoutSolver checkoutSolver, int planningAttempt)
	{
		DartsShadowMatchState dartsShadowMatchState = new DartsShadowMatchState(request.ActingSide, request.Round, request.RoundLimit, request.PlayerRemain, request.OpponentRemain, request.RemainingProjectiles);
		List<DartsActionPlan> list = new List<DartsActionPlan>(request.RemainingProjectiles);
		bool flag = ShouldCollectPlanTrace(request.RuntimeConfig);
		bool num = flag && request.RuntimeConfig.Ai.EnablePlanTrace;
		List<DartsPlanTraceEntry> trace = (flag ? new List<DartsPlanTraceEntry>(request.RemainingProjectiles) : null);
		List<DartsAbilityTraceEntry> list2 = (num ? new List<DartsAbilityTraceEntry>(request.Abilities.Commands.Count) : null);
		bool hasCheckoutRoute = checkoutSolver.TrySolve(dartsShadowMatchState.ActingRemain, dartsShadowMatchState.RemainingProjectiles, out DartsCheckoutRoute route);
		DartsAbilityEvaluationContext context = CreateAbilityContext(dartsShadowMatchState, 0, hasCheckoutRoute, request.PlayerPreviousTurnBoardLocals.Count, request.PlayerRemain, request.PlayerPreviousTurnScore, request.RuntimeConfig.BoardLookup);
		AbilityEngine.CollectTriggeredCommands(EDartsPlanningAbilityTrigger.PlanTurnStart, in context, request.Abilities, request.Random, TriggeredCommandScratch, list2);
		DartsValueResult<DartsTurnStartAbilitySchedule> dartsValueResult = BuildTurnStartAbilitySchedule(request, dartsShadowMatchState, checkoutSolver, TriggeredCommandScratch);
		if (!dartsValueResult.Success || dartsValueResult.Value == null)
		{
			return DartsResult.FailValue<DartsTurnPlan>(dartsValueResult.Code, dartsValueResult.Message);
		}
		DartsTurnStartAbilitySchedule value = dartsValueResult.Value;
		bool useTripleThrowAction = value.UseTripleThrowAction;
		int num2 = (useTripleThrowAction ? 3 : request.RemainingProjectiles);
		if (useTripleThrowAction && num2 > dartsShadowMatchState.RemainingProjectiles)
		{
			return DartsResult.FailValue<DartsTurnPlan>(EDartsResultCode.AiPlanFailed, "Triple throw cannot start without three remaining projectile slots");
		}
		if (useTripleThrowAction)
		{
			DartsProjectilePlan[] array = new DartsProjectilePlan[num2];
			for (int i = 0; i < num2; i++)
			{
				DartsValueResult<DartsProjectilePlan> dartsValueResult2 = PlanProjectile(request, dartsShadowMatchState, checkoutSolver, i, i, value, trace);
				if (!dartsValueResult2.Success || dartsValueResult2.Value == null)
				{
					return DartsResult.FailValue<DartsTurnPlan>(dartsValueResult2.Code, dartsValueResult2.Message);
				}
				array[i] = dartsValueResult2.Value;
			}
			list.Add(new DartsActionPlan(request.TurnId + ":0", request.ActingSide, EDartsActionKind.TripleThrow, simultaneous: true, consumeRemainingTurn: true, array));
		}
		else
		{
			int num3 = 0;
			while (dartsShadowMatchState.RemainingProjectiles > 0 && !dartsShadowMatchState.Winner.HasValue)
			{
				DartsValueResult<DartsProjectilePlan> dartsValueResult3 = PlanProjectile(request, dartsShadowMatchState, checkoutSolver, 0, num3, value, trace);
				if (!dartsValueResult3.Success || dartsValueResult3.Value == null)
				{
					return DartsResult.FailValue<DartsTurnPlan>(dartsValueResult3.Code, dartsValueResult3.Message);
				}
				list.Add(new DartsActionPlan($"{request.TurnId}:{num3}", request.ActingSide, EDartsActionKind.Single, simultaneous: false, consumeRemainingTurn: false, new _003C_003Ez__ReadOnlySingleElementList<DartsProjectilePlan>(dartsValueResult3.Value)));
				num3++;
			}
		}
		if (list.Count == 0)
		{
			return DartsResult.FailValue<DartsTurnPlan>(EDartsResultCode.AiPlanFailed, "AI plan produced no action");
		}
		return DartsResult.OkValue(new DartsTurnPlan(request.TurnId, request.ActingSide, request.Round, list, dartsShadowMatchState.Snapshot(), trace, planningAttempt, (!flag) ? null : route?.Targets, list2));
	}

	private static bool ShouldCollectPlanTrace(DartsRuntimeConfig config)
	{
		return false;
	}

	private DartsValueResult<DartsProjectilePlan> PlanProjectile(DartsTurnPlanningRequest request, DartsShadowMatchState state, DartsCheckoutSolver checkoutSolver, int projectileIndex, int turnProjectileIndex, DartsTurnStartAbilitySchedule turnStartSchedule, List<DartsPlanTraceEntry>? trace)
	{
		if (state.Winner.HasValue)
		{
			return DartsResult.OkValue(BuildIgnoredProjectile(state, projectileIndex));
		}
		int otherRemain = state.OtherRemain;
		bool hasCheckoutRoute = checkoutSolver.TrySolve(state.ActingRemain, state.RemainingProjectiles, out DartsCheckoutRoute route);
		DartsAbilityEvaluationContext context = CreateAbilityContext(state, turnProjectileIndex, hasCheckoutRoute, request.PlayerPreviousTurnBoardLocals.Count, request.PlayerRemain, request.PlayerPreviousTurnScore, request.RuntimeConfig.BoardLookup);
		bool flag = trace != null && request.RuntimeConfig.Ai.EnablePlanTrace;
		List<DartsAbilityTraceEntry> list = (flag ? new List<DartsAbilityTraceEntry>(request.Abilities.Commands.Count) : null);
		AbilityEngine.CollectTriggeredCommands(EDartsPlanningAbilityTrigger.PlanBeforeProjectile, in context, request.Abilities, request.Random, TriggeredCommandScratch, list);
		DartsProjectileAbilityCandidate? dartsProjectileAbilityCandidate = SelectEffectiveAbility(turnStartSchedule.CandidatesByProjectile[turnProjectileIndex], TriggeredCommandScratch, state, request.RuntimeConfig.BoardLookup, trace != null, out IReadOnlyList<DartsEffectCommand> overriddenAbilities);
		DartsAbilityDecision dartsAbilityDecision = (dartsProjectileAbilityCandidate.HasValue ? AbilityEngine.ResolveSelectedCommand(dartsProjectileAbilityCandidate.Value.Command, in context) : new DartsAbilityDecision());
		DartsSkillBubblePlan bubble = (dartsProjectileAbilityCandidate.HasValue ? BuildSkillBubble(dartsProjectileAbilityCandidate.Value.Command) : null);
		bool flag2 = (dartsProjectileAbilityCandidate.HasValue && dartsProjectileAbilityCandidate.GetValueOrDefault().SkipsStagePlanning) || dartsAbilityDecision.ForcedRawScore.HasValue;
		DartsBoardLocal? dartsBoardLocal = ((!flag2) ? ((DartsBoardLocal?)null) : (dartsProjectileAbilityCandidate?.ForcedBoardLocal ?? dartsAbilityDecision.ForcedBoardLocal));
		DartsTargetZone? dartsTargetZone = dartsProjectileAbilityCandidate?.ForcedTarget ?? dartsAbilityDecision.ForcedTarget;
		DartsTargetSelection selection;
		DartsTargetZone strategyTarget;
		DartsAccuracyResult dartsAccuracyResult;
		EDartsAiStage eDartsAiStage;
		if (dartsBoardLocal.HasValue)
		{
			DartsBoardLocal value = dartsBoardLocal.Value;
			DartsHitResult dartsHitResult = DartsScoreUtil.ScoreBoardLocal(value, request.RuntimeConfig.Rule.BoardGeometry);
			DartsTargetZone finalTarget = new DartsTargetZone(dartsHitResult.Region, dartsHitResult.SectorBaseScore, dartsHitResult.RawScore, value);
			DartsBoardLocal boardLocal = ((dartsProjectileAbilityCandidate.HasValue && dartsProjectileAbilityCandidate.GetValueOrDefault().Command.Type == EDartsAbilityCommandType.ForceRemainScore) ? SampleCanonicalPoint(in finalTarget, request) : value);
			selection = new DartsTargetSelection(in finalTarget, in finalTarget, strategyErrorApplied: false);
			strategyTarget = finalTarget;
			dartsAccuracyResult = new DartsAccuracyResult(EDartsHitMode.Forced, boardLocal);
			eDartsAiStage = EDartsAiStage.SkillForced;
		}
		else if (dartsAbilityDecision.ForcedRawScore.HasValue)
		{
			if (!request.RuntimeConfig.BoardLookup.TryGetCanonicalPoint(dartsAbilityDecision.ForcedRawScore.Value, out var point))
			{
				return DartsResult.FailValue<DartsProjectilePlan>(EDartsResultCode.AiPlanFailed, $"Ability cannot map raw score {dartsAbilityDecision.ForcedRawScore.Value} to a board point");
			}
			DartsHitResult dartsHitResult2 = DartsScoreUtil.ScoreBoardLocal(point, request.RuntimeConfig.Rule.BoardGeometry);
			DartsTargetZone target = new DartsTargetZone(dartsHitResult2.Region, dartsHitResult2.SectorBaseScore, dartsHitResult2.RawScore, point);
			selection = new DartsTargetSelection(in target, in target, strategyErrorApplied: false);
			strategyTarget = target;
			dartsAccuracyResult = new DartsAccuracyResult(EDartsHitMode.Forced, SampleCanonicalPoint(in target, request));
			eDartsAiStage = EDartsAiStage.SkillForced;
		}
		else if (flag2 && dartsTargetZone.HasValue)
		{
			selection = new DartsTargetSelection(dartsTargetZone.Value, dartsTargetZone.Value, strategyErrorApplied: false);
			strategyTarget = dartsTargetZone.Value;
			dartsAccuracyResult = new DartsAccuracyResult(EDartsHitMode.Forced, SampleCanonicalPoint(dartsTargetZone.Value, request));
			eDartsAiStage = EDartsAiStage.SkillForced;
		}
		else
		{
			eDartsAiStage = DartsAiStageEvaluator.Evaluate(state, request.RuntimeConfig.Ai, hasCheckoutRoute);
			if (!TargetSelector.TrySelect(eDartsAiStage, request.Strategy, route, request.Random, out selection))
			{
				return DartsResult.FailValue<DartsProjectilePlan>(EDartsResultCode.AiPlanFailed, $"No target is available for AI stage {eDartsAiStage}");
			}
			strategyTarget = selection.FinalTarget;
			if (dartsTargetZone.HasValue)
			{
				selection = new DartsTargetSelection(selection.BaseTarget, dartsTargetZone.Value, selection.StrategyErrorApplied);
			}
			DartsValueResult<DartsAccuracyResult> dartsValueResult = AccuracyResolver.Resolve(selection.FinalTarget, request.Strategy, request.RuntimeConfig.Rule.BoardGeometry, request.RuntimeConfig.Ai.AccuracySampleMaxAttempts, request.Random);
			if (!dartsValueResult.Success)
			{
				return DartsResult.FailValue<DartsProjectilePlan>(dartsValueResult.Code, dartsValueResult.Message);
			}
			dartsAccuracyResult = dartsValueResult.Value;
		}
		DartsHitResult hit = DartsScoreUtil.ScoreBoardLocal(dartsAccuracyResult.BoardLocal, request.RuntimeConfig.Rule.BoardGeometry);
		EDartsRegion region = hit.Region;
		int sectorBaseScore = hit.SectorBaseScore;
		DartsThrowJudgeResult dartsThrowJudgeResult = DartsScoreUtil.JudgeThrow(state.ActingRemain, hit.RawScore);
		List<DartsAbilityTraceEntry> list2 = (flag ? new List<DartsAbilityTraceEntry>(request.Abilities.Commands.Count) : null);
		bool flag3 = false;
		int num = 0;
		bool preventBustFallbackApplied = false;
		string text = null;
		if (dartsThrowJudgeResult.Result == EDartsThrowResult.Bust && !flag2)
		{
			AbilityEngine.CollectTriggeredCommands(EDartsPlanningAbilityTrigger.PlanAfterHitResolved, in context, request.Abilities, request.Random, TriggeredCommandScratch, list2);
			if (TryFindCommand(TriggeredCommandScratch, EDartsAbilityCommandType.PreventBust, out var result))
			{
				flag3 = true;
				text = result.AbilityId;
				for (int i = 0; i < request.RuntimeConfig.Ai.TargetSelectionMaxAttempts; i++)
				{
					DartsValueResult<DartsStageAttempt> dartsValueResult2 = PlanStageAttempt(request, state, checkoutSolver);
					if (!dartsValueResult2.Success)
					{
						return DartsResult.FailValue<DartsProjectilePlan>(dartsValueResult2.Code, dartsValueResult2.Message);
					}
					num++;
					DartsStageAttempt value2 = dartsValueResult2.Value;
					eDartsAiStage = value2.Stage;
					selection = value2.TargetSelection;
					dartsAccuracyResult = value2.Accuracy;
					hit = value2.Hit;
					dartsThrowJudgeResult = value2.Judge;
					hasCheckoutRoute = value2.HasCheckoutRoute;
					route = value2.CheckoutRoute;
					if (dartsThrowJudgeResult.Result != EDartsThrowResult.Bust)
					{
						break;
					}
				}
				if (dartsThrowJudgeResult.Result == EDartsThrowResult.Bust)
				{
					DartsValueResult<(DartsTargetSelection, DartsAccuracyResult)> dartsValueResult3 = BuildSafeNonBustResult(state.ActingRemain, request.RuntimeConfig.BoardLookup, request.RuntimeConfig.Rule.BoardGeometry, request.Random, in selection);
					if (!dartsValueResult3.Success)
					{
						return DartsResult.FailValue<DartsProjectilePlan>(dartsValueResult3.Code, dartsValueResult3.Message);
					}
					selection = dartsValueResult3.Value.Item1;
					dartsAccuracyResult = dartsValueResult3.Value.Item2;
					hit = DartsScoreUtil.ScoreBoardLocal(dartsAccuracyResult.BoardLocal, request.RuntimeConfig.Rule.BoardGeometry);
					dartsThrowJudgeResult = DartsScoreUtil.JudgeThrow(state.ActingRemain, hit.RawScore);
					preventBustFallbackApplied = true;
				}
			}
		}
		EDartsProjectileDisposition disposition = dartsThrowJudgeResult.Result switch
		{
			EDartsThrowResult.Bust => EDartsProjectileDisposition.Bust, 
			EDartsThrowResult.Checkout => EDartsProjectileDisposition.Checkout, 
			_ => EDartsProjectileDisposition.Normal, 
		};
		List<DartsAbilityTraceEntry> list3 = (flag ? new List<DartsAbilityTraceEntry>(request.Abilities.Commands.Count) : null);
		AbilityEngine.CollectTriggeredCommands(EDartsPlanningAbilityTrigger.PlanAfterProjectile, in context, request.Abilities, request.Random, TriggeredCommandScratch, list3);
		bool flag4 = dartsThrowJudgeResult.Result != EDartsThrowResult.Bust && hit.Region != EDartsRegion.Miss && ContainsCommand(TriggeredCommandScratch, EDartsAbilityCommandType.LockHitRegionNextPlayerTurn);
		IReadOnlyList<string> primaryEffects;
		if (!flag3)
		{
			primaryEffects = dartsAbilityDecision.TriggeredAbilityIds;
		}
		else
		{
			IReadOnlyList<string> readOnlyList = Array.Empty<string>();
			primaryEffects = readOnlyList;
		}
		string additionalEffect = text;
		IReadOnlyList<DartsEffectCommand> afterCommands;
		if (!flag4)
		{
			IReadOnlyList<DartsEffectCommand> readOnlyList2 = Array.Empty<DartsEffectCommand>();
			afterCommands = readOnlyList2;
		}
		else
		{
			IReadOnlyList<DartsEffectCommand> readOnlyList2 = TriggeredCommandScratch;
			afterCommands = readOnlyList2;
		}
		IReadOnlyList<string> effects = MergeAbilityEffects(primaryEffects, additionalEffect, afterCommands);
		DartsProjectilePlan dartsProjectilePlan = new DartsProjectilePlan(projectileIndex, eDartsAiStage, selection.FinalTarget, dartsAccuracyResult.HitMode, dartsAccuracyResult.BoardLocal, hit.Region, hit.RadialBand, hit.SectorBaseScore, hit.RawScore, dartsThrowJudgeResult.AppliedScore, disposition, state.ActingRemain, dartsThrowJudgeResult.NextRemain, effects, flag4, bubble);
		bool blockRouteTargetHit = dartsProjectileAbilityCandidate.HasValue && dartsProjectileAbilityCandidate.GetValueOrDefault().Command.Type == EDartsAbilityCommandType.BlockFinishRoute && dartsProjectileAbilityCandidate.Value.ForcedTarget.HasValue && IsTargetHit(dartsProjectileAbilityCandidate.Value.ForcedTarget.Value, hit);
		state.Apply(dartsProjectilePlan);
		trace?.Add(new DartsPlanTraceEntry(request.RemainingProjectiles - state.RemainingProjectiles - 1, eDartsAiStage, selection.BaseTarget, strategyTarget, selection.FinalTarget, dartsAccuracyResult.HitMode, dartsProjectilePlan.RemainBefore, dartsProjectilePlan.RemainAfter, otherRemain, hasCheckoutRoute, route?.Targets ?? Array.Empty<DartsTargetZone>(), selection.StrategyErrorApplied, dartsProjectileAbilityCandidate?.Command, overriddenAbilities, flag3, region, sectorBaseScore, list, list2, num, preventBustFallbackApplied, blockRouteTargetHit, list3));
		return DartsResult.OkValue(dartsProjectilePlan);
	}

	private DartsValueResult<DartsStageAttempt> PlanStageAttempt(DartsTurnPlanningRequest request, DartsShadowMatchState state, DartsCheckoutSolver checkoutSolver)
	{
		bool hasCheckoutRoute = checkoutSolver.TrySolve(state.ActingRemain, state.RemainingProjectiles, out DartsCheckoutRoute route);
		EDartsAiStage eDartsAiStage = DartsAiStageEvaluator.Evaluate(state, request.RuntimeConfig.Ai, hasCheckoutRoute);
		if (!TargetSelector.TrySelect(eDartsAiStage, request.Strategy, route, request.Random, out var selection))
		{
			return DartsResult.FailValue<DartsStageAttempt>(EDartsResultCode.AiPlanFailed, $"No target is available for AI stage {eDartsAiStage}");
		}
		DartsValueResult<DartsAccuracyResult> dartsValueResult = AccuracyResolver.Resolve(selection.FinalTarget, request.Strategy, request.RuntimeConfig.Rule.BoardGeometry, request.RuntimeConfig.Ai.AccuracySampleMaxAttempts, request.Random);
		if (!dartsValueResult.Success)
		{
			return DartsResult.FailValue<DartsStageAttempt>(dartsValueResult.Code, dartsValueResult.Message);
		}
		DartsAccuracyResult accuracy = dartsValueResult.Value;
		DartsHitResult hit = DartsScoreUtil.ScoreBoardLocal(accuracy.BoardLocal, request.RuntimeConfig.Rule.BoardGeometry);
		DartsThrowJudgeResult judge = DartsScoreUtil.JudgeThrow(state.ActingRemain, hit.RawScore);
		return DartsResult.OkValue(new DartsStageAttempt(eDartsAiStage, in selection, in accuracy, hit, judge, hasCheckoutRoute, route));
	}

	private static bool TryFindCommand(IReadOnlyList<DartsEffectCommand> commands, EDartsAbilityCommandType type, out DartsEffectCommand result)
	{
		for (int i = 0; i < commands.Count; i++)
		{
			if (commands[i].Type == type)
			{
				result = commands[i];
				return true;
			}
		}
		result = default;
		return false;
	}

	private static bool ContainsCommand(IReadOnlyList<DartsEffectCommand> commands, EDartsAbilityCommandType type)
	{
		for (int i = 0; i < commands.Count; i++)
		{
			if (commands[i].Type == type)
			{
				return true;
			}
		}
		return false;
	}

	private static IReadOnlyList<string> MergeAbilityEffects(IReadOnlyList<string> primaryEffects, string? additionalEffect, IReadOnlyList<DartsEffectCommand> afterCommands)
	{
		int num = ((additionalEffect != null) ? 1 : 0);
		if (num == 0 && afterCommands.Count == 0)
		{
			return primaryEffects;
		}
		string[] array = new string[primaryEffects.Count + num + afterCommands.Count];
		for (int i = 0; i < primaryEffects.Count; i++)
		{
			array[i] = primaryEffects[i];
		}
		if (additionalEffect != null)
		{
			array[primaryEffects.Count] = additionalEffect;
		}
		for (int j = 0; j < afterCommands.Count; j++)
		{
			array[primaryEffects.Count + num + j] = afterCommands[j].AbilityId;
		}
		return array;
	}

	private DartsValueResult<DartsTurnStartAbilitySchedule> BuildTurnStartAbilitySchedule(DartsTurnPlanningRequest request, DartsShadowMatchState state, DartsCheckoutSolver checkoutSolver, IReadOnlyList<DartsEffectCommand> commands)
	{
		DartsTurnStartAbilitySchedule dartsTurnStartAbilitySchedule = new DartsTurnStartAbilitySchedule(request.RemainingProjectiles);
		foreach (DartsEffectCommand command2 in commands)
		{
			DartsEffectCommand command = command2;
			switch (command.Type)
			{
			case EDartsAbilityCommandType.TripleThrowAction:
			{
				dartsTurnStartAbilitySchedule.UseTripleThrowAction = true;
				for (int k = 0; k < request.RemainingProjectiles; k++)
				{
					if (!TryResolveForceTarget(in command, request.Random, out var target2))
					{
						return DartsResult.FailValue<DartsTurnStartAbilitySchedule>(EDartsResultCode.InvalidConfig, "Triple throw ability " + command.AbilityId + " has no target");
					}
					dartsTurnStartAbilitySchedule.AddCandidate(k, new DartsProjectileAbilityCandidate(in command, target2, null, skipsStagePlanning: true));
				}
				break;
			}
			case EDartsAbilityCommandType.ForceTarget:
			{
				if (!TryResolveForceTarget(in command, request.Random, out var target))
				{
					return DartsResult.FailValue<DartsTurnStartAbilitySchedule>(EDartsResultCode.InvalidConfig, "Force target ability " + command.AbilityId + " has no valid target");
				}
				AddRandomProjectileCandidates(dartsTurnStartAbilitySchedule, in command, Math.Min(command.Count, request.RemainingProjectiles), target, skipsStagePlanning: true, request.Random);
				break;
			}
			case EDartsAbilityCommandType.MirrorPlayerLastTarget:
			{
				DartsBoardLocal[] array2 = SelectMirrorBoardLocals(request.PlayerPreviousTurnBoardLocals, command.Count, request.RemainingProjectiles, request.Random);
				for (int j = 0; j < array2.Length; j++)
				{
					int projectileIndex = j;
					DartsBoardLocal? forcedBoardLocal = array2[j];
					dartsTurnStartAbilitySchedule.AddCandidate(projectileIndex, new DartsProjectileAbilityCandidate(in command, null, forcedBoardLocal, skipsStagePlanning: true));
				}
				break;
			}
			case EDartsAbilityCommandType.BlockFinishRoute:
			{
				DartsTargetZone[] array = DartsBlockRoutePlanner.BuildTargets(state.OtherRemain, Math.Min(command.Count, request.RemainingProjectiles), checkoutSolver, request.RuntimeConfig.Rule.BoardGeometry, request.Random);
				for (int i = 0; i < array.Length; i++)
				{
					dartsTurnStartAbilitySchedule.AddCandidate(i, new DartsProjectileAbilityCandidate(in command, array[i]));
				}
				break;
			}
			}
		}
		return DartsResult.OkValue(dartsTurnStartAbilitySchedule);
	}

	private static bool TryResolveForceTarget(in DartsEffectCommand command, IDartsRandomSource random, out DartsTargetZone target)
	{
		DartsTargetZone[] targetCandidates = command.TargetCandidates;
		if (targetCandidates != null && targetCandidates.Length > 0)
		{
			target = targetCandidates[random.NextInt(targetCandidates.Length)];
			return true;
		}
		if (command.Target.HasValue)
		{
			target = command.Target.Value;
			return true;
		}
		target = default;
		return false;
	}

	private static void AddRandomProjectileCandidates(DartsTurnStartAbilitySchedule schedule, in DartsEffectCommand command, int affectedCount, DartsTargetZone? forcedTarget, bool skipsStagePlanning, IDartsRandomSource random)
	{
		if (affectedCount > 0)
		{
			int num = schedule.CandidatesByProjectile.Length;
			Span<int> span = stackalloc int[3];
			for (int i = 0; i < num; i++)
			{
				span[i] = i;
			}
			for (int j = 0; j < affectedCount; j++)
			{
				int index = j + random.NextInt(num - j);
				ref int reference = ref span[j];
				ref int reference2 = ref span[index];
				int num2 = span[index];
				int num3 = span[j];
				reference = num2;
				reference2 = num3;
				int projectileIndex = span[j];
				bool skipsStagePlanning2 = skipsStagePlanning;
				schedule.AddCandidate(projectileIndex, new DartsProjectileAbilityCandidate(in command, forcedTarget, null, skipsStagePlanning2));
			}
		}
	}

	private static DartsProjectileAbilityCandidate? SelectEffectiveAbility(IReadOnlyList<DartsProjectileAbilityCandidate>? turnStartCandidates, IReadOnlyList<DartsEffectCommand> beforeProjectileCommands, DartsShadowMatchState state, DartsCanonicalBoardLookup boardLookup, bool collectDebugTrace, out IReadOnlyList<DartsEffectCommand> overriddenAbilities)
	{
		DartsProjectileAbilityCandidate? dartsProjectileAbilityCandidate = null;
		List<DartsEffectCommand> list = (collectDebugTrace ? new List<DartsEffectCommand>() : null);
		if (turnStartCandidates != null)
		{
			for (int i = 0; i < turnStartCandidates.Count; i++)
			{
				if (TryResolveCandidate(turnStartCandidates[i], state, boardLookup, out var resolved))
				{
					dartsProjectileAbilityCandidate = SelectHigherPriority(dartsProjectileAbilityCandidate, in resolved);
					list?.Add(resolved.Command);
				}
			}
		}
		for (int j = 0; j < beforeProjectileCommands.Count; j++)
		{
			DartsEffectCommand command = beforeProjectileCommands[j];
			bool skipsStagePlanning = IsStageBypassingCommand(beforeProjectileCommands[j].Type);
			if (TryResolveCandidate(new DartsProjectileAbilityCandidate(in command, null, null, skipsStagePlanning), state, boardLookup, out var resolved2))
			{
				dartsProjectileAbilityCandidate = SelectHigherPriority(dartsProjectileAbilityCandidate, in resolved2);
				list?.Add(resolved2.Command);
			}
		}
		overriddenAbilities = BuildOverriddenAbilities(list, dartsProjectileAbilityCandidate);
		return dartsProjectileAbilityCandidate;
	}

	private static IReadOnlyList<DartsEffectCommand> BuildOverriddenAbilities(IReadOnlyList<DartsEffectCommand>? resolvedCommands, DartsProjectileAbilityCandidate? selected)
	{
		if (resolvedCommands == null || resolvedCommands.Count <= 1 || !selected.HasValue)
		{
			return Array.Empty<DartsEffectCommand>();
		}
		DartsEffectCommand command = selected.Value.Command;
		List<DartsEffectCommand> list = new List<DartsEffectCommand>(resolvedCommands.Count - 1);
		for (int i = 0; i < resolvedCommands.Count; i++)
		{
			DartsEffectCommand item = resolvedCommands[i];
			if (item.AbilityId != command.AbilityId)
			{
				list.Add(item);
			}
		}
		if (list.Count != 0)
		{
			return list.ToArray();
		}
		return Array.Empty<DartsEffectCommand>();
	}

	private static bool TryResolveCandidate(in DartsProjectileAbilityCandidate candidate, DartsShadowMatchState state, DartsCanonicalBoardLookup boardLookup, out DartsProjectileAbilityCandidate resolved)
	{
		if (candidate.Command.Type == EDartsAbilityCommandType.ForceRemainScore)
		{
			if (!boardLookup.TryGetCanonicalPoint(state.ActingRemain, out var point))
			{
				resolved = default;
				return false;
			}
			DartsEffectCommand command = candidate.Command;
			DartsBoardLocal? forcedBoardLocal = point;
			resolved = new DartsProjectileAbilityCandidate(in command, null, forcedBoardLocal, skipsStagePlanning: true);
			return true;
		}
		resolved = candidate;
		return true;
	}

	private static DartsProjectileAbilityCandidate SelectHigherPriority(DartsProjectileAbilityCandidate? current, in DartsProjectileAbilityCandidate candidate)
	{
		if (current.HasValue && !DartsAbilityPriority.IsHigherPriority(candidate.Command, current.Value.Command))
		{
			return current.Value;
		}
		return candidate;
	}

	private static bool IsStageBypassingCommand(EDartsAbilityCommandType type)
	{
		if ((uint)(type - 1) <= 1u || (uint)(type - 4) <= 1u)
		{
			return true;
		}
		return false;
	}

	private static bool IsTargetHit(in DartsTargetZone target, DartsHitResult hit)
	{
		if (target.Region == hit.Region && target.SectorBaseScore == hit.SectorBaseScore && target.RawScore == hit.RawScore)
		{
			if (target.RequiredRadialBand.HasValue)
			{
				return target.RequiredRadialBand.Value == hit.RadialBand;
			}
			return true;
		}
		return false;
	}

	private static DartsValueResult<(DartsTargetSelection Selection, DartsAccuracyResult Accuracy)> BuildSafeNonBustResult(int remain, DartsCanonicalBoardLookup boardLookup, DartsBoardGeometryConfig geometry, IDartsRandomSource random, in DartsTargetSelection original)
	{
		DartsTargetZone[] scoringZones = boardLookup.ScoringZones;
		for (int i = 0; i < scoringZones.Length; i++)
		{
			DartsTargetZone target = scoringZones[i];
			if (target.RawScore <= remain)
			{
				DartsCanonicalPointSample dartsCanonicalPointSample = DartsCanonicalPointSampler.Sample(in target, geometry, random);
				return DartsResult.OkValue((new DartsTargetSelection(original.BaseTarget, in target, original.StrategyErrorApplied), new DartsAccuracyResult(EDartsHitMode.Forced, dartsCanonicalPointSample.BoardLocal)));
			}
		}
		return DartsResult.FailValue<(DartsTargetSelection, DartsAccuracyResult)>(EDartsResultCode.AiPlanFailed, "No non-bust target is available");
	}

	private static DartsBoardLocal SampleCanonicalPoint(in DartsTargetZone target, DartsTurnPlanningRequest request)
	{
		return DartsCanonicalPointSampler.Sample(in target, request.RuntimeConfig.Rule.BoardGeometry, request.Random).BoardLocal;
	}

	private static DartsProjectilePlan BuildIgnoredProjectile(DartsShadowMatchState state, int projectileIndex)
	{
		DartsProjectilePlan lastProjectile = state.LastProjectile;
		DartsProjectilePlan dartsProjectilePlan = new DartsProjectilePlan(projectileIndex, lastProjectile.Stage, lastProjectile.Target, lastProjectile.HitMode, lastProjectile.BoardLocal, lastProjectile.Region, lastProjectile.RadialBand, lastProjectile.SectorBaseScore, lastProjectile.RawScore, 0, EDartsProjectileDisposition.IgnoredAfterCheckout, state.ActingRemain, state.ActingRemain, lastProjectile.Effects);
		state.Apply(dartsProjectilePlan);
		return dartsProjectilePlan;
	}

	private static DartsAbilityEvaluationContext CreateAbilityContext(DartsShadowMatchState state, int projectileIndex, bool hasCheckoutRoute, int playerPreviousTurnRecordCount, int playerRemain, int playerLastRoundScore, DartsCanonicalBoardLookup boardLookup)
	{
		return new DartsAbilityEvaluationContext(state.Round, state.ActingRemain, state.OtherRemain, projectileIndex, hasCheckoutRoute, playerPreviousTurnRecordCount, playerRemain, playerLastRoundScore, boardLookup.CanScoreWithSingleDart(state.ActingRemain));
	}

	private static DartsSkillBubblePlan? BuildSkillBubble(in DartsEffectCommand command)
	{
		if (command.Bubble == null)
		{
			return null;
		}
		EDartsAbilityCommandType type = command.Type;
		if (((uint)(type - 1) > 1u && (uint)(type - 4) > 1u) || 1 == 0)
		{
			return null;
		}
		return new DartsSkillBubblePlan(command.AbilityId, command.Type, command.Priority, command.StableIndex, command.Bubble);
	}

	private static DartsBoardLocal[] SelectMirrorBoardLocals(IReadOnlyList<DartsBoardLocal> playerPreviousTurnBoardLocals, int configuredCount, int remainingProjectiles, IDartsRandomSource random)
	{
		int num = Math.Min(configuredCount, Math.Min(remainingProjectiles, playerPreviousTurnBoardLocals.Count));
		if (num <= 0)
		{
			return Array.Empty<DartsBoardLocal>();
		}
		DartsBoardLocal[] array = new DartsBoardLocal[playerPreviousTurnBoardLocals.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = playerPreviousTurnBoardLocals[i];
		}
		DartsBoardLocal[] array2 = new DartsBoardLocal[num];
		for (int j = 0; j < num; j++)
		{
			int num2 = j + random.NextInt(array.Length - j);
			ref DartsBoardLocal reference = ref array[j];
			ref DartsBoardLocal reference2 = ref array[num2];
			DartsBoardLocal dartsBoardLocal = array[num2];
			DartsBoardLocal dartsBoardLocal2 = array[j];
			reference = dartsBoardLocal;
			reference2 = dartsBoardLocal2;
			DartsBoardLocal dartsBoardLocal3 = array[j];
			array2[j] = new DartsBoardLocal
			{
				Xmm = dartsBoardLocal3.Xmm,
				Ymm = dartsBoardLocal3.Ymm
			};
		}
		return array2;
	}

	private static bool IsFinalRoundTie(DartsTurnPlan plan, DartsTurnPlanningRequest request)
	{
		if (request.Round == request.RoundLimit && !plan.ProjectedEndState.Winner.HasValue)
		{
			return plan.ProjectedEndState.PlayerRemain == plan.ProjectedEndState.OpponentRemain;
		}
		return false;
	}

	private static string? ValidateRequest(DartsTurnPlanningRequest request)
	{
		if (string.IsNullOrWhiteSpace(request.TurnId))
		{
			return "TurnId is required";
		}
		if (request.Round <= 0 || request.RoundLimit <= 0 || request.Round > request.RoundLimit)
		{
			return "Round must be within the configured round limit";
		}
		if (request.RemainingProjectiles <= 0 || request.RemainingProjectiles > request.RuntimeConfig.Ai.MaxProjectilesPerAction)
		{
			return "RemainingProjectiles exceeds the supported action capacity";
		}
		if (request.PlayerRemain <= 0 || request.OpponentRemain <= 0)
		{
			return "Planning requires both competitors to have a positive remaining score";
		}
		return null;
	}
}
