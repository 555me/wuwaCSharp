using System;
using System.Collections.Generic;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateAddMoveByInputDirect.TsAnimNotifyStateAddMoveByInputDirect_C")]
public class TsAnimNotifyStateAddMoveByInputDirect : TsAnimNotifyStateBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private static Dictionary<int, AddMoveParams> paramMap;

	private float Acceleration;

	private float Deceleration;

	private float TotalTime;

	private Vector? TmpVector;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateAddMoveByInputDirect.TsAnimNotifyStateAddMoveByInputDirect_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MaxSpeed;

	private static int __PropertyOffset_AccelerationTime;

	private static int __PropertyOffset_DecelerationTime;

	private static int __PropertyOffset_SpeedCurve;

	private static int __PropertyOffset_Distance;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float AccelerationTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AccelerationTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AccelerationTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float DecelerationTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DecelerationTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DecelerationTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UCurveFloat? SpeedCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SpeedCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SpeedCurve), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Distance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance) = value;
		}
	}

	static TsAnimNotifyStateAddMoveByInputDirect()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		paramMap = new Dictionary<int, AddMoveParams>();
	}

	public static void ResetStaticDefaultValue()
	{
		paramMap = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateAddMoveByInputDirect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter))
		{
			return false;
		}
		if (TmpVector == null)
		{
			TmpVector = Vector.Create();
		}
		AddMoveParams addMoveParams = new AddMoveParams();
		Entity entity = ((EntityComponent)(owner as TsBaseCharacter).CharacterActorComponent).Entity;
		addMoveParams.CharSkillComp = entity.GetComponent<CharacterSkillComponent>();
		addMoveParams.MoveComp = entity.GetComponent<BaseMoveComponent>();
		addMoveParams.CharActorComp = (owner as TsBaseCharacter).CharacterActorComponent;
		paramMap.Add((owner as TsBaseCharacter).EntityId, addMoveParams);
		TotalTime = totalDuration;
		if (AccelerationTime + DecelerationTime > totalDuration)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity2 = ((EntityComponent)(owner as TsBaseCharacter).CharacterActorComponent).Entity;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("加速时间", AccelerationTime);
			buffer[1] = ("减速时间", DecelerationTime);
			buffer[2] = ("总时长", TotalTime);
			buffer[3] = ("动画", animation);
			instance.Error(CombatLog.EDebugModule.Skill, entity2, "加速时间+减速时间大于帧事件总时长", buffer);
			return false;
		}
		if (AccelerationTime > 0f)
		{
			Acceleration = MaxSpeed / AccelerationTime;
		}
		if (DecelerationTime > 0f)
		{
			Deceleration = MaxSpeed / DecelerationTime;
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyTick(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateAddMoveByInputDirect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyTick_Implementation(meshComp, animation, frameDeltaTime);
		}
		__K2_NotifyTick_FunctionParams* ptr = (__K2_NotifyTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyTick_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).FrameDeltaTime = frameDeltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyTick_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyTick_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter tsBaseCharacter))
		{
			return false;
		}
		if (!paramMap.TryGetValue(tsBaseCharacter.EntityId, out AddMoveParams value))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, ((EntityComponent)tsBaseCharacter.CharacterActorComponent).Entity, "没有找到对应的AddMoveParams", ("EntityId", (object)tsBaseCharacter.EntityId));
			return false;
		}
		Vector inputDirectProxy = tsBaseCharacter.CharacterActorComponent.InputDirectProxy;
		if (!inputDirectProxy.IsNearlyZero(9.999999747378752E-05))
		{
			value.InputDirectCache.DeepCopy(inputDirectProxy);
		}
		Vector offset = GetOffset(inputDirectProxy, frameDeltaTime, value);
		value.MoveComp?.MoveCharacter(offset, frameDeltaTime, "TsAnimNotifyStateAddMoveByInputDirect");
		value.NowTime += frameDeltaTime;
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateAddMoveByInputDirect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComp, animation);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter))
		{
			return false;
		}
		paramMap.Remove((owner as TsBaseCharacter).EntityId);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateAddMoveByInputDirect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "输入向量叠加位移";
	}

	private Vector GetOffset(Vector inputDirect, float frameDeltaTime, AddMoveParams param)
	{
		if (SpeedCurve != null)
		{
			if (IsDecelerating(inputDirect, param))
			{
				if (DecelerationTime <= 0f)
				{
					SetCurrentSpeedFromCurve(param, 0f);
				}
				else if (AccelerationTime <= 0f)
				{
					param.AccumulativeSpeedUpTime -= frameDeltaTime;
					param.AccumulativeSpeedUpTime = Math.Max(param.AccumulativeSpeedUpTime, 0f);
					float floatValue = SpeedCurve.GetFloatValue(param.AccumulativeSpeedUpTime / DecelerationTime);
					SetCurrentSpeedFromCurve(param, floatValue);
				}
				else
				{
					param.AccumulativeSpeedUpTime -= frameDeltaTime * (AccelerationTime / DecelerationTime);
					param.AccumulativeSpeedUpTime = Math.Max(param.AccumulativeSpeedUpTime, 0f);
					float floatValue2 = SpeedCurve.GetFloatValue(param.AccumulativeSpeedUpTime / AccelerationTime);
					SetCurrentSpeedFromCurve(param, floatValue2);
				}
			}
			else if (AccelerationTime <= 0f)
			{
				SetCurrentSpeedFromCurve(param, 1f);
				param.AccumulativeSpeedUpTime = DecelerationTime;
			}
			else
			{
				param.AccumulativeSpeedUpTime += frameDeltaTime;
				param.AccumulativeSpeedUpTime = Math.Min(param.AccumulativeSpeedUpTime, AccelerationTime);
				float floatValue3 = SpeedCurve.GetFloatValue(param.AccumulativeSpeedUpTime / AccelerationTime);
				SetCurrentSpeedFromCurve(param, floatValue3);
			}
		}
		else if (IsDecelerating(inputDirect, param))
		{
			if (Deceleration != 0f)
			{
				param.CurrentSpeed -= Deceleration * frameDeltaTime;
				param.CurrentSpeed = Math.Max(param.CurrentSpeed, 0f);
			}
			else
			{
				param.CurrentSpeed = 0f;
			}
		}
		else if (Acceleration != 0f)
		{
			param.CurrentSpeed += Acceleration * frameDeltaTime;
			param.CurrentSpeed = Math.Min(param.CurrentSpeed, MaxSpeed);
		}
		else
		{
			param.CurrentSpeed = MaxSpeed;
		}
		TmpVector.DeepCopy(param.InputDirectCache);
		TmpVector.Normalize(9.99999993922529E-09);
		TmpVector.MultiplyEqual((double)(param.CurrentSpeed * frameDeltaTime));
		return TmpVector;
	}

	private bool IsDecelerating(Vector inputDirect, AddMoveParams param)
	{
		EntityHandle entityHandle = param.CharSkillComp?.GetSkillTargetForAns();
		if (Distance > 0f && entityHandle != null)
		{
			Vector actorLocationProxy = param.CharActorComp.ActorLocationProxy;
			Vector targetPosition = GetTargetPosition(param, entityHandle);
			if (Vector.Dist2D(actorLocationProxy, targetPosition) < (double)Distance)
			{
				return true;
			}
		}
		if (!inputDirect.IsNearlyZero(9.999999747378752E-05))
		{
			return param.NowTime > TotalTime - DecelerationTime;
		}
		return true;
	}

	private void SetCurrentSpeedFromCurve(AddMoveParams param, float nextSpeedRate)
	{
		float num = MaxSpeed * nextSpeedRate;
		if (num <= 0f)
		{
			param.CurrentSpeed = 0f;
		}
		else
		{
			param.CurrentSpeed = num;
		}
	}

	private Vector GetTargetPosition(AddMoveParams param, EntityHandle target)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		string skillTargetSocket = param.CharSkillComp.SkillTargetSocket;
		CharacterActorComponent component = ((Entity)target.Entity).GetComponent<CharacterActorComponent>();
		if (!string.IsNullOrEmpty(skillTargetSocket) && component != null)
		{
			FVectorDouble val = ((USceneComponent)((ACharacter)component.Actor).Mesh).D_GetSocketLocation(FNameUtil.GetDynamicFName(skillTargetSocket).Value);
			TmpVector.DeepCopy(ref val);
		}
		else
		{
			BaseActorComponent component2 = ((Entity)target.Entity).GetComponent<BaseActorComponent>();
			TmpVector.DeepCopy(component2.ActorLocationProxy);
		}
		return TmpVector;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateAddMoveByInputDirect.TsAnimNotifyStateAddMoveByInputDirect_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateAddMoveByInputDirect()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateAddMoveByInputDirect(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateAddMoveByInputDirect(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTick_Implementation(__K2_NotifyTick_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTick_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTick_FunctionParams)__Params).Animation);
		((__K2_NotifyTick_FunctionParams)__Params).__Result = K2_NotifyTick_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTick_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
