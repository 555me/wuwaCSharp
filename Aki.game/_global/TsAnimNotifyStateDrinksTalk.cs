using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Sequence.Seq_BP.BPGobletLiquid;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateDrinksTalk.TsAnimNotifyStateDrinksTalk_C")]
public class TsAnimNotifyStateDrinksTalk : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	protected Vector ActorLocation = Vector.Create();

	protected Rotator ActorRotation = Rotator.Create();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateDrinksTalk.TsAnimNotifyStateDrinksTalk_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_bIsTick;

	private static int __PropertyOffset_bUseSocketPosition;

	private static int __PropertyOffset_AttachTimeLength;

	private static int __PropertyOffset_ActorTag;

	private static int __PropertyOffset_AttachSocketName;

	private static int __PropertyOffset_bIsPlayAnimSeq;

	private static int __PropertyOffset_BatchSocketName;

	private static int __PropertyOffset_AnimSeq;

	private static int __PropertyOffset_HighCurve;

	private FKuroCurveFloat? _HighCurve;

	private static int __PropertyOffset_MPCObject;

	private static int __PropertyOffset_IsAttach;

	private static int __PropertyOffset_CupActor;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool bIsTick
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bIsTick);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bIsTick) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool bUseSocketPosition
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUseSocketPosition);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUseSocketPosition) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float AttachTimeLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachTimeLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachTimeLength) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName ActorTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActorTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActorTag), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName AttachSocketName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachSocketName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachSocketName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool bIsPlayAnimSeq
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bIsPlayAnimSeq);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bIsPlayAnimSeq) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName BatchSocketName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BatchSocketName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BatchSocketName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UAnimSequence? AnimSeq
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimSequence>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimSeq));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimSeq), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FKuroCurveFloat HighCurve
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _HighCurve;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_HighCurve, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_HighCurve = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_HighCurve, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UMaterialParameterCollection? MPCObject
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPCObject));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPCObject), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsAttach
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAttach);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAttach) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe BP_Prop_GobletLiquid_C? CupActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_Prop_GobletLiquid_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CupActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CupActor), (IUnrealUObject)(object)value);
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateDrinksTalk) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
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
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		IsAttach = false;
		CupActor = UKuroCollectActorComponent.GetActorWithTag(ActorTag, (ECollectActorType)0) as BP_Prop_GobletLiquid_C;
		if (CupActor == null)
		{
			return false;
		}
		ActorLocation = Vector.Create();
		ActorRotation = Rotator.Create();
		Vector actorLocation = ActorLocation;
		FVectorDouble val = ((AActor)CupActor).D_K2_GetActorLocation();
		actorLocation.FromUeVector(ref val);
		Rotator actorRotation = ActorRotation;
		FRotator val2 = ((AActor)CupActor).K2_GetActorRotation();
		actorRotation.FromUeRotator(ref val2);
		CupActor.IsTick = bIsTick;
		CupActor.UseLiquidSocketPosition = bUseSocketPosition;
		CupActor.BatchSocketName = BatchSocketName;
		if (AnimSeq == null || !((UnrealObject)AnimSeq).IsValid() || !bUseSocketPosition || !bIsPlayAnimSeq)
		{
			return false;
		}
		CupActor.UpdateGobletLiguid();
		CupActor.Liquid.SetAnimationMode((EAnimationMode)1);
		CupActor.Liquid.PlayAnimation((UAnimationAsset)(object)AnimSeq, false);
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateDrinksTalk) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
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
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (CupActor == null || !((UnrealObject)CupActor).IsValid())
		{
			return false;
		}
		if (!IsAttach && ((UAnimNotifyState)this).CurrentTimeLength >= AttachTimeLength)
		{
			((AActor)CupActor).K2_AttachToComponent((USceneComponent)(object)meshComp, bUseSocketPosition ? FNameUtil.GetCheckDynamicFName("Root") : AttachSocketName, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, true, true);
			IsAttach = true;
		}
		FKuroCurveFloat highCurve = HighCurve;
		float value_Float = UKuroCurveLibrary.GetValue_Float(ref highCurve, ((UAnimNotifyState)this).CurrentTimeLength);
		CupActor.Water_HighProcess = value_Float;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateDrinksTalk) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		if (CupActor == null || !((UnrealObject)CupActor).IsValid())
		{
			return false;
		}
		((AActor)CupActor).K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
		FHitResult val = new FHitResult();
		((AActor)CupActor).D_K2_SetActorLocation(ActorLocation.ToUeVector(false), false, ref val, false);
		((AActor)CupActor).K2_SetActorRotation(ActorRotation.ToUeRotator(), false);
		((AActor)CupActor).SetActorHiddenInGame(false);
		CupActor.UpdateGobletLiguid();
		float playLength = animation.GetPlayLength();
		FKuroCurveFloat highCurve = HighCurve;
		float value_Float = UKuroCurveLibrary.GetValue_Float(ref highCurve, playLength);
		CupActor.Water_HighProcess = value_Float;
		FIntVector worldOriginLocation = UGameplayStatics.GetWorldOriginLocation((UObject)(object)CupActor.Liquid);
		FVectorDouble val2 = UKismetMathLibrary.Conv_VectorToVectorDouble(UKismetMathLibrary.Conv_IntVectorToVector(ref worldOriginLocation));
		FVector val3 = UKismetMathLibrary.Conv_VectorDoubleToVector(UKismetMathLibrary.D_Subtract_VectorVector(((USceneComponent)CupActor.Liquid).D_K2_GetComponentLocation(), val2));
		USkeletalMeshComponent? liquid = CupActor.Liquid;
		UMaterialParameterCollection? mPCObject = MPCObject;
		FName value = FNameUtil.GetDynamicFName("WaterCenterPosition").Value;
		FLinearColor val4 = UKismetMathLibrary.Conv_VectorToLinearColor(val3);
		UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)liquid, mPCObject, value, ref val4);
		USkeletalMeshComponent? liquid2 = CupActor.Liquid;
		if (liquid2 != null)
		{
			liquid2.Stop();
		}
		USkeletalMeshComponent? liquid3 = CupActor.Liquid;
		if (liquid3 != null)
		{
			liquid3.SetAnimation((UAnimationAsset)null);
		}
		CupActor.IsTick = false;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateDrinksTalk) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "春节活动饮料对话状态";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateDrinksTalk.TsAnimNotifyStateDrinksTalk_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateDrinksTalk()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateDrinksTalk(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateDrinksTalk(nint NativeObjectPtr)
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
