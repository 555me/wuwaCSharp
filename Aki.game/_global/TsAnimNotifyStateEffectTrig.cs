using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.AnimNotifyInteraction.BP;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateEffectTrig.TsAnimNotifyStateEffectTrig_C")]
public class TsAnimNotifyStateEffectTrig : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVectorDouble = Vector.Create();

	private float NotifyTotalDuration;

	private float ElapsedTime;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateEffectTrig.TsAnimNotifyStateEffectTrig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_AteIndex;

	private static int __PropertyOffset_攻击类型;

	private static int __PropertyOffset_攻击半径;

	private static int __PropertyOffset_攻击强度;

	private static int __PropertyOffset_纹理高度;

	private static int __PropertyOffset_特效节点Location;

	private static int __PropertyOffset_AteMPC;

	private static int __PropertyOffset_CurveFloat;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int AteIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AteIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AteIndex) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EEffectAction 攻击类型
	{
		get
		{
			return *(EEffectAction*)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击类型);
		}
		set
		{
			*(EEffectAction*)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击类型) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 攻击半径
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击半径);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击半径) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 攻击强度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击强度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_攻击强度) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 纹理高度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_纹理高度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_纹理高度) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector 特效节点Location
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_特效节点Location));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_特效节点Location), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UMaterialParameterCollection? AteMPC
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AteMPC));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AteMPC), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UCurveFloat? CurveFloat
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CurveFloat));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CurveFloat), (IUnrealUObject)(object)value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		NotifyTotalDuration = totalDuration;
		ElapsedTime = 0f;
		if (!(((UActorComponent)meshComp).GetOwner() is ACharacter))
		{
			Log.Instance.Warn((ELogModule)79, (ELogAuthor)104, "TsAnimNotifyEffectTrig Owner非Character", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (AteMPC == null)
		{
			Log.Instance.Warn((ELogModule)79, (ELogAuthor)104, "TsAnimNotifyEffectTrig 未配置 MPC", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!EffectTriggerMaterialParameterRegistry.IsValidActionAndIndex(攻击类型, AteIndex))
		{
			Log.Instance.Warn((ELogModule)79, (ELogAuthor)104, $"TsAnimNotifyEffectTrig 攻击类型或AteIndex无效 攻击类型={攻击类型} AteIndex={AteIndex}", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, AteMPC, EffectTriggerMaterialParameterRegistry.GetTriggerParameterName(攻击类型, AteIndex), UGameplayStatics.GetRealTimeSeconds((UObject)(object)GlobalData.World));
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, AteMPC, EffectTriggerMaterialParameterRegistry.GetDurationParameterName(攻击类型, AteIndex), totalDuration);
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, AteMPC, EffectTriggerMaterialParameterRegistry.GetAttackRadiusParameterName(攻击类型, AteIndex), 攻击半径);
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, AteMPC, EffectTriggerMaterialParameterRegistry.GetAttackMagnitudeParameterName(攻击类型, AteIndex), 攻击强度);
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, AteMPC, EffectTriggerMaterialParameterRegistry.GetTextureHeightParameterName(攻击类型, AteIndex), 纹理高度);
		Vector tempVectorDouble = TempVectorDouble;
		FVector val = 特效节点Location;
		tempVectorDouble.FromUeVector(ref val);
		FTransformDouble val2 = ((USceneComponent)meshComp).D_K2_GetComponentToWorld();
		Vector tempVector = TempVector;
		FVectorDouble val3 = TempVectorDouble.ToUeVector(false);
		FVectorDouble val4 = val2.TransformPosition(ref val3);
		tempVector.FromUeVector(ref val4);
		UWorld? world = GlobalData.World;
		UMaterialParameterCollection? ateMPC = AteMPC;
		FName actorLocationParameterName = EffectTriggerMaterialParameterRegistry.GetActorLocationParameterName(攻击类型, AteIndex);
		FLinearColor val5 = UKismetMathLibrary.Conv_VectorDoubleToLinearColor(TempVector.ToUeVector(false));
		UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world, ateMPC, actorLocationParameterName, ref val5);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyTick(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (AteMPC == null || CurveFloat == null)
		{
			return false;
		}
		ElapsedTime += frameDeltaTime;
		float num = ((NotifyTotalDuration > 0f) ? Math.Min(ElapsedTime / NotifyTotalDuration, 1f) : 0f);
		float floatValue = CurveFloat.GetFloatValue(num);
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, AteMPC, EffectTriggerMaterialParameterRegistry.GetCurveFloatParameterName(攻击类型, AteIndex), floatValue);
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, AteMPC, EffectTriggerMaterialParameterRegistry.GetElapsedTimeParameterName(攻击类型, AteIndex), ElapsedTime);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		ElapsedTime = 0f;
		NotifyTotalDuration = 0f;
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override string GetNotifyName()
	{
		return "触发特效ANS";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateEffectTrig.TsAnimNotifyStateEffectTrig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateEffectTrig()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateEffectTrig(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateEffectTrig(nint NativeObjectPtr)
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
