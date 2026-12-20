using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateJumpLandDetect.TsAnimNotifyStateJumpLandDetect_C")]
public class TsAnimNotifyStateJumpLandDetect : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private bool TsInited;

	private Vector TmpVector = Vector.Create();

	private Vector TmpVector2 = Vector.Create();

	private Rotator TmpRotator = Rotator.Create();

	private Transform OwnerTransform = Transform.Create();

	private Dictionary<int, JumpLandDetectParams> ParamsMap = new Dictionary<int, JumpLandDetectParams>();

	private readonly FLinearColor TraceColorRed = new FLinearColor(1f, 0f, 0f, 1f);

	private readonly FLinearColor TraceColorGreen = new FLinearColor(0f, 1f, 0f, 1f);

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateJumpLandDetect.TsAnimNotifyStateJumpLandDetect_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MaxHeightOffset;

	private static int __PropertyOffset_OnlyDown;

	private static int __PropertyOffset_IgnoreActorTag;

	private static int __PropertyOffset_DebugDraw;

	private static int __PropertyOffset_EndPointHeight;

	private static int __PropertyOffset_EnableGoThrough;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxHeightOffset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxHeightOffset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxHeightOffset) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool OnlyDown
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnlyDown);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnlyDown) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName IgnoreActorTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreActorTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreActorTag), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DebugDraw
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float EndPointHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndPointHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndPointHeight) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableGoThrough
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableGoThrough);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableGoThrough) = value;
		}
	}

	private void Init()
	{
		if (!TsInited || ParamsMap == null)
		{
			TsInited = true;
			TmpVector = Vector.Create();
			TmpVector2 = Vector.Create();
			TmpRotator = Rotator.Create();
			OwnerTransform = Transform.Create();
			ParamsMap = new Dictionary<int, JumpLandDetectParams>();
		}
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateJumpLandDetect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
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
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter tsBaseCharacter))
		{
			return false;
		}
		Init();
		int entityIdNoBlueprint = tsBaseCharacter.GetEntityIdNoBlueprint();
		if (!ParamsMap.TryGetValue(entityIdNoBlueprint, out JumpLandDetectParams value))
		{
			value = new JumpLandDetectParams();
			ParamsMap[entityIdNoBlueprint] = value;
		}
		value.Entity = tsBaseCharacter.GetEntityNoBlueprint();
		Entity? entity = value.Entity;
		CharacterMoveComponent characterMoveComponent = ((entity != null) ? entity.GetComponent<CharacterMoveComponent>() : null);
		if (EnableGoThrough && characterMoveComponent != null && characterMoveComponent.IsKuroPlanarPhysWalkingEnable)
		{
			characterMoveComponent.CharacterMovement.GoThroughLower = true;
			characterMoveComponent.CharacterMovement.GoThroughPriority = 0;
			value.SetGoThrough = true;
		}
		else
		{
			value.SetGoThrough = false;
		}
		Vector val = Vector.Create();
		Vector val2 = Vector.Create();
		Vector val3 = Vector.Create();
		Vector val4 = Vector.Create();
		UAnimInstance animInstance = meshComp.GetAnimInstance();
		Transform ownerTransform = OwnerTransform;
		FTransformDouble val5 = ((AActor)tsBaseCharacter).D_GetTransform();
		ownerTransform.FromUeTransform(ref val5);
		GetCurveLocation(animInstance, 0f, TmpVector);
		GetCurveRotator(animInstance, 0f, TmpRotator);
		GetCurveLocation(animInstance, totalDuration, TmpVector2);
		MathUtils.Instance.InverseTransformPositionNoScale(TmpVector, TmpRotator, TmpVector2, TmpVector2);
		Vector tmpVector = TmpVector2;
		tmpVector.Z -= (double)EndPointHeight;
		OwnerTransform.TransformPosition(TmpVector2, TmpVector2);
		Vector val6 = Vector.Create();
		OwnerTransform.GetRotation().RotateVector(Vector.UpVectorProxy, val6);
		val6.Multiply((double)MaxHeightOffset, val2);
		float scaledCapsuleRadius = ((ACharacter)tsBaseCharacter).CapsuleComponent.GetScaledCapsuleRadius();
		val6.MultiplyEqual((double)(((ACharacter)tsBaseCharacter).CapsuleComponent.GetScaledCapsuleHalfHeight() - scaledCapsuleRadius));
		TmpVector2.Subtraction(val6, val);
		if (OnlyDown)
		{
			val3.DeepCopy(val);
		}
		else
		{
			val.Addition(val2, val3);
		}
		val.Subtraction(val2, val4);
		TArray<FHitResult> val7 = new TArray<FHitResult>();
		TArray<AActor> val8 = new TArray<AActor>();
		UKismetSystemLibrary.D_SphereTraceMulti((UObject)(object)tsBaseCharacter, val3.ToUeVector(false), val4.ToUeVector(false), scaledCapsuleRadius, KuroTraceTypeQuery.IkGround, false, ref val8, (EDrawDebugTrace)(DebugDraw ? 2 : 0), ref val7, true, (Nullable)TraceColorRed, (Nullable)TraceColorGreen, 5f);
		int num = val7.Num();
		value.TotalTime = 0f;
		value.NowTime = 0f;
		for (int i = 0; i < num; i++)
		{
			FHitResult val9 = val7.Get(i);
			if (val9.bBlockingHit)
			{
				AActor val10 = TWeakObjectPtr<AActor>.op_Implicit(val9.Actor);
				FName ignoreActorTag = IgnoreActorTag;
				if (!UKuroCollisionLibrary.ActorHasTag(val10, ref ignoreActorTag, val9.Item) && ((ACharacter)tsBaseCharacter).CharacterMovement.IsWalkable(ref val9))
				{
					Vector.Create((IVector)(object)val9.Location).Subtraction(val, value.HeightOffset);
					value.TotalTime = totalDuration;
					return true;
				}
				return false;
			}
		}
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateJumpLandDetect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter tsBaseCharacter))
		{
			return false;
		}
		int entityIdNoBlueprint = tsBaseCharacter.GetEntityIdNoBlueprint();
		if (!ParamsMap.TryGetValue(entityIdNoBlueprint, out JumpLandDetectParams value))
		{
			return false;
		}
		ParamsMap.Remove(entityIdNoBlueprint);
		if (value.SetGoThrough)
		{
			((ACharacter)tsBaseCharacter).CharacterMovement.GoThroughLower = false;
			Entity? entity = value.Entity;
			if (entity != null)
			{
				entity.GetComponent<BaseMoveComponent>()?.ResetHitPriorityAndGoThrough();
			}
		}
		Entity? entity2 = value.Entity;
		CharacterUnifiedStateComponent characterUnifiedStateComponent = ((entity2 != null) ? entity2.GetComponent<CharacterUnifiedStateComponent>() : null);
		if (characterUnifiedStateComponent == null)
		{
			Log.Instance.Error((ELogModule)86, (ELogAuthor)6, "JumpLandDetect No Unified", new ReadOnlySpan<(string, object)>(("Actor", (object)tsBaseCharacter)));
			return false;
		}
		if (value.NowTime <= value.TotalTime && characterUnifiedStateComponent.PositionState == ECharPositionState.Air && value.TotalTime > 0f)
		{
			float offsetRate = (value.TotalTime - value.NowTime) / value.TotalTime;
			Move(animation, value, offsetRate);
		}
		if ((double)((UAnimNotifyState)this).CurrentTimeLength >= (double)value.TotalTime - 0.0001 && EndPointHeight <= 0f)
		{
			TrySetMovementMode(tsBaseCharacter);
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateJumpLandDetect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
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
		int entityIdNoBlueprint = tsBaseCharacter.GetEntityIdNoBlueprint();
		if (!ParamsMap.TryGetValue(entityIdNoBlueprint, out JumpLandDetectParams value))
		{
			return false;
		}
		if (value.Entity.GetComponent<CharacterUnifiedStateComponent>().PositionState == ECharPositionState.Ground)
		{
			value.TotalTime -= frameDeltaTime;
		}
		else if (value.NowTime <= value.TotalTime && value.TotalTime > 0f)
		{
			float offsetRate = Math.Min(value.TotalTime - value.NowTime, frameDeltaTime) / value.TotalTime;
			Move(animation, value, offsetRate);
			value.NowTime += frameDeltaTime;
		}
		return true;
	}

	private void Move(UAnimSequenceBase animation, JumpLandDetectParams @params, float offsetRate)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		BaseSkillComponent component = @params.Entity.GetComponent<BaseSkillComponent>();
		if (component == null || !component.IsSkillMontageInvalid(((UnrealUObject)animation).GetName()))
		{
			CharacterActorComponent component2 = @params.Entity.GetComponent<CharacterActorComponent>();
			@params.HeightOffset.Multiply((double)offsetRate, TmpVector);
			if (TmpVector.ContainsNaN())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("HeightOffset", @params.HeightOffset);
				buffer[1] = ("offsetRate", offsetRate);
				instance.Error((ELogModule)85, (ELogAuthor)6, "Move NaN", (ReadOnlySpan<(string, object)>)buffer);
			}
			component2.AddActorWorldOffset(TmpVector.ToUeVector(false), "TsAnimNotifyStateJumpLandDetect");
		}
	}

	private void GetCurveLocation(UAnimInstance mainAnim, float deltaSeconds, Vector @out)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		@out.X = mainAnim.GetMainAnimsCurveValueWithDelta(CharacterNameDefines.Instance.ROOT_Y, deltaSeconds, false, false);
		@out.Y = 0f - mainAnim.GetMainAnimsCurveValueWithDelta(CharacterNameDefines.Instance.ROOT_X, deltaSeconds, false, false);
		@out.Z = mainAnim.GetMainAnimsCurveValueWithDelta(CharacterNameDefines.Instance.ROOT_Z, deltaSeconds, false, false);
	}

	private void GetCurveRotator(UAnimInstance mainAnim, float deltaSeconds, Rotator @out)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		@out.Pitch = 0f;
		@out.Yaw = mainAnim.GetMainAnimsCurveValueWithDelta(CharacterNameDefines.Instance.ROOT_LOOK, deltaSeconds, false, false);
		@out.Roll = 0f;
	}

	private void TrySetMovementMode(TsBaseCharacter owner)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
		Entity obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		CharacterDriveVehicleComponent obj2 = ((obj != null) ? obj.GetComponent<CharacterDriveVehicleComponent>() : null);
		if (obj2 == null || !obj2.IsOnVehicle)
		{
			owner.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)1,
				CustomMode = 0,
				Context = "[TsAnimNotifyStateJumpLandDetect.K2_NotifyEnd]"
			});
		}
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateJumpLandDetect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "跳跃检测着陆";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateJumpLandDetect.TsAnimNotifyStateJumpLandDetect_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateJumpLandDetect()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateJumpLandDetect(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateJumpLandDetect(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTick_Implementation(__K2_NotifyTick_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTick_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTick_FunctionParams)__Params).Animation);
		((__K2_NotifyTick_FunctionParams)__Params).__Result = K2_NotifyTick_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTick_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
