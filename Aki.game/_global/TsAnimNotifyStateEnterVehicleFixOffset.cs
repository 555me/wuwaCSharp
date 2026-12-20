using System;
using System.Collections.Generic;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateEnterVehicleFixOffset.TsAnimNotifyStateEnterVehicleFixOffset_C")]
public class TsAnimNotifyStateEnterVehicleFixOffset : TsAnimNotifyStateBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private const bool EnableDebugLog = false;

	private static bool IsInit;

	private static Dictionary<AActor, FixOffsetParams>? CachedMap;

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat1;

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat2;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector1;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector2;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector3;

	[StaticVariableRuleIgnore]
	private static readonly Rotator TmpRotator1;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateEnterVehicleFixOffset.TsAnimNotifyStateEnterVehicleFixOffset_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	static TsAnimNotifyStateEnterVehicleFixOffset()
	{
		IsInit = false;
		CachedMap = null;
		TmpQuat1 = Quat.Create(0.0, 0.0, 0.0, 1.0);
		TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);
		TmpVector1 = Vector.Create();
		TmpVector2 = Vector.Create();
		TmpVector3 = Vector.Create();
		TmpRotator1 = Rotator.Create();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		IsInit = false;
		CachedMap = new Dictionary<AActor, FixOffsetParams>();
	}

	public static void ResetStaticDefaultValue()
	{
		IsInit = false;
		CachedMap = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyBegin(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, float totalDuration)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
		if (!(val is TsBaseCharacter))
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = (val as TsBaseCharacter).CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			return false;
		}
		Entity entity = ((EntityComponent)characterActorComponent).Entity;
		CommonNpcPerformComponent.EEnterVehicleDirection? enterVehicleDirection = NpcVehicleRiderController.Instance.GetEnterVehicleDirection(((ObjectBase)entity).Id);
		if (!enterVehicleDirection.HasValue)
		{
			return false;
		}
		CommonNpcPerformComponent.EnterVehiclePerformMontage enterVehiclePerformMontage = entity.GetComponent<CommonNpcPerformComponent>()?.EnterVehiclePerformMap.GetValueOrDefault(enterVehicleDirection.Value);
		if (enterVehiclePerformMontage == null)
		{
			return false;
		}
		CharacterDriveVehicleComponent component = entity.GetComponent<CharacterDriveVehicleComponent>();
		object obj;
		if (component == null)
		{
			obj = null;
		}
		else
		{
			Entity? vehicleEntity = component.VehicleEntity;
			obj = ((vehicleEntity != null) ? vehicleEntity.GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent2 = (CharacterActorComponent)obj;
		if (characterActorComponent2 == null || !((EntityComponent)characterActorComponent2).Valid)
		{
			return false;
		}
		Initialize();
		Quat actorQuatProxy = characterActorComponent2.ActorQuatProxy;
		Vector tmpVector = TmpVector2;
		FVectorDouble socketLocation = characterActorComponent2.GetSocketLocation(CharacterNameDefines.Instance.ROOT);
		tmpVector.FromUeVector(ref socketLocation);
		Vector tmpVector2 = TmpVector1;
		actorQuatProxy.RotateVector(enterVehiclePerformMontage.Offset, tmpVector2);
		tmpVector2.AdditionEqual(tmpVector);
		Quat val2 = enterVehiclePerformMontage.IdealRotationOffset.Quaternion(TmpQuat1);
		Quat tmpQuat = TmpQuat2;
		actorQuatProxy.Multiply(val2, tmpQuat);
		FixOffsetParams fixOffsetParams = new FixOffsetParams();
		fixOffsetParams.TotalDuration = totalDuration;
		float currentTimeLength = ((UAnimNotifyState)this).GetCurrentTimeLength();
		EnterVehicleStartTransform enterVehicleStartTransform = NpcVehicleRiderController.Instance.GetEnterVehicleStartTransform(((ObjectBase)entity).Id);
		Vector tmpVector3 = TmpVector3;
		if (enterVehicleStartTransform != null)
		{
			tmpVector3.DeepCopy(enterVehicleStartTransform.RootPos);
		}
		else
		{
			socketLocation = characterActorComponent.GetSocketLocation(CharacterNameDefines.Instance.ROOT);
			tmpVector3.FromUeVector(ref socketLocation);
		}
		tmpVector2.Subtraction(tmpVector3, fixOffsetParams.DeltaPos);
		float yaw = tmpQuat.Rotator(TmpRotator1).Yaw;
		float num = enterVehicleStartTransform?.Yaw ?? characterActorComponent.ActorRotationProxy.Yaw;
		fixOffsetParams.DeltaYaw = MathUtils.Instance.WrapAngle(yaw - num);
		UAnimInstance val3 = entity.GetComponent<CharacterAnimationComponent>()?.MainAnimInstance;
		if (val3 != null)
		{
			float endDelta = totalDuration - currentTimeLength;
			InitChannel(fixOffsetParams.ChX, val3, CharacterNameDefines.Instance.ROOT_X, endDelta, (float)fixOffsetParams.DeltaPos.X);
			InitChannel(fixOffsetParams.ChY, val3, CharacterNameDefines.Instance.ROOT_Y, endDelta, (float)fixOffsetParams.DeltaPos.Y);
			InitChannel(fixOffsetParams.ChZ, val3, CharacterNameDefines.Instance.ROOT_Z, endDelta, (float)fixOffsetParams.DeltaPos.Z);
			InitChannel(fixOffsetParams.ChLook, val3, CharacterNameDefines.Instance.ROOT_LOOK, endDelta, fixOffsetParams.DeltaYaw);
		}
		CachedMap.Add(val, fixOffsetParams);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray8<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)entity).Id);
		buffer[1] = ("Direction", enterVehicleDirection);
		buffer[2] = ("TotalDuration", FmtNum(totalDuration));
		buffer[3] = ("载具Pos", FmtVec(tmpVector));
		buffer[4] = ("载具Rot", FmtRot(characterActorComponent2.ActorRotationProxy));
		buffer[5] = ("配置Offset", FmtVec(enterVehiclePerformMontage.Offset));
		buffer[6] = ("配置IdealRot", FmtRot(enterVehiclePerformMontage.IdealRotationOffset));
		buffer[7] = ("理想起点Pos", FmtVec(tmpVector2));
		instance.Info((ELogModule)189, (ELogAuthor)58, "[EnterVehicleFixOffset] Begin", (ReadOnlySpan<(string, object)>)buffer);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray13<(string, object)> buffer2 = default;
		buffer2[0] = ("EntityId", ((ObjectBase)entity).Id);
		buffer2[1] = ("运行时Pos", FmtVec(characterActorComponent.ActorLocationProxy));
		buffer2[2] = ("基线RootPos", FmtVec(tmpVector3));
		buffer2[3] = ("用缓存", (enterVehicleStartTransform != null) ? 1 : 0);
		buffer2[4] = ("startTime", FmtNum(currentTimeLength));
		buffer2[5] = ("载具RootPos", FmtVec(tmpVector));
		buffer2[6] = ("运行时Rot", FmtRot(characterActorComponent.ActorRotationProxy));
		buffer2[7] = ("位置偏差DeltaPos", FmtVec(fixOffsetParams.DeltaPos));
		buffer2[8] = ("旋转偏差DeltaYaw", FmtNum(fixOffsetParams.DeltaYaw));
		buffer2[9] = ("通道X.Range", FmtNum(fixOffsetParams.ChX.Range));
		buffer2[10] = ("通道Y.Range", FmtNum(fixOffsetParams.ChY.Range));
		buffer2[11] = ("通道Z.Range", FmtNum(fixOffsetParams.ChZ.Range));
		buffer2[12] = ("通道Look.Range", FmtNum(fixOffsetParams.ChLook.Range));
		instance2.Info((ELogModule)189, (ELogAuthor)58, "[EnterVehicleFixOffset] Begin", (ReadOnlySpan<(string, object)>)buffer2);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyTick(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, float frameDeltaTime)
	{
		AActor val = ((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
		if (!(val is TsBaseCharacter))
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = (val as TsBaseCharacter).CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			return false;
		}
		Dictionary<AActor, FixOffsetParams>? cachedMap = CachedMap;
		if (cachedMap == null || !cachedMap.TryGetValue(val, out FixOffsetParams value))
		{
			return false;
		}
		ApplyIncrement(characterActorComponent, value, ((UAnimNotifyState)this).GetCurrentTimeLength(), forceFull: false);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyEnd(USkeletalMeshComponent meshComp, UAnimSequenceBase animation)
	{
		AActor val = ((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
		if (!(val is TsBaseCharacter))
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = (val as TsBaseCharacter).CharacterActorComponent;
		if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
		{
			Dictionary<AActor, FixOffsetParams>? cachedMap = CachedMap;
			if (cachedMap != null && cachedMap.TryGetValue(val, out FixOffsetParams value))
			{
				ApplyIncrement(characterActorComponent, value, ((UAnimNotifyState)this).GetCurrentTimeLength(), forceFull: true);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray10<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id);
				buffer[1] = ("累加位移X", FmtNum(value.AppliedX));
				buffer[2] = ("预期偏差X", FmtNum(value.DeltaPos.X));
				buffer[3] = ("误差X", FmtNum((double)value.AppliedX - value.DeltaPos.X));
				buffer[4] = ("累加位移Y", FmtNum(value.AppliedY));
				buffer[5] = ("预期偏差Y", FmtNum(value.DeltaPos.Y));
				buffer[6] = ("误差Y", FmtNum((double)value.AppliedY - value.DeltaPos.Y));
				buffer[7] = ("累加位移Z", FmtNum(value.AppliedZ));
				buffer[8] = ("预期偏差Z", FmtNum(value.DeltaPos.Z));
				buffer[9] = ("误差Z", FmtNum((double)value.AppliedZ - value.DeltaPos.Z));
				instance.Info((ELogModule)189, (ELogAuthor)58, "[EnterVehicleFixOffset] 累加校验", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		CachedMap?.Remove(val);
		if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
		{
			NpcVehicleRiderController.Instance.ClearEnterVehicleStartTransform(((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id);
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override string GetNotifyName()
	{
		return "进入载具修正初始位置旋转偏差";
	}

	private static void InitChannel(CurveChannel channel, UAnimInstance mainAnim, FName curveName, float endDelta, float target)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		float mainAnimsCurveValueWithDelta = mainAnim.GetMainAnimsCurveValueWithDelta(curveName, 0f, false, false);
		channel.Range = mainAnim.GetMainAnimsCurveValueWithDelta(curveName, endDelta, false, false) - mainAnimsCurveValueWithDelta;
		channel.PrevValue = mainAnimsCurveValueWithDelta;
		channel.Acc = 0f;
		channel.AddRate = (MathUtils.Instance.IsNearlyZero((double)channel.Range, (double?)null) ? 0f : (target / channel.Range));
	}

	private static float StepApplied(CurveChannel channel, UAnimInstance? mainAnim, FName curveName, float target, float currentTime, float totalDuration, bool forceFull)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (forceFull)
		{
			float result = target - channel.Acc;
			channel.Acc = target;
			return result;
		}
		float num = 0f;
		if (mainAnim != null && !MathUtils.Instance.IsNearlyZero((double)channel.Range, (double?)null))
		{
			float mainAnimsCurveValueWithDelta = mainAnim.GetMainAnimsCurveValueWithDelta(curveName, 0f, false, false);
			num = channel.AddRate * (mainAnimsCurveValueWithDelta - channel.PrevValue);
			channel.PrevValue = mainAnimsCurveValueWithDelta;
		}
		else
		{
			num = ((totalDuration > 0f) ? (target * MathUtils.Instance.Clamp(currentTime / totalDuration, 0f, 1f)) : target) - channel.Acc;
		}
		channel.Acc += num;
		return num;
	}

	private static void ApplyIncrement(CharacterActorComponent actorComp, FixOffsetParams @params, float currentTime, bool forceFull)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance mainAnim = ((EntityComponent)actorComp).Entity.GetComponent<CharacterAnimationComponent>()?.MainAnimInstance;
		float num = StepApplied(@params.ChX, mainAnim, CharacterNameDefines.Instance.ROOT_X, (float)@params.DeltaPos.X, currentTime, @params.TotalDuration, forceFull);
		float num2 = StepApplied(@params.ChY, mainAnim, CharacterNameDefines.Instance.ROOT_Y, (float)@params.DeltaPos.Y, currentTime, @params.TotalDuration, forceFull);
		float num3 = StepApplied(@params.ChZ, mainAnim, CharacterNameDefines.Instance.ROOT_Z, (float)@params.DeltaPos.Z, currentTime, @params.TotalDuration, forceFull);
		float num4 = StepApplied(@params.ChLook, mainAnim, CharacterNameDefines.Instance.ROOT_LOOK, @params.DeltaYaw, currentTime, @params.TotalDuration, forceFull);
		if (!MathUtils.Instance.IsNearlyZero((double)num, (double?)null) || !MathUtils.Instance.IsNearlyZero((double)num2, (double?)null) || !MathUtils.Instance.IsNearlyZero((double)num3, (double?)null) || !MathUtils.Instance.IsNearlyZero((double)num4, (double?)null))
		{
			actorComp.SetForbidSettingLocAndRot(forbid: false, EForbidSettingLocAndRotReason.RideVehicle);
			if (!MathUtils.Instance.IsNearlyZero((double)num, (double?)null) || !MathUtils.Instance.IsNearlyZero((double)num2, (double?)null) || !MathUtils.Instance.IsNearlyZero((double)num3, (double?)null))
			{
				Vector tmpVector = TmpVector1;
				tmpVector.Set((double)num, (double)num2, (double)num3);
				actorComp.AddActorWorldOffset(tmpVector.ToUeVector(false), "TsAnimNotifyStateEnterVehicleFixOffset", sweep: false);
				@params.AppliedX += num;
				@params.AppliedY += num2;
				@params.AppliedZ += num3;
			}
			if (!MathUtils.Instance.IsNearlyZero((double)num4, (double?)null))
			{
				Rotator tmpRotator = TmpRotator1;
				tmpRotator.Set(0f, num4, 0f);
				actorComp.AddActorLocalRotation(tmpRotator.ToUeRotator(), "TsAnimNotifyStateEnterVehicleFixOffset");
			}
			actorComp.SetForbidSettingLocAndRot(forbid: true, EForbidSettingLocAndRotReason.RideVehicle);
		}
	}

	private static string FmtNum(double value)
	{
		return value.ToString("F2");
	}

	private static string FmtVec(Vector v)
	{
		return $"({v.X:F2}, {v.Y:F2}, {v.Z:F2})";
	}

	private static string FmtRot(Rotator r)
	{
		return $"(P:{r.Pitch:F2}, Y:{r.Yaw:F2}, R:{r.Roll:F2})";
	}

	private static void Initialize()
	{
		if (!IsInit)
		{
			CachedMap = new Dictionary<AActor, FixOffsetParams>();
			IsInit = true;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateEnterVehicleFixOffset.TsAnimNotifyStateEnterVehicleFixOffset_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateEnterVehicleFixOffset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateEnterVehicleFixOffset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateEnterVehicleFixOffset(nint NativeObjectPtr)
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
