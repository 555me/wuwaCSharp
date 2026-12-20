using System;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.Camera;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public static class ConsciousnessManifestAimUtils
{
	[StaticVariableRuleIgnore]
	private static FHitResult? TraceHitScratch = new FHitResult();

	[StaticVariableRuleIgnore]
	private static readonly TArray<AActor> TraceIgnoreActorsScratch = new TArray<AActor>();

	private static TArray<AActor> PrepareIgnoreActors(Entity owner)
	{
		TraceIgnoreActorsScratch.Empty(true);
		AActor val = owner.GetComponent<BaseActorComponent>()?.Owner;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			TraceIgnoreActorsScratch.Add(val);
		}
		return TraceIgnoreActorsScratch;
	}

	public static bool GetCameraRay(out FVector origin, out FVector direction, out FVectorDouble end, float maxDistance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		origin = default;
		direction = default;
		end = default;
		CameraModelInstance mainModel = CameraController.Instance.MainModel;
		origin = new FVector((float)mainModel.CameraLocation.X, (float)mainModel.CameraLocation.Y, (float)mainModel.CameraLocation.Z);
		Vector val = Vector.Create();
		mainModel.CameraRotator.Vector(val);
		val.Normalize(9.99999993922529E-09);
		FVectorDouble val2 = val.ToUeVector(false);
		direction = FVectorDouble.op_Implicit(ref val2);
		end = new FVectorDouble((double)(origin.X + direction.X * maxDistance), (double)(origin.Y + direction.Y * maxDistance), (double)(origin.Z + direction.Z * maxDistance));
		return true;
	}

	public static bool TraceCamera(Entity owner, float maxAimDistance, ETraceTypeQuery worldTraceChannel, out AActor? hitActor, out FVectorDouble hitPoint)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		hitActor = null;
		hitPoint = default;
		if (!GetCameraRay(out var origin, out var _, out var end, maxAimDistance))
		{
			return false;
		}
		FHitResult val = TraceHitScratch ?? new FHitResult();
		TArray<AActor> val2 = PrepareIgnoreActors(owner);
		bool flag = UKismetSystemLibrary.D_LineTraceSingle((UObject)(object)GlobalData.World, new FVectorDouble((double)origin.X, (double)origin.Y, (double)origin.Z), end, worldTraceChannel, false, ref val2, (EDrawDebugTrace)0, ref val, true, (Nullable)null, (Nullable)null, 5f);
		TraceHitScratch = val;
		if (!flag || (UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null)
		{
			hitPoint = end;
			return false;
		}
		hitActor = val.Actor.Get();
		hitPoint = new FVectorDouble((double)val.ImpactPoint.X, (double)val.ImpactPoint.Y, (double)val.ImpactPoint.Z);
		return true;
	}

	public static bool IsBlocked(Entity owner, PDA_ConsciousnessManifestBubbleProfile_C profile, FVector origin, FVectorDouble target, float tolerance = 20f)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		FHitResult val = TraceHitScratch ?? new FHitResult();
		TArray<AActor> val2 = PrepareIgnoreActors(owner);
		bool flag = UKismetSystemLibrary.D_LineTraceSingle((UObject)(object)GlobalData.World, new FVectorDouble((double)origin.X, (double)origin.Y, (double)origin.Z), target, TEnumAsByte<ETraceTypeQuery>.op_Implicit(profile.WorldTraceChannel), false, ref val2, (EDrawDebugTrace)0, ref val, true, (Nullable)null, (Nullable)null, 5f);
		TraceHitScratch = val;
		double num = target.X - (double)origin.X;
		double num2 = target.Y - (double)origin.Y;
		double num3 = target.Z - (double)origin.Z;
		double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		if (flag && (UnrealScriptStructProxy)(object)val != (UnrealScriptStructProxy)null)
		{
			return (double)(val.Distance + tolerance) < num4;
		}
		return false;
	}

	static ConsciousnessManifestAimUtils()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
	}
}
