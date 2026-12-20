using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Effect;

public static class EffectCrossSectionPlane
{
	[StaticVariableRuleIgnore]
	public static readonly FName PlaneEnableParam = new FName("XS_PlaneEnable");

	[StaticVariableRuleIgnore]
	public static readonly FName EnableUserParam = new FName("User.XS_PlaneEnable");

	[StaticVariableRuleIgnore]
	public static readonly FName OriginUserParam = new FName("User.XS_PlaneOriginWS");

	[StaticVariableRuleIgnore]
	public static readonly FName NormalUserParam = new FName("User.XS_PlaneNormalWS");

	[StaticVariableRuleIgnore]
	public static readonly FName PlaneNormalParam = new FName("XS_PlaneNormal");

	[StaticVariableRuleIgnore]
	public static readonly FName PlaneOffsetParam = new FName("XS_PlaneOffset");

	[StaticVariableRuleIgnore]
	public static readonly FName SpawnPlaneEnableParam = new FName("XS_SpawnPlaneEnable");

	[StaticVariableRuleIgnore]
	private static readonly ConditionalWeakTable<UKuroMaterialControllerComponent, object> SkeletalPlaneOwners = new ConditionalWeakTable<UKuroMaterialControllerComponent, object>();

	private const double MinNormalLength = 0.001;

	public static bool IsCrossSectionEffect(UEffectModelBase? effectModel)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		UEffectModelGroup val = (UEffectModelGroup)(object)((effectModel is UEffectModelGroup) ? effectModel : null);
		if (val != null)
		{
			Enumerator<UEffectModelBase, float> enumerator = val.EffectData.Keys.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					UEffectModelBase current = enumerator.Current;
					if (current != null && ((UnrealObject)current).IsValid())
					{
						UEffectModelNiagara val2 = (UEffectModelNiagara)(object)((current is UEffectModelNiagara) ? current : null);
						if (val2 != null && HasPlaneEnableParam(val2))
						{
							return true;
						}
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			return false;
		}
		UEffectModelNiagara val3 = (UEffectModelNiagara)(object)((effectModel is UEffectModelNiagara) ? effectModel : null);
		if (val3 != null)
		{
			return HasPlaneEnableParam(val3);
		}
		return false;
	}

	public static EffectParameterNiagara CreatePlaneParameter(UObject worldContext, FVectorDouble origin, FVector normal)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		EffectParameterNiagara effectParameterNiagara = new EffectParameterNiagara();
		int num = 1;
		List<(FName, float)> list = new List<(FName, float)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(FName, float)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (EnableUserParam, 1f);
		effectParameterNiagara.UserParameterFloat = list;
		index = 2;
		List<(FName, FVector)> list2 = new List<(FName, FVector)>(index);
		CollectionsMarshal.SetCount(list2, index);
		Span<(FName, FVector)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (OriginUserParam, UKismetMathLibrary.WD_WorldToLocal(worldContext, origin));
		num++;
		span2[num] = (NormalUserParam, normal);
		effectParameterNiagara.UserParameterVector = list2;
		return effectParameterNiagara;
	}

	public static void SetupSpawnPlaneTowardsLauncher(int effectHandle, UObject worldContext, FVectorDouble launcherLocation)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (!EffectSystem.Instance.IsValid(effectHandle))
		{
			return;
		}
		AActor sureEffectActor = EffectSystem.Instance.GetSureEffectActor(effectHandle);
		bool hasSpawnOrigin = sureEffectActor != null;
		FVectorDouble spawnOrigin = (hasSpawnOrigin ? sureEffectActor.D_K2_GetActorLocation() : default(FVectorDouble));
		EffectSystem.Instance.DynamicRegisterSpawnCallback(effectHandle, (ELoadEffectResult result, int handle) =>
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			if (result == ELoadEffectResult.Success && ((UnrealObject)worldContext).IsValid() && EffectSystem.Instance.IsValid(handle))
			{
				UEffectModelBase effectModel = EffectSystem.Instance.GetEffectModel(handle);
				bool flag = IsCrossSectionEffect(effectModel);
				if (flag || IsStandaloneSkeletalSpawnPlaneEffect(effectModel))
				{
					AActor sureEffectActor2 = EffectSystem.Instance.GetSureEffectActor(handle);
					if (sureEffectActor2 != null)
					{
						FVectorDouble val = (hasSpawnOrigin ? spawnOrigin : sureEffectActor2.D_K2_GetActorLocation());
						double num = launcherLocation.X - val.X;
						double num2 = launcherLocation.Y - val.Y;
						double num3 = launcherLocation.Z - val.Z;
						double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
						FVector normal = ((num4 > 0.001) ? new FVector((float)(num / num4), (float)(num2 / num4), (float)(num3 / num4)) : new FVector(0f, 0f, 1f));
						if (flag)
						{
							EffectSystem.Instance.SetEffectParameterNiagara(handle, CreatePlaneParameter(worldContext, val, normal));
						}
						FollowPlaneOnSkeletalMeshes(handle, sureEffectActor2, val, normal);
					}
				}
			}
		});
	}

	private static bool IsStandaloneSkeletalSpawnPlaneEffect(UEffectModelBase? effectModel)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UEffectModelSkeletalMesh val = (UEffectModelSkeletalMesh)(object)((effectModel is UEffectModelSkeletalMesh) ? effectModel : null);
		FKuroCurveFloat val2 = default;
		if (val != null && val.FloatParameters.TryGetValue(SpawnPlaneEnableParam, ref val2) && !val2.bUseCurve && float.IsFinite(val2.Constant))
		{
			return val2.Constant > 0.5f;
		}
		return false;
	}

	private static void FollowPlaneOnSkeletalMeshes(int handle, AActor effectActor, FVectorDouble origin, FVector normal)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		TArray<UActorComponent> val = effectActor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		if (val.Num() == 0)
		{
			return;
		}
		UActorComponent val2 = val.Get(0);
		USkeletalMeshComponent meshComp = (USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null);
		if (meshComp == null)
		{
			return;
		}
		UKuroMaterialControllerComponent controller = UKuroMaterialControllerComponent.AddOrGetMaterialControllerComponentFromActor(effectActor);
		if (controller == null)
		{
			return;
		}
		object planeOwner = new object();
		SkeletalPlaneOwners.Remove(controller);
		SkeletalPlaneOwners.Add(controller, planeOwner);
		controller.AddFloatUpdateParamPermanent(PlaneEnableParam, 1f, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0, (EKuroCharMeshPart)17);
		WriteComponentSpacePlane(controller, meshComp, origin, normal);
		Ticker ticker = null;
		ticker = TickSystem.Instance.Add((Action<float>)((float _) =>
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			if (!SkeletalPlaneOwners.TryGetValue(controller, out object value) || value != planeOwner)
			{
				TickSystem.Instance.Remove(ticker.Id);
			}
			else if (EffectSystem.Instance.IsValid(handle) && ((UnrealObject)meshComp).IsValid() && ((UnrealObject)controller).IsValid())
			{
				WriteComponentSpacePlane(controller, meshComp, origin, normal);
			}
			else
			{
				TickSystem.Instance.Remove(ticker.Id);
				SkeletalPlaneOwners.Remove(controller);
				if (((UnrealObject)controller).IsValid())
				{
					RemoveComponentSpacePlane(controller);
				}
			}
		}), "EffectCrossSectionPlane.FollowPlaneOnSkeletalMeshes", (ETickingGroup)5, false, 0, false);
	}

	public static void WriteComponentSpacePlane(UKuroMaterialControllerComponent controller, USkeletalMeshComponent meshComp, FVectorDouble origin, FVector normal)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((USceneComponent)meshComp).D_K2_GetComponentLocation();
		double num = (origin.X - val.X) * (double)normal.X + (origin.Y - val.Y) * (double)normal.Y + (origin.Z - val.Z) * (double)normal.Z;
		FVectorDouble val2 = ((USceneComponent)meshComp).D_GetForwardVector();
		FVectorDouble val3 = ((USceneComponent)meshComp).D_GetRightVector();
		FVectorDouble val4 = ((USceneComponent)meshComp).D_GetUpVector();
		double num2 = (double)normal.X * val2.X + (double)normal.Y * val2.Y + (double)normal.Z * val2.Z;
		double num3 = (double)normal.X * val3.X + (double)normal.Y * val3.Y + (double)normal.Z * val3.Z;
		double num4 = (double)normal.X * val4.X + (double)normal.Y * val4.Y + (double)normal.Z * val4.Z;
		controller.AddColorUpdateParamPermanent(PlaneNormalParam, new FLinearColor((float)num2, (float)num3, (float)num4, 0f), (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0, (EKuroCharMeshPart)17);
		controller.AddFloatUpdateParamPermanent(PlaneOffsetParam, (float)num, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0, (EKuroCharMeshPart)17);
	}

	private static void RemoveComponentSpacePlane(UKuroMaterialControllerComponent controller)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		controller.RemoveFloatUpdateParamPermanent(PlaneEnableParam, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0, (EKuroCharMeshPart)17);
		controller.RemoveFloatUpdateParamPermanent(PlaneOffsetParam, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0, (EKuroCharMeshPart)17);
		controller.RemoveColorUpdateParamPermanent(PlaneNormalParam, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0, (EKuroCharMeshPart)17);
	}

	public static FVector RotatePlaneNormal(FVector up, FVector forward, FVector rotation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		if (!float.IsFinite(rotation.X) || !float.IsFinite(rotation.Y) || !float.IsFinite(rotation.Z))
		{
			rotation = default;
		}
		double num = Math.Sqrt(up.X * up.X + up.Y * up.Y + up.Z * up.Z);
		up = ((double.IsFinite(num) && !(num < 1E-06)) ? new FVector((float)((double)up.X / num), (float)((double)up.Y / num), (float)((double)up.Z / num)) : new FVector(0f, 0f, 1f));
		float num2 = forward.X * up.X + forward.Y * up.Y + forward.Z * up.Z;
		float num3 = forward.X - num2 * up.X;
		float num4 = forward.Y - num2 * up.Y;
		float num5 = forward.Z - num2 * up.Z;
		double num6 = Math.Sqrt(num3 * num3 + num4 * num4 + num5 * num5);
		if (!double.IsFinite(num6) || num6 < 1E-06)
		{
			forward = ((Math.Abs(up.X) < 0.9f) ? new FVector(1f, 0f, 0f) : new FVector(0f, 1f, 0f));
			num2 = forward.X * up.X + forward.Y * up.Y + forward.Z * up.Z;
			num3 = forward.X - num2 * up.X;
			num4 = forward.Y - num2 * up.Y;
			num5 = forward.Z - num2 * up.Z;
			num6 = Math.Sqrt(num3 * num3 + num4 * num4 + num5 * num5);
		}
		forward = new FVector((float)((double)num3 / num6), (float)((double)num4 / num6), (float)((double)num5 / num6));
		FVector val = new FVector(up.Y * forward.Z - up.Z * forward.Y, up.Z * forward.X - up.X * forward.Z, up.X * forward.Y - up.Y * forward.X);
		FVector upVector = UKismetMathLibrary.GetUpVector(new FRotator(rotation.Y, rotation.Z, rotation.X));
		return new FVector(forward.X * upVector.X + val.X * upVector.Y + up.X * upVector.Z, forward.Y * upVector.X + val.Y * upVector.Y + up.Y * upVector.Z, forward.Z * upVector.X + val.Z * upVector.Y + up.Z * upVector.Z);
	}

	private static bool HasPlaneEnableParam(UEffectModelNiagara niagara)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		TMap<FName, FKuroCurveFloat> floatParameters = niagara.FloatParameters;
		FKuroCurveFloat val = default;
		if (!floatParameters.TryGetValue(PlaneEnableParam, ref val))
		{
			return floatParameters.TryGetValue(EnableUserParam, ref val);
		}
		return true;
	}

	static EffectCrossSectionPlane()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
	}
}
