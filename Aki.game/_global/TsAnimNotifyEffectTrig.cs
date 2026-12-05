using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.AnimNotifyInteraction.BP;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyEffectTrig.TsAnimNotifyEffectTrig_C")]
public class TsAnimNotifyEffectTrig : TsAnimNotifyBase, IUnrealUObject, IUnrealObject
{
	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVectorDouble = Vector.Create();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyEffectTrig.TsAnimNotifyEffectTrig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_AteIndex;

	private static int __PropertyOffset_攻击类型;

	private static int __PropertyOffset_攻击半径;

	private static int __PropertyOffset_攻击强度;

	private static int __PropertyOffset_持续时间;

	private static int __PropertyOffset_纹理高度;

	private static int __PropertyOffset_特效节点Location;

	private static int __PropertyOffset_AteMPC;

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
	public unsafe float 持续时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_持续时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_持续时间) = value;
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

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_Notify(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		if (!(((UActorComponent)meshComp).GetOwner() is ACharacter))
		{
			Log.Instance.Warn((ELogModule)77, (ELogAuthor)104, "TsAnimNotifyEffectTrig Owner非Character", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (AteMPC == null)
		{
			Log.Instance.Warn((ELogModule)77, (ELogAuthor)104, "TsAnimNotifyEffectTrig 未配置 MPC", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!EffectTriggerMaterialParameterRegistry.IsValidActionAndIndex(攻击类型, AteIndex))
		{
			Log.Instance.Warn((ELogModule)77, (ELogAuthor)104, $"TsAnimNotifyEffectTrig 攻击类型或AteIndex无效 攻击类型={攻击类型} AteIndex={AteIndex}", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, AteMPC, EffectTriggerMaterialParameterRegistry.GetTriggerParameterName(攻击类型, AteIndex), UGameplayStatics.GetRealTimeSeconds((UObject)(object)GlobalData.World));
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, AteMPC, EffectTriggerMaterialParameterRegistry.GetDurationParameterName(攻击类型, AteIndex), 持续时间);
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
	public override string GetNotifyName()
	{
		return "触发特效";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyEffectTrig.TsAnimNotifyEffectTrig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyEffectTrig()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyEffectTrig(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyEffectTrig(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = ((UKuroAnimNotify)this).K2_Notify(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotify)this).GetNotifyName());
	}
}
