using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public static class ConsciousnessManifestDebugDrawUtils
{
	public const string DEBUG_KEY = "ConsciousnessManifest";

	private const int SPHERE_SEGMENTS = 32;

	private const float TARGET_POINT_SIZE = 12f;

	public static void DrawModeOnScreen(ConsciousnessManifestContext context)
	{
	}

	public static void DrawScanField(ConsciousnessManifestContext context)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (context.IsActive && SundryModel.Instance.GetModuleDebugLevel("ConsciousnessManifest") > 0)
		{
			FVectorDouble val = ToVectorDouble(context.ScanCenter);
			DrawTargets(context, val);
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, val, context.CurrentScanRadius, 32, (Nullable)ColorUtils.LinearCyan, 0f, 2f);
			float num = context.ActiveProfile?.ScanMaxRadius ?? context.CurrentScanRadius;
			if (num > context.CurrentScanRadius)
			{
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, val, num, 32, (Nullable)ColorUtils.LinearWhite, 0f, 1f);
			}
			FVectorDouble val2 = new FVectorDouble(val.X, val.Y, val.Z + 100.0);
			UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, val2, $"Manifest Mode={context.Mode} Radius={context.CurrentScanRadius:F0}/{num:F0}", (AActor)null, (Nullable)ColorUtils.LinearWhite, 0f);
		}
	}

	public static void DrawPendingBubbleShots(ConsciousnessManifestContext context)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (SundryModel.Instance.GetModuleDebugLevel("ConsciousnessManifest") < 3 || !context.IsActive)
		{
			return;
		}
		foreach (var (num2, bubbleShotPlan2) in context.PendingBubbleShots)
		{
			Vector val = BulletModel.Instance.GetBulletEntityById(num2)?.GetBulletInfo().GetActorLocation();
			if (val != null)
			{
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, ToVectorDouble(val), bubbleShotPlan2.HitWorldPosition, ColorUtils.LinearBlue, 0f, 2f);
			}
			UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, bubbleShotPlan2.HitWorldPosition, $"Plan={bubbleShotPlan2.PlanId} Bullet={num2} Barrier={bubbleShotPlan2.BarrierEntityId} Color={bubbleShotPlan2.Color}", (AActor)null, (Nullable)ColorUtils.LinearBlue, 0f);
		}
	}

	private static void DrawTargets(ConsciousnessManifestContext context, FVectorDouble center)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		ConsciousnessManifestRegistry.Instance.Visit((ConsciousnessRevealEntry entry) =>
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			if (MatchesMode(entry.Type, context.Mode))
			{
				PDA_ConsciousnessManifestProfile_C activeProfile = context.ActiveProfile;
				if (activeProfile != null && ConsciousnessRevealBoundsUtils.TryGetBounds(entry, activeProfile, out var bounds))
				{
					FVectorDouble center2 = bounds.Center;
					bool flag = ConsciousnessRevealBoundsUtils.IsInRange(context, bounds);
					FLinearColor val = (flag ? ColorUtils.LinearGreen : ColorUtils.LinearRed);
					double radius = bounds.Radius;
					if (radius > 0.0 && radius <= 3.4028234663852886E+38)
					{
						UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, center2, (float)bounds.Radius, 32, (Nullable)val, 0f, 1f);
					}
					UKismetSystemLibrary.D_DrawDebugPoint((UObject)(object)GlobalData.World, center2, 12f, val, 0f);
					double? unadjustedRadius = bounds.UnadjustedRadius;
					if (unadjustedRadius.HasValue)
					{
						double valueOrDefault = unadjustedRadius.GetValueOrDefault();
						if (valueOrDefault > 0.0 && valueOrDefault <= 3.4028234663852886E+38 && MathUtils.Instance.IsNearlyEqual(valueOrDefault, bounds.Radius, (double?)null))
						{
							UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, center2, (float)valueOrDefault, 32, (Nullable)ColorUtils.LinearWhite, 0f, 1f);
						}
					}
					UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, center, center2, val, 0f, 1f);
					string text = (bounds.UnadjustedRadius.HasValue ? "Dynamic" : "Point");
					if (bounds.UnadjustedRadius.HasValue)
					{
						text += $" RawRadius={bounds.UnadjustedRadius.Value:F0}";
					}
					UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, center2, $"{entry.Type} {entry.Source} {(flag ? "IN" : "OUT")} {text} Radius={bounds.Radius:F0} {entry.TargetKey}", (AActor)null, (Nullable)val, 0f);
				}
			}
		});
	}

	private static bool MatchesMode(EConsciousnessRevealType type, EConsciousnessManifestMode mode)
	{
		switch (mode)
		{
		case EConsciousnessManifestMode.Fish:
			return type == EConsciousnessRevealType.FishCluster;
		case EConsciousnessManifestMode.Bubble:
		case EConsciousnessManifestMode.BubbleEnergy:
			return type == EConsciousnessRevealType.BubbleBarrier;
		case EConsciousnessManifestMode.Jellyfish:
			return type == EConsciousnessRevealType.JellyfishBarrier;
		default:
			return false;
		}
	}

	private static FVectorDouble ToVectorDouble(Vector vector)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return new FVectorDouble(vector.X, vector.Y, vector.Z);
	}
}
