using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.BubbleBarrier;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public static class ConsciousnessRevealBoundsUtils
{
	public static bool TryGetBounds(ConsciousnessRevealEntry entry, PDA_ConsciousnessManifestProfile_C profile, out ConsciousnessRevealBounds bounds)
	{
		if (entry.TryGetScanBounds != null)
		{
			if (entry.TryGetScanBounds(profile, out bounds))
			{
				return bounds.IsValid;
			}
			return false;
		}
		return TryGetPoint(entry.GetLocation(), out bounds);
	}

	public static bool TryGetPoint(Vector? location, out ConsciousnessRevealBounds bounds)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		bounds = default;
		if (location == null)
		{
			return false;
		}
		bounds = new ConsciousnessRevealBounds(new FVectorDouble(location.X, location.Y, location.Z), 0.0);
		return bounds.IsValid;
	}

	public static bool IsInRange(ConsciousnessManifestContext context, ConsciousnessRevealEntry entry)
	{
		PDA_ConsciousnessManifestProfile_C activeProfile = context.ActiveProfile;
		if (activeProfile != null && TryGetBounds(entry, activeProfile, out var bounds))
		{
			return IsInRange(context, bounds);
		}
		return false;
	}

	public static bool IsInRange(ConsciousnessManifestContext context, ConsciousnessRevealBounds bounds)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (!bounds.IsValid || !float.IsFinite(context.CurrentScanRadius) || context.CurrentScanRadius < 0f)
		{
			return false;
		}
		double num = context.ScanCenter.X - bounds.Center.X;
		double num2 = context.ScanCenter.Y - bounds.Center.Y;
		double num3 = context.ScanCenter.Z - bounds.Center.Z;
		double num4 = (double)context.CurrentScanRadius + bounds.Radius;
		return num * num + num2 * num2 + num3 * num3 <= num4 * num4;
	}

	public static bool TryGetBubbleBounds(BubbleBarrierComponent component, PDA_ConsciousnessManifestProfile_C profile, out ConsciousnessRevealBounds bounds)
	{
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		bounds = default;
		BubbleWorld runtimeWorld = component.RuntimeWorld;
		USceneComponent runtimeRootComponent = component.RuntimeRootComponent;
		if (!((EntityComponent)component).Valid || runtimeWorld.Count == 0 || runtimeRootComponent == null || !((UnrealObject)runtimeRootComponent).IsValid())
		{
			return false;
		}
		if (!(profile is PDA_ConsciousnessManifestBubbleProfile_C { BubbleUseDynamicScanBounds: not false } pDA_ConsciousnessManifestBubbleProfile_C))
		{
			return TryGetPoint(((EntityComponent)component).Entity.GetComponent<BaseActorComponent>()?.ActorLocationProxy, out bounds);
		}
		double num = double.PositiveInfinity;
		double num2 = double.PositiveInfinity;
		double num3 = double.PositiveInfinity;
		double num4 = double.NegativeInfinity;
		double num5 = double.NegativeInfinity;
		double num6 = double.NegativeInfinity;
		for (int i = 0; i < runtimeWorld.Count; i++)
		{
			num = Math.Min(num, runtimeWorld.GetLocalX(i));
			num2 = Math.Min(num2, runtimeWorld.GetLocalY(i));
			num3 = Math.Min(num3, runtimeWorld.GetLocalZ(i));
			num4 = Math.Max(num4, runtimeWorld.GetLocalX(i));
			num5 = Math.Max(num5, runtimeWorld.GetLocalY(i));
			num6 = Math.Max(num6, runtimeWorld.GetLocalZ(i));
		}
		FVectorDouble val = new FVectorDouble((num + num4) * 0.5, (num2 + num5) * 0.5, (num3 + num6) * 0.5);
		double num7 = 0.0;
		for (int j = 0; j < runtimeWorld.Count; j++)
		{
			double num8 = runtimeWorld.GetLocalX(j) - val.X;
			double num9 = runtimeWorld.GetLocalY(j) - val.Y;
			double num10 = runtimeWorld.GetLocalZ(j) - val.Z;
			num7 = Math.Max(num7, num8 * num8 + num9 * num9 + num10 * num10);
		}
		FTransformDouble val2 = runtimeRootComponent.D_K2_GetComponentToWorld();
		FVector scale3D = val2.Scale3D;
		float num11 = Math.Max(Math.Abs(scale3D.X), Math.Max(Math.Abs(scale3D.Y), Math.Abs(scale3D.Z)));
		double radius = (Math.Sqrt(num7) + (double)runtimeWorld.BubbleRadius) * (double)num11;
		bounds = new ConsciousnessRevealBounds(val2.TransformPosition(ref val), radius);
		return AdjustRadius(ref bounds, pDA_ConsciousnessManifestBubbleProfile_C.BubbleScanRadiusScale, pDA_ConsciousnessManifestBubbleProfile_C.BubbleScanRadiusPadding);
	}

	public static bool TryGetFishBounds(Entity entity, PDA_ConsciousnessManifestProfile_C profile, out ConsciousnessRevealBounds bounds)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		bounds = default;
		if (!((ObjectBase)entity).Valid)
		{
			return false;
		}
		if (!(profile is PDA_ConsciousnessManifestFishProfile_C { FishUseDynamicScanBounds: not false } pDA_ConsciousnessManifestFishProfile_C))
		{
			return TryGetPoint(entity.GetComponent<BaseActorComponent>()?.ActorLocationProxy, out bounds);
		}
		SceneItemActorComponent component = entity.GetComponent<SceneItemActorComponent>();
		if (component == null || component.GetSceneInteractionLevelHandleId() < 0)
		{
			return TryGetPoint(entity.GetComponent<BaseActorComponent>()?.ActorLocationProxy, out bounds);
		}
		if (component.GetIsSceneInteractionLoadCompleted() && component.GetInteractionMainActor() is SceneInteractionActor sceneInteractionActor && ((UnrealObject)sceneInteractionActor).IsValid())
		{
			TMap<string, AActor> allActor = sceneInteractionActor.GetAllActor();
			if (allActor != null)
			{
				double num = double.PositiveInfinity;
				double num2 = double.PositiveInfinity;
				double num3 = double.PositiveInfinity;
				double num4 = double.NegativeInfinity;
				double num5 = double.NegativeInfinity;
				double num6 = double.NegativeInfinity;
				bool flag = false;
				Enumerator<string, AActor> enumerator = allActor.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						var (_, val2) = enumerator.Current;
						if (((UnrealObject)val2).IsValid())
						{
							FVectorDouble val3 = default;
							FVector val4 = default;
							val2.D_GetActorBounds(false, ref val3, ref val4, true);
							if (double.IsFinite(val3.X) && double.IsFinite(val3.Y) && double.IsFinite(val3.Z) && float.IsFinite(val4.X) && float.IsFinite(val4.Y) && float.IsFinite(val4.Z) && !(val4.X < 0f) && !(val4.Y < 0f) && !(val4.Z < 0f) && (val4.X != 0f || val4.Y != 0f || val4.Z != 0f))
							{
								num = Math.Min(num, val3.X - (double)val4.X);
								num2 = Math.Min(num2, val3.Y - (double)val4.Y);
								num3 = Math.Min(num3, val3.Z - (double)val4.Z);
								num4 = Math.Max(num4, val3.X + (double)val4.X);
								num5 = Math.Max(num5, val3.Y + (double)val4.Y);
								num6 = Math.Max(num6, val3.Z + (double)val4.Z);
								flag = true;
							}
						}
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
				if (!flag)
				{
					return false;
				}
				double num7 = (num4 - num) * 0.5;
				double num8 = (num5 - num2) * 0.5;
				double num9 = (num6 - num3) * 0.5;
				bounds = new ConsciousnessRevealBounds(new FVectorDouble(num + num7, num2 + num8, num3 + num9), Math.Sqrt(num7 * num7 + num8 * num8 + num9 * num9));
				return AdjustRadius(ref bounds, pDA_ConsciousnessManifestFishProfile_C.FishScanRadiusScale, pDA_ConsciousnessManifestFishProfile_C.FishScanRadiusPadding);
			}
		}
		return false;
	}

	private static bool AdjustRadius(ref ConsciousnessRevealBounds bounds, float scale, float padding)
	{
		if (!bounds.IsValid || !float.IsFinite(scale) || scale < 0f || !float.IsFinite(padding) || padding < 0f)
		{
			return false;
		}
		bounds = bounds with
		{
			Radius = bounds.Radius * (double)scale + (double)padding,
			UnadjustedRadius = bounds.Radius
		};
		return bounds.IsValid;
	}
}
