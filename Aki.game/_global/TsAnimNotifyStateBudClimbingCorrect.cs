using System;
using System.Collections.Generic;
using Aki.Game.NewWorld.Character.Common.Component.Move;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateBudClimbingCorrect.TsAnimNotifyStateBudClimbingCorrect_C")]
public class TsAnimNotifyStateBudClimbingCorrect : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private readonly Dictionary<USkeletalMeshComponent, BudClimbingCorrectParams> CachedMap = new Dictionary<USkeletalMeshComponent, BudClimbingCorrectParams>();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateBudClimbingCorrect.TsAnimNotifyStateBudClimbingCorrect_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_EnableDebugLog;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableDebugLog
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugLog);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugLog) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyBegin(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, float totalDuration)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		if (!(((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null) is TsBaseCharacter { CharacterActorComponent: { } characterActorComponent } tsBaseCharacter) || !((EntityComponent)characterActorComponent).Valid || animation == null || totalDuration <= 0f)
		{
			return false;
		}
		CharacterActorComponent characterActorComponent2 = tsBaseCharacter.CharacterActorComponent;
		UKuroCustomMovementBudClimbing val = ((EntityComponent)characterActorComponent2).Entity.GetComponent<CharacterBudClimbingComponent>()?.BudClimbingExtension;
		if (val == null || (int)val.GetPhase() != 4 || !IsClimbing(tsBaseCharacter))
		{
			return false;
		}
		FTransformDouble val2 = val.D_GetCharTargetTransform();
		FKuroBudClimbingArriveParams arriveParams = val.ArriveParams;
		EKuroBudClimbingHandType nextHandType = val.GetNextHandType();
		float num;
		if ((int)nextHandType != 0)
		{
			num = (((int)nextHandType != 1) ? 0f : arriveParams.LeftHandArriveDrift);
		}
		else
		{
			num = arriveParams.RightHandArriveDrift;
		}
		float num2 = num;
		if (num2 <= 0.0001f)
		{
			num2 = arriveParams.FallbackArriveDistance;
		}
		if (num2 <= 0.0001f)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)58, "[BudClimbingCorrect] 未配置到达位移，无法确定理想到达起点", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)characterActorComponent2).Entity).Id)));
			return false;
		}
		FQuat val3 = ((AActor)tsBaseCharacter).K2_GetActorQuaternion();
		FQuat normalized = val3.GetNormalized(1E-08f);
		FVectorDouble value = ((AActor)tsBaseCharacter).D_K2_GetActorLocation();
		FTransformDouble val4 = val.D_GetArriveStartTransform();
		val3 = val4.GetRotation();
		FQuat normalized2 = val3.GetNormalized(1E-08f);
		FVector moveDirectionLocal = val.GetMoveDirectionLocal();
		FVector val5 = normalized.RotateVector(ref moveDirectionLocal);
		FVector val6 = val5.GetSafeNormal(1E-08f);
		val3 = val2.GetRotation();
		FQuat normalized3 = val3.GetNormalized(1E-08f);
		if (val6.IsNearlyZero(0.0001f))
		{
			val6 = normalized3.GetUpVector();
		}
		FVectorDouble location = val2.GetLocation();
		FVectorDouble val7 = new FVectorDouble(ref val6);
		FVectorDouble val8 = (ref val7) * (double)num2;
		FVectorDouble value2 = (ref location) - (ref val8);
		FVectorDouble location2 = val4.GetLocation();
		BudClimbingCorrectParams budClimbingCorrectParams = new BudClimbingCorrectParams
		{
			BeginTime = ((UAnimNotifyState)this).GetCurrentTimeLength(),
			TotalDuration = totalDuration,
			Animation = animation,
			EnableDebugLog = false,
			TargetPosition = location,
			TargetRotation = normalized3
		};
		val3 = normalized2.Inverse();
		FQuat val9 = (ref normalized3) * (ref val3);
		budClimbingCorrectParams.DeltaRotation = val9.GetNormalized(1E-08f);
		budClimbingCorrectParams.AppliedRotation = FQuat.Identity;
		BudClimbingCorrectParams budClimbingCorrectParams2 = budClimbingCorrectParams;
		Vector deltaPos = budClimbingCorrectParams2.DeltaPos;
		val7 = (ref value2) - (ref location2);
		deltaPos.FromUeVector(ref val7);
		UAnimInstance val10 = ((EntityComponent)characterActorComponent2).Entity.GetComponent<CharacterAnimationComponent>()?.MainAnimInstance;
		if (val10 != null)
		{
			float remainingTime = MathF.Max(totalDuration - budClimbingCorrectParams2.BeginTime, 0f);
			InitChannel(budClimbingCorrectParams2.ChX, val10, CharacterNameDefines.Instance.ROOT_X, remainingTime, (float)budClimbingCorrectParams2.DeltaPos.X);
			InitChannel(budClimbingCorrectParams2.ChY, val10, CharacterNameDefines.Instance.ROOT_Y, remainingTime, (float)budClimbingCorrectParams2.DeltaPos.Y);
			InitChannel(budClimbingCorrectParams2.ChZ, val10, CharacterNameDefines.Instance.ROOT_Z, remainingTime, (float)budClimbingCorrectParams2.DeltaPos.Z);
			InitChannel(budClimbingCorrectParams2.ChLook, val10, CharacterNameDefines.Instance.ROOT_LOOK, remainingTime, 1f);
		}
		CachedMap[meshComp] = budClimbingCorrectParams2;
		if (budClimbingCorrectParams2.EnableDebugLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray12<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)characterActorComponent2).Entity).Id);
			buffer[1] = ("Animation", ((UnrealUObject)animation).GetName());
			buffer[2] = ("Frame", Time.Instance.Frame);
			buffer[3] = ("UEFrame", UKismetSystemLibrary.GetFrameCount());
			buffer[4] = ("Hand", nextHandType);
			buffer[5] = ("到达位移", FmtNum(num2));
			buffer[6] = ("TotalDuration", FmtNum(totalDuration));
			buffer[7] = ("startTime", FmtNum(budClimbingCorrectParams2.BeginTime));
			buffer[8] = ("目标Pos", FmtVec(location));
			buffer[9] = ("目标Rot", FmtRot(normalized3.Rotator()));
			buffer[10] = ("理想起点Pos", FmtVec(value2));
			buffer[11] = ("理想起点Rot", FmtRot(normalized3.Rotator()));
			instance.Info((ELogModule)85, (ELogAuthor)58, "[BudClimbingCorrect] Begin", (ReadOnlySpan<(string, object)>)buffer);
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray12<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)characterActorComponent2).Entity).Id);
			buffer2[1] = ("基线ActorPos", FmtVec(location2));
			buffer2[2] = ("基线来源", "原生ArriveStartLocation/ArriveStartQuat");
			buffer2[3] = ("ANS触发Pos", FmtVec(value));
			buffer2[4] = ("ANS前已移动", FmtVec((ref value) - (ref location2)));
			buffer2[5] = ("运行时Rot", FmtRot(normalized2.Rotator()));
			buffer2[6] = ("位置偏差DeltaPos", FmtVec(budClimbingCorrectParams2.DeltaPos.ToUeVector(false)));
			buffer2[7] = ("旋转偏差DeltaRot", FmtRot(budClimbingCorrectParams2.DeltaRotation.Rotator()));
			buffer2[8] = ("通道X.Range", FmtNum(budClimbingCorrectParams2.ChX.Range));
			buffer2[9] = ("通道Y.Range", FmtNum(budClimbingCorrectParams2.ChY.Range));
			buffer2[10] = ("通道Z.Range", FmtNum(budClimbingCorrectParams2.ChZ.Range));
			buffer2[11] = ("通道Look.Range", FmtNum(budClimbingCorrectParams2.ChLook.Range));
			instance2.Info((ELogModule)85, (ELogAuthor)58, "[BudClimbingCorrect] Begin", (ReadOnlySpan<(string, object)>)buffer2);
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyTick(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, float frameDeltaTime)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Invalid comparison between Unknown and I4
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		if (meshComp == null || !CachedMap.TryGetValue(meshComp, out BudClimbingCorrectParams value))
		{
			return false;
		}
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter { CharacterActorComponent: { } characterActorComponent } tsBaseCharacter) || !((EntityComponent)characterActorComponent).Valid || value.Animation != animation || !IsClimbing(tsBaseCharacter))
		{
			if (value.EnableDebugLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("Animation", (animation != null) ? ((UnrealUObject)animation).GetName() : null);
				buffer[1] = ("原因", "角色、动画或移动模式已失效");
				buffer[2] = ("currentTime", FmtNum(((UAnimNotifyState)this).GetCurrentTimeLength()));
				buffer[3] = ("TotalDuration", FmtNum(value.TotalDuration));
				instance.Info((ELogModule)85, (ELogAuthor)58, "[BudClimbingCorrect] Tick取消", (ReadOnlySpan<(string, object)>)buffer);
			}
			CachedMap.Remove(meshComp);
			return false;
		}
		CharacterActorComponent characterActorComponent2 = tsBaseCharacter.CharacterActorComponent;
		UKuroCustomMovementBudClimbing val = ((EntityComponent)characterActorComponent2).Entity.GetComponent<CharacterBudClimbingComponent>()?.BudClimbingExtension;
		if (val == null || (int)val.GetPhase() != 4)
		{
			if (value.EnableDebugLog)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)characterActorComponent2).Entity).Id);
				buffer2[1] = ("Phase", (val != null) ? new Nullable(val.GetPhase()) : ((Nullable)null));
				buffer2[2] = ("currentTime", FmtNum(((UAnimNotifyState)this).GetCurrentTimeLength()));
				buffer2[3] = ("TotalDuration", FmtNum(value.TotalDuration));
				instance2.Info((ELogModule)85, (ELogAuthor)58, "[BudClimbingCorrect] Tick取消", (ReadOnlySpan<(string, object)>)buffer2);
			}
			CachedMap.Remove(meshComp);
			return false;
		}
		ApplyIncrement(characterActorComponent2, value, ((UAnimNotifyState)this).GetCurrentTimeLength(), forceFull: false);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyEnd(USkeletalMeshComponent meshComp, UAnimSequenceBase animation)
	{
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		if (meshComp == null || !CachedMap.Remove(meshComp, out BudClimbingCorrectParams value))
		{
			if (EnableDebugLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("原因", "没有有效修正缓存");
				buffer[1] = ("currentTime", FmtNum(((UAnimNotifyState)this).GetCurrentTimeLength()));
				instance.Info((ELogModule)85, (ELogAuthor)58, "[BudClimbingCorrect] End跳过", (ReadOnlySpan<(string, object)>)buffer);
			}
			return false;
		}
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter { CharacterActorComponent: { } characterActorComponent } tsBaseCharacter) || !((EntityComponent)characterActorComponent).Valid || value.Animation != animation || !IsClimbing(tsBaseCharacter))
		{
			if (value.EnableDebugLog)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("原因", "角色、动画或移动模式已失效");
				buffer2[1] = ("currentTime", FmtNum(((UAnimNotifyState)this).GetCurrentTimeLength()));
				instance2.Info((ELogModule)85, (ELogAuthor)58, "[BudClimbingCorrect] End取消", (ReadOnlySpan<(string, object)>)buffer2);
			}
			return false;
		}
		float currentTimeLength = ((UAnimNotifyState)this).GetCurrentTimeLength();
		float num = MathF.Min(0.001f, value.TotalDuration * 0.5f);
		bool flag = currentTimeLength > 0f && currentTimeLength >= value.TotalDuration - num;
		if (value.EnableDebugLog)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray11<(string, object)> buffer3 = default;
			buffer3[0] = ("EntityId", ((ObjectBase)((EntityComponent)tsBaseCharacter.CharacterActorComponent).Entity).Id);
			buffer3[1] = ("Frame", Time.Instance.Frame);
			buffer3[2] = ("UEFrame", UKismetSystemLibrary.GetFrameCount());
			buffer3[3] = ("自然结束", flag);
			buffer3[4] = ("currentTime", FmtNum(currentTimeLength));
			buffer3[5] = ("TotalDuration", FmtNum(value.TotalDuration));
			buffer3[6] = ("startTime", FmtNum(value.BeginTime));
			buffer3[7] = ("补满前累计X", FmtNum(value.ChX.Acc));
			buffer3[8] = ("补满前累计Y", FmtNum(value.ChY.Acc));
			buffer3[9] = ("补满前累计Z", FmtNum(value.ChZ.Acc));
			buffer3[10] = ("补满前旋转进度", FmtNum(value.ChLook.Acc));
			instance3.Info((ELogModule)85, (ELogAuthor)58, "[BudClimbingCorrect] End", (ReadOnlySpan<(string, object)>)buffer3);
		}
		if (flag)
		{
			ApplyIncrement(tsBaseCharacter.CharacterActorComponent, value, currentTimeLength, forceFull: true);
		}
		if (value.EnableDebugLog)
		{
			ref FQuat deltaRotation = ref value.DeltaRotation;
			FQuat val = value.AppliedRotation.Inverse();
			FQuat val2 = (ref deltaRotation) * (ref val);
			FQuat normalized = val2.GetNormalized(1E-08f);
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray12<(string, object)> buffer4 = default;
			buffer4[0] = ("EntityId", ((ObjectBase)((EntityComponent)tsBaseCharacter.CharacterActorComponent).Entity).Id);
			buffer4[1] = ("累加位移X", FmtNum(value.AppliedX));
			buffer4[2] = ("预期偏差X", FmtNum(value.DeltaPos.X));
			buffer4[3] = ("误差X", FmtNum(value.AppliedX - value.DeltaPos.X));
			buffer4[4] = ("累加位移Y", FmtNum(value.AppliedY));
			buffer4[5] = ("预期偏差Y", FmtNum(value.DeltaPos.Y));
			buffer4[6] = ("误差Y", FmtNum(value.AppliedY - value.DeltaPos.Y));
			buffer4[7] = ("累加位移Z", FmtNum(value.AppliedZ));
			buffer4[8] = ("预期偏差Z", FmtNum(value.DeltaPos.Z));
			buffer4[9] = ("误差Z", FmtNum(value.AppliedZ - value.DeltaPos.Z));
			buffer4[10] = ("累计旋转进度", FmtNum(value.ChLook.Acc));
			buffer4[11] = ("未补旋转", FmtRot(normalized.Rotator()));
			instance4.Info((ELogModule)85, (ELogAuthor)58, "[BudClimbingCorrect] 累加校验", (ReadOnlySpan<(string, object)>)buffer4);
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override string GetNotifyName()
	{
		return "花苞攀爬修正起始位置旋转偏差";
	}

	private static bool IsClimbing(TsBaseCharacter owner)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent characterMovement = ((ACharacter)owner).CharacterMovement;
		if (characterMovement != null && characterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6))
		{
			return characterMovement.CustomMovementMode == 20;
		}
		return false;
	}

	private static void InitChannel(BudClimbingCorrectChannel channel, UAnimInstance mainAnim, FName curveName, float remainingTime, float target)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		float mainAnimsCurveValueWithDelta = mainAnim.GetMainAnimsCurveValueWithDelta(curveName, 0f, true, false);
		channel.Range = mainAnim.GetMainAnimsCurveValueWithDelta(curveName, remainingTime, true, false) - mainAnimsCurveValueWithDelta;
		channel.PrevValue = mainAnimsCurveValueWithDelta;
		channel.Acc = 0f;
		channel.AddRate = (MathUtils.Instance.IsNearlyZero((double)channel.Range, (double?)null) ? 0f : (target / channel.Range));
	}

	private static float StepApplied(BudClimbingCorrectChannel channel, UAnimInstance? mainAnim, FName curveName, float target, float timeAlpha, bool forceFull)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (forceFull)
		{
			float result = target - channel.Acc;
			channel.Acc = target;
			return result;
		}
		float num;
		if (mainAnim != null && !MathUtils.Instance.IsNearlyZero((double)channel.Range, (double?)null))
		{
			float mainAnimsCurveValueWithDelta = mainAnim.GetMainAnimsCurveValueWithDelta(curveName, 0f, true, false);
			num = channel.AddRate * (mainAnimsCurveValueWithDelta - channel.PrevValue);
			channel.PrevValue = mainAnimsCurveValueWithDelta;
		}
		else
		{
			num = target * timeAlpha - channel.Acc;
		}
		channel.Acc += num;
		return num;
	}

	private static void ApplyIncrement(CharacterActorComponent actorComp, BudClimbingCorrectParams state, float currentTime, bool forceFull)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance mainAnim = ((EntityComponent)actorComp).Entity.GetComponent<CharacterAnimationComponent>()?.MainAnimInstance;
		float num = state.TotalDuration - state.BeginTime;
		float num2 = ((num > 0f) ? MathUtils.Instance.Clamp((currentTime - state.BeginTime) / num, 0f, 1f) : 1f);
		float num3 = StepApplied(state.ChX, mainAnim, CharacterNameDefines.Instance.ROOT_X, (float)state.DeltaPos.X, num2, forceFull);
		float num4 = StepApplied(state.ChY, mainAnim, CharacterNameDefines.Instance.ROOT_Y, (float)state.DeltaPos.Y, num2, forceFull);
		float num5 = StepApplied(state.ChZ, mainAnim, CharacterNameDefines.Instance.ROOT_Z, (float)state.DeltaPos.Z, num2, forceFull);
		float num6 = StepApplied(state.ChLook, mainAnim, CharacterNameDefines.Instance.ROOT_LOOK, 1f, num2, forceFull);
		FQuat appliedRotation = FQuat.Slerp(ref FQuat.Identity, ref state.DeltaRotation, state.ChLook.Acc);
		FQuat val = state.AppliedRotation.Inverse();
		FQuat val2 = (ref appliedRotation) * (ref val);
		FQuat normalized = val2.GetNormalized(1E-08f);
		FVectorDouble val3 = (state.EnableDebugLog ? ((AActor)actorComp.Actor).D_K2_GetActorLocation() : FVectorDouble.ZeroVector);
		actorComp.AddActorWorldOffsetAndQuat(new FVectorDouble((double)num3, (double)num4, (double)num5), normalized, "TsAnimNotifyStateBudClimbingCorrect", sweep: false);
		state.AppliedRotation = appliedRotation;
		if (state.EnableDebugLog)
		{
			FVectorDouble value = ((AActor)actorComp.Actor).D_K2_GetActorLocation();
			FVectorDouble val4 = (ref value) - (ref val3);
			state.AppliedX += val4.X;
			state.AppliedY += val4.Y;
			state.AppliedZ += val4.Z;
			string text = (forceFull ? "[BudClimbingCorrect] End补偿" : "[BudClimbingCorrect] Tick");
			LogChannel(((ObjectBase)((EntityComponent)actorComp).Entity).Id, text, "X(RootX)", state.ChX, num3, val4.X, state.AppliedX, state.DeltaPos.X);
			LogChannel(((ObjectBase)((EntityComponent)actorComp).Entity).Id, text, "Y(RootY)", state.ChY, num4, val4.Y, state.AppliedY, state.DeltaPos.Y);
			LogChannel(((ObjectBase)((EntityComponent)actorComp).Entity).Id, text, "Z(RootZ)", state.ChZ, num5, val4.Z, state.AppliedZ, state.DeltaPos.Z);
			Log instance = Log.Instance;
			string text2 = text + " 通道Look(RootLook)";
			_003C_003Ey__InlineArray7<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)actorComp).Entity).Id);
			buffer[1] = ("AddRate", FmtNum(state.ChLook.AddRate));
			buffer[2] = ("本帧增量", FmtNum(num6));
			buffer[3] = ("累计进度", FmtNum(state.ChLook.Acc));
			buffer[4] = ("本帧旋转", FmtRot(normalized.Rotator()));
			buffer[5] = ("累计旋转", FmtRot(appliedRotation.Rotator()));
			buffer[6] = ("旋转偏差", FmtRot(state.DeltaRotation.Rotator()));
			instance.Info((ELogModule)85, (ELogAuthor)58, text2, (ReadOnlySpan<(string, object)>)buffer);
			FQuat val5 = ((AActor)actorComp.Actor).K2_GetActorQuaternion();
			Log instance2 = Log.Instance;
			string text3 = text + " 结果";
			_003C_003Ey__InlineArray11<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)actorComp).Entity).Id);
			buffer2[1] = ("Frame", Time.Instance.Frame);
			buffer2[2] = ("UEFrame", UKismetSystemLibrary.GetFrameCount());
			buffer2[3] = ("currentTime", FmtNum(currentTime));
			buffer2[4] = ("时间进度", FmtNum(num2));
			buffer2[5] = ("当前Pos", FmtVec(value));
			buffer2[6] = ("当前Rot", FmtRot(val5.Rotator()));
			buffer2[7] = ("目标Pos", FmtVec(state.TargetPosition));
			buffer2[8] = ("目标Rot", FmtRot(state.TargetRotation.Rotator()));
			buffer2[9] = ("回调位置残差", FmtVec((ref state.TargetPosition) - (ref value)));
			ref(string, object) reference = ref buffer2[10];
			ref FQuat targetRotation = ref state.TargetRotation;
			val = val5.Inverse();
			val2 = (ref targetRotation) * (ref val);
			val2 = val2.GetNormalized(1E-08f);
			reference = ("回调旋转残差", FmtRot(val2.Rotator()));
			instance2.Info((ELogModule)85, (ELogAuthor)58, text3, (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	private static void LogChannel(int entityId, string tag, string channelName, BudClimbingCorrectChannel channel, float increment, double actualIncrement, double actualSum, double target)
	{
		Log instance = Log.Instance;
		string text = tag + " 通道" + channelName;
		_003C_003Ey__InlineArray11<(string, object)> buffer = default;
		buffer[0] = ("EntityId", entityId);
		buffer[1] = ("AddRate", FmtNum(channel.AddRate));
		buffer[2] = ("本帧增量", FmtNum(increment));
		buffer[3] = ("实际增量", FmtNum(actualIncrement));
		buffer[4] = ("累加位移", FmtNum(actualSum));
		buffer[5] = ("累计施加", FmtNum(channel.Acc));
		buffer[6] = ("误差", FmtNum(actualSum - (double)channel.Acc));
		buffer[7] = ("轴偏差", FmtNum(target));
		buffer[8] = ("曲线跨度", FmtNum(channel.Range));
		buffer[9] = ("曲线当前值", FmtNum(channel.PrevValue));
		buffer[10] = ("曲线回退时间插值", MathUtils.Instance.IsNearlyZero((double)channel.Range, (double?)null));
		instance.Info((ELogModule)85, (ELogAuthor)58, text, (ReadOnlySpan<(string, object)>)buffer);
	}

	private static string FmtNum(double value)
	{
		return value.ToString("F2");
	}

	private static string FmtVec(FVectorDouble value)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		return $"({value.X:F2}, {value.Y:F2}, {value.Z:F2})";
	}

	private static string FmtRot(FRotator value)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		return $"(P:{value.Pitch:F2}, Y:{value.Yaw:F2}, R:{value.Roll:F2})";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateBudClimbingCorrect.TsAnimNotifyStateBudClimbingCorrect_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateBudClimbingCorrect()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateBudClimbingCorrect(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateBudClimbingCorrect(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyBegin(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTick_Implementation(__K2_NotifyTick_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTick_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTick_FunctionParams)__Params).Animation);
		((__K2_NotifyTick_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyTick(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTick_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyEnd(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName());
	}
}
