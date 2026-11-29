using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.BubbleBarrier;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public static class ConsciousnessManifestBubbleShotUtils
{
	public static bool CanFire(Entity owner, ConsciousnessManifestContext context)
	{
		ConsciousnessManifestBubbleColorUtils.Instance.Refresh(owner, context);
		if (((ObjectBase)owner).Valid && context.IsActive && IsBubbleMode(context.Mode) && context.PendingBubbleShots.Count == 0)
		{
			return IsCurrentColorUsable(context);
		}
		return false;
	}

	public static void UpdateAim(Entity owner, ConsciousnessManifestContext context)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		context.CurrentBubbleShotPlan = null;
		context.AimResult.Reset(context.Mode);
		if (!(context.ActiveProfile is PDA_ConsciousnessManifestBubbleProfile_C pDA_ConsciousnessManifestBubbleProfile_C))
		{
			return;
		}
		context.AimResult.BubbleColor = context.BubbleColor;
		if (ConsciousnessManifestAimUtils.GetCameraRay(out var origin, out var direction, out var end, pDA_ConsciousnessManifestBubbleProfile_C.MaxAimDistance))
		{
			context.AimResult.HasAimPoint = true;
			context.AimResult.AimPoint = end;
			if (TryFindShotPlan(owner, context, origin, direction, out BubbleShotPlan bestPlan) && bestPlan != null)
			{
				context.AimResult.IsValidGameplayTarget = true;
				context.AimResult.TargetEntityId = bestPlan.BarrierEntityId;
				context.AimResult.AimPoint = bestPlan.HitWorldPosition;
				bestPlan.PlanId = ++context.NextBubbleShotPlanId;
				context.CurrentBubbleShotPlan = bestPlan;
			}
		}
	}

	public static void UpdateAimPreview(ConsciousnessManifestContext context)
	{
		int selectedBarrierEntityId = context.CurrentBubbleShotPlan?.BarrierEntityId ?? 0;
		bool hasPendingShot = context.PendingBubbleShots.Count > 0;
		ConsciousnessManifestRegistry.Instance.Visit((ConsciousnessRevealEntry entry) =>
		{
			if (entry.Type == EConsciousnessRevealType.BubbleBarrier && entry.GetTarget?.Invoke() is BubbleBarrierComponent bubbleBarrierComponent)
			{
				bubbleBarrierComponent.SetAimPreviewBlocked(hasPendingShot);
				BubbleShotPlan currentBubbleShotPlan = context.CurrentBubbleShotPlan;
				if (currentBubbleShotPlan != null && entry.EntityId == selectedBarrierEntityId)
				{
					bubbleBarrierComponent.UpdateAimPreview(currentBubbleShotPlan, GetAimPreviewBlinkSpeed(context, bubbleBarrierComponent, currentBubbleShotPlan));
				}
				else
				{
					bubbleBarrierComponent.ClearAimPreview();
				}
			}
		});
	}

	private static float? GetAimPreviewBlinkSpeed(ConsciousnessManifestContext context, BubbleBarrierComponent barrier, BubbleShotPlan plan)
	{
		if (!context.IsActive || !(context.ActiveProfile is PDA_ConsciousnessManifestBubbleEnergyProfile_C { DefaultAimPreviewBlinkSpeed: var defaultAimPreviewBlinkSpeed, SuccessAimPreviewBlinkSpeed: var successAimPreviewBlinkSpeed } pDA_ConsciousnessManifestBubbleEnergyProfile_C))
		{
			return null;
		}
		if (float.IsFinite(successAimPreviewBlinkSpeed) && successAimPreviewBlinkSpeed > 0f && pDA_ConsciousnessManifestBubbleEnergyProfile_C.UniversalBubbleMinEliminateCount > 0 && barrier.PredictEliminatedBubbleCount(plan) >= pDA_ConsciousnessManifestBubbleEnergyProfile_C.UniversalBubbleMinEliminateCount)
		{
			return successAimPreviewBlinkSpeed;
		}
		if (!float.IsFinite(defaultAimPreviewBlinkSpeed) || !(defaultAimPreviewBlinkSpeed > 0f))
		{
			return null;
		}
		return defaultAimPreviewBlinkSpeed;
	}

	public static void ClearAimPreviews()
	{
		ConsciousnessManifestRegistry.Instance.Visit((ConsciousnessRevealEntry entry) =>
		{
			if (entry.Type == EConsciousnessRevealType.BubbleBarrier && entry.GetTarget?.Invoke() is BubbleBarrierComponent bubbleBarrierComponent)
			{
				bubbleBarrierComponent.ClearAimPreview();
			}
		});
	}

	private static void SetAimPreviewsBlocked(bool blocked)
	{
		ConsciousnessManifestRegistry.Instance.Visit((ConsciousnessRevealEntry entry) =>
		{
			if (entry.Type == EConsciousnessRevealType.BubbleBarrier && entry.GetTarget?.Invoke() is BubbleBarrierComponent bubbleBarrierComponent)
			{
				bubbleBarrierComponent.SetAimPreviewBlocked(blocked);
			}
		});
	}

	public static bool RegisterFiredBullet(Entity owner, ConsciousnessManifestContext context, int bulletEntityId, int planId)
	{
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected Obj, but got Unknown
		if (((ObjectBase)owner).Valid && context.IsActive && IsBubbleMode(context.Mode) && bulletEntityId > 0 && context.PendingBubbleShots.Count <= 0)
		{
			BulletEntity? bulletEntityById = BulletModel.Instance.GetBulletEntityById(bulletEntityId);
			if (bulletEntityById != null && ((ObjectBase)bulletEntityById).Valid)
			{
				if (planId == 0)
				{
					context.BubbleReloadRequested = true;
					ConsciousnessManifestBubbleColorUtils.Instance.Refresh(owner, context);
					return true;
				}
				BubbleShotPlan currentBubbleShotPlan = context.CurrentBubbleShotPlan;
				if (currentBubbleShotPlan == null || currentBubbleShotPlan.PlanId != planId || currentBubbleShotPlan.SessionId != context.SessionId || context.PendingBubbleShots.Count > 0)
				{
					return false;
				}
				BulletInfo bulletInfo = BulletModel.Instance.GetBulletEntityById(bulletEntityId)?.GetBulletInfo();
				float num = Math.Abs((bulletInfo?.MoveInfo.BulletSpeed ?? 0f) * (bulletInfo?.MoveInfo.BulletSpeedRatio ?? 0f));
				if (bulletInfo == null || (double)num <= 1E-08)
				{
					return false;
				}
				float val = (float)(Vector.Dist(bulletInfo.GetActorLocation(), Vector.Create((IVector)(object)currentBubbleShotPlan.HitWorldPosition)) / (double)num * 1000.0);
				TimerHandle val2 = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					CompletePendingShot(owner, context, bulletEntityId);
				}), Math.Max(val, 20f), (Stat)null, "ConsciousnessManifest.BubbleShotArrival", false, 1f);
				if (val2 == null)
				{
					return false;
				}
				context.PendingBubbleShots[bulletEntityId] = currentBubbleShotPlan;
				context.PendingBubbleShotTimers[bulletEntityId] = val2;
				SetAimPreviewsBlocked(blocked: true);
				context.CurrentBubbleShotPlan = null;
				context.BubbleReloadRequested = true;
				ConsciousnessManifestBubbleColorUtils.Instance.Refresh(owner, context);
				return true;
			}
		}
		return false;
	}

	public static void ClearPendingShots(ConsciousnessManifestContext context)
	{
		int[] array = NoLinq.ToArray<int>((IEnumerable<int>)context.PendingBubbleShots.Keys);
		context.PendingBubbleShots.Clear();
		foreach (TimerHandle value in context.PendingBubbleShotTimers.Values)
		{
			value.Remove();
		}
		context.PendingBubbleShotTimers.Clear();
		context.CurrentBubbleShotPlan = null;
		SetAimPreviewsBlocked(blocked: false);
		int[] array2 = array;
		foreach (int id in array2)
		{
			BulletController.Instance.DestroyBullet(id, summonChild: false);
		}
	}

	private static void CompletePendingShot(Entity owner, ConsciousnessManifestContext context, int bulletEntityId)
	{
		context.PendingBubbleShotTimers.Remove(bulletEntityId);
		if (!context.PendingBubbleShots.Remove(bulletEntityId, out BubbleShotPlan value))
		{
			return;
		}
		try
		{
			BulletEntity? bulletEntityById = BulletModel.Instance.GetBulletEntityById(bulletEntityId);
			if (bulletEntityById == null || !((ObjectBase)bulletEntityById).Valid)
			{
				return;
			}
			BulletController.Instance.DestroyBullet(bulletEntityId, summonChild: false);
			if (((ObjectBase)owner).Valid && context.IsActive && value.SessionId == context.SessionId)
			{
				bool flag = false;
				bool eliminated = false;
				int eliminatedBubbleCount = 0;
				if (ConsciousnessManifestRegistry.Instance.GetEntity(value.BarrierEntityId)?.GetTarget?.Invoke() is BubbleBarrierComponent bubbleBarrierComponent)
				{
					flag = bubbleBarrierComponent.CommitShot(value, out eliminated, out eliminatedBubbleCount);
				}
				if (flag && (!eliminated || eliminatedBubbleCount > 0))
				{
					EventSystem.Instance.EmitWithTarget(owner, EEventName.ConsciousnessManifestBubbleShotSettled, value.Color, eliminatedBubbleCount);
				}
			}
		}
		finally
		{
			if (((ObjectBase)owner).Valid && context.IsActive && value.SessionId == context.SessionId)
			{
				ConsciousnessManifestBubbleColorUtils.Instance.Refresh(owner, context);
			}
			SetAimPreviewsBlocked(context.PendingBubbleShots.Count > 0);
		}
	}

	private static bool TryFindShotPlan(Entity owner, ConsciousnessManifestContext context, FVector origin, FVector direction, out BubbleShotPlan? bestPlan)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		BubbleShotPlan candidate = null;
		PDA_ConsciousnessManifestProfile_C activeProfile = context.ActiveProfile;
		PDA_ConsciousnessManifestBubbleProfile_C profile = activeProfile as PDA_ConsciousnessManifestBubbleProfile_C;
		if (profile == null)
		{
			bestPlan = null;
			return false;
		}
		ConsciousnessManifestRegistry.Instance.Visit((ConsciousnessRevealEntry entry) =>
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			if (entry.Type == EConsciousnessRevealType.BubbleBarrier && context.RevealedTargetKeys.Contains(entry.TargetKey) && entry.GetTarget?.Invoke() is BubbleBarrierComponent bubbleBarrierComponent && bubbleBarrierComponent.TryBuildShotPlan(context.SessionId, origin, direction, context.BubbleColor, out BubbleShotPlan plan) && plan != null && !(plan.HitT > profile.MaxAimDistance) && !ConsciousnessManifestAimUtils.IsBlocked(owner, profile, origin, plan.HitWorldPosition) && (candidate == null || plan.HitT < candidate.HitT))
			{
				candidate = plan;
			}
		});
		bestPlan = candidate;
		return bestPlan != null;
	}

	private static bool IsBubbleMode(EConsciousnessManifestMode mode)
	{
		if (mode == EConsciousnessManifestMode.Bubble || mode == EConsciousnessManifestMode.BubbleEnergy)
		{
			return true;
		}
		return false;
	}

	public static bool IsCurrentColorUsable(ConsciousnessManifestContext context)
	{
		if (context != null && context.IsActive && !context.BubbleReloadRequested)
		{
			if (!context.HasLoadedUniversalBubble)
			{
				return context.UsableBubbleColors.Contains(context.BubbleColor);
			}
			return true;
		}
		return false;
	}
}
