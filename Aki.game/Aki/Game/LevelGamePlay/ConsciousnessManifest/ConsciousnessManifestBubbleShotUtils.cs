using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.BubbleBarrier;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public static class ConsciousnessManifestBubbleShotUtils
{
	private const float BULLET_ARRIVE_RADIUS = 50f;

	private const float BULLET_ARRIVE_RADIUS_SQUARED = 2500f;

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
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		BubbleShotPlan currentBubbleShotPlan = context.CurrentBubbleShotPlan;
		context.CurrentBubbleShotPlan = null;
		context.AimResult.Reset(context.Mode);
		if (!(context.ActiveProfile is PDA_ConsciousnessManifestBubbleProfile_C pDA_ConsciousnessManifestBubbleProfile_C))
		{
			return;
		}
		context.AimResult.BubbleColor = context.BubbleColor;
		if (!ConsciousnessManifestAimUtils.GetCameraRay(out var origin, out var direction, out var end, pDA_ConsciousnessManifestBubbleProfile_C.MaxAimDistance))
		{
			return;
		}
		context.AimResult.HasAimPoint = true;
		context.AimResult.AimPoint = end;
		BubbleShotPlan reusablePlan = ((currentBubbleShotPlan != null && !context.PendingBubbleShots.ContainsValue(currentBubbleShotPlan)) ? currentBubbleShotPlan : null);
		if (TryFindShotPlan(owner, context, pDA_ConsciousnessManifestBubbleProfile_C, origin, direction, reusablePlan, out BubbleShotPlan bestPlan) && bestPlan != null)
		{
			context.AimResult.IsValidGameplayTarget = true;
			context.AimResult.TargetEntityId = bestPlan.BarrierEntityId;
			context.AimResult.AimPoint = bestPlan.HitWorldPosition;
			if (bestPlan != currentBubbleShotPlan)
			{
				bestPlan.PlanId = ++context.NextBubbleShotPlanId;
			}
			context.CurrentBubbleShotPlan = bestPlan;
		}
	}

	public static void UpdateAimPreview(ConsciousnessManifestContext context)
	{
		int num = context.CurrentBubbleShotPlan?.BarrierEntityId ?? 0;
		bool aimPreviewBlocked = context.PendingBubbleShots.Count > 0;
		ConsciousnessRevealEntry[] entries = ConsciousnessManifestRegistry.Instance.GetEntries();
		foreach (ConsciousnessRevealEntry consciousnessRevealEntry in entries)
		{
			if (consciousnessRevealEntry.Type == EConsciousnessRevealType.BubbleBarrier && consciousnessRevealEntry.GetTarget?.Invoke() is BubbleBarrierComponent bubbleBarrierComponent)
			{
				bubbleBarrierComponent.SetAimPreviewBlocked(aimPreviewBlocked);
				BubbleShotPlan currentBubbleShotPlan = context.CurrentBubbleShotPlan;
				if (currentBubbleShotPlan != null && consciousnessRevealEntry.EntityId == num)
				{
					bubbleBarrierComponent.UpdateAimPreview(currentBubbleShotPlan, GetAimPreviewBlinkSpeed(context, bubbleBarrierComponent, currentBubbleShotPlan));
				}
				else
				{
					bubbleBarrierComponent.ClearAimPreview();
				}
			}
		}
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
		ConsciousnessRevealEntry[] entries = ConsciousnessManifestRegistry.Instance.GetEntries();
		foreach (ConsciousnessRevealEntry consciousnessRevealEntry in entries)
		{
			if (consciousnessRevealEntry.Type == EConsciousnessRevealType.BubbleBarrier && consciousnessRevealEntry.GetTarget?.Invoke() is BubbleBarrierComponent bubbleBarrierComponent)
			{
				bubbleBarrierComponent.ClearAimPreview();
			}
		}
	}

	private static void SetAimPreviewsBlocked(bool blocked)
	{
		ConsciousnessRevealEntry[] entries = ConsciousnessManifestRegistry.Instance.GetEntries();
		foreach (ConsciousnessRevealEntry consciousnessRevealEntry in entries)
		{
			if (consciousnessRevealEntry.Type == EConsciousnessRevealType.BubbleBarrier && consciousnessRevealEntry.GetTarget?.Invoke() is BubbleBarrierComponent bubbleBarrierComponent)
			{
				bubbleBarrierComponent.SetAimPreviewBlocked(blocked);
			}
		}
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

	public static void OnBulletDestroyed(Entity owner, ConsciousnessManifestContext context, BulletInfo bulletInfo)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		int bulletEntityId = bulletInfo.BulletEntityId;
		if (context.PendingBubbleShots.TryGetValue(bulletEntityId, out BubbleShotPlan value))
		{
			if (context.PendingBubbleShotTimers.Remove(bulletEntityId, out TimerHandle value2))
			{
				value2.Remove();
			}
			bool arrived = Vector.DistSquared(bulletInfo.GetActorLocation(), Vector.Create((IVector)(object)value.HitWorldPosition)) <= 2500.0;
			CompletePendingShot(owner, context, bulletEntityId, bulletDestroyed: true, arrived);
		}
	}

	private static void CompletePendingShot(Entity owner, ConsciousnessManifestContext context, int bulletEntityId, bool bulletDestroyed = false, bool arrived = true)
	{
		context.PendingBubbleShotTimers.Remove(bulletEntityId);
		if (!context.PendingBubbleShots.Remove(bulletEntityId, out BubbleShotPlan value))
		{
			return;
		}
		try
		{
			if (!arrived)
			{
				return;
			}
			if (!bulletDestroyed)
			{
				BulletEntity? bulletEntityById = BulletModel.Instance.GetBulletEntityById(bulletEntityId);
				if (bulletEntityById == null || !((ObjectBase)bulletEntityById).Valid)
				{
					return;
				}
				BulletController.Instance.DestroyBullet(bulletEntityId, summonChild: false);
			}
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

	private static bool TryFindShotPlan(Entity owner, ConsciousnessManifestContext context, PDA_ConsciousnessManifestBubbleProfile_C profile, FVector origin, FVector direction, BubbleShotPlan? reusablePlan, out BubbleShotPlan? bestPlan)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		BubbleShotPlan bubbleShotPlan = null;
		ConsciousnessRevealEntry[] entries = ConsciousnessManifestRegistry.Instance.GetEntries();
		foreach (ConsciousnessRevealEntry consciousnessRevealEntry in entries)
		{
			if (consciousnessRevealEntry.Type == EConsciousnessRevealType.BubbleBarrier && context.RevealedTargetKeys.Contains(consciousnessRevealEntry.TargetKey) && consciousnessRevealEntry.GetTarget?.Invoke() is BubbleBarrierComponent bubbleBarrierComponent && bubbleBarrierComponent.TryBuildShotPlan(context.SessionId, origin, direction, context.BubbleColor, out BubbleShotPlan plan) && plan != null && !(plan.HitT > profile.MaxAimDistance) && !ConsciousnessManifestAimUtils.IsBlocked(owner, profile, origin, plan.HitWorldPosition) && (bubbleShotPlan == null || plan.HitT < bubbleShotPlan.HitT))
			{
				bubbleShotPlan = plan;
			}
		}
		bestPlan = ((bubbleShotPlan != null && TryReusePlan(reusablePlan, bubbleShotPlan)) ? reusablePlan : bubbleShotPlan);
		return bestPlan != null;
	}

	private static bool TryReusePlan(BubbleShotPlan? reusablePlan, BubbleShotPlan plan)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (reusablePlan == null || reusablePlan.SessionId != plan.SessionId || reusablePlan.BarrierEntityId != plan.BarrierEntityId || reusablePlan.BarrierGeneration != plan.BarrierGeneration || reusablePlan.WorldVersion != plan.WorldVersion || reusablePlan.HitSlot != plan.HitSlot || reusablePlan.AttachX != plan.AttachX || reusablePlan.AttachY != plan.AttachY || reusablePlan.AttachZ != plan.AttachZ || reusablePlan.Color != plan.Color)
		{
			return false;
		}
		reusablePlan.AimOrigin = plan.AimOrigin;
		reusablePlan.AimDirection = plan.AimDirection;
		reusablePlan.HitWorldPosition = plan.HitWorldPosition;
		reusablePlan.HitT = plan.HitT;
		return true;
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
