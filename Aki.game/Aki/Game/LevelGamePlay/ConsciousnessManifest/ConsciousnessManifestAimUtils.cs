using System;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.Camera;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public static class ConsciousnessManifestAimUtils
{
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
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		hitActor = null;
		hitPoint = default;
		if (!GetCameraRay(out var origin, out var _, out var end, maxAimDistance))
		{
			return false;
		}
		FHitResult val = new FHitResult();
		TArray<AActor> val2 = new TArray<AActor>();
		AActor val3 = owner.GetComponent<BaseActorComponent>()?.Owner;
		if (val3 != null && ((UnrealObject)val3).IsValid())
		{
			val2.Add(val3);
		}
		if (!UKismetSystemLibrary.D_LineTraceSingle((UObject)(object)GlobalData.World, new FVectorDouble((double)origin.X, (double)origin.Y, (double)origin.Z), end, worldTraceChannel, false, ref val2, (EDrawDebugTrace)0, ref val, true, (Nullable)null, (Nullable)null, 5f) || (UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null)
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
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		FHitResult val = new FHitResult();
		TArray<AActor> val2 = new TArray<AActor>();
		AActor val3 = owner.GetComponent<BaseActorComponent>()?.Owner;
		if (val3 != null && ((UnrealObject)val3).IsValid())
		{
			val2.Add(val3);
		}
		bool flag = UKismetSystemLibrary.D_LineTraceSingle((UObject)(object)GlobalData.World, new FVectorDouble((double)origin.X, (double)origin.Y, (double)origin.Z), target, TEnumAsByte<ETraceTypeQuery>.op_Implicit(profile.WorldTraceChannel), false, ref val2, (EDrawDebugTrace)0, ref val, true, (Nullable)null, (Nullable)null, 5f);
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
}
