using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.FluffyBallInteraction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/FluffyBallInteraction/BP_FluffyBall_Interaction.BP_FluffyBall_Interaction_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_FluffyBall_Interaction_C : AKuroBPActor, IUnrealUObject, IUnrealObject, IBulletHitActorInterface, IUnrealNativeInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __UpdateParams_FunctionParams
	{
		[FieldOffset(0)]
		public float dt;
	}

	[StructLayout(LayoutKind.Explicit, Size = 232)]
	protected ref struct __HitDetection_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble HitPos;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OnBulletHit_FunctionParams
	{
		[FieldOffset(0)]
		public int BulletEntityId;

		[FieldOffset(8)]
		public FVectorDouble HitPoint;
	}

	internal static int __InterfaceOffset_IBulletHitActorInterface;

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/FluffyBallInteraction/BP_FluffyBall_Interaction.BP_FluffyBall_Interaction_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SM_Dai_Pro_113AS;

	internal static int __PropertyOffset_Sphere;

	internal static int __PropertyOffset_NS_Fx_FluffyBall;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_Radius;

	internal static int __PropertyOffset_BulletPosition;

	internal static int __PropertyOffset_Hit;

	internal static int __PropertyOffset_DMI;

	internal static int __PropertyOffset_DMI_LOD0;

	internal static int __PropertyOffset_BaseTransform;

	internal static int __PropertyOffset_RotationDir;

	private static nint __UpdateParams_NativeFunctionPtr;

	private static nint __Reset_NativeFunctionPtr;

	private static nint __HitDetection_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __OnBulletHit_NativeFunctionPtr;

	public unsafe UStaticMeshComponent? SM_Dai_Pro_113AS
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Dai_Pro_113AS));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Dai_Pro_113AS), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USphereComponent? Sphere
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USphereComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Sphere));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Sphere), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNiagaraComponent? NS_Fx_FluffyBall
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_FluffyBall));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_FluffyBall), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float Radius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Radius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Radius) = value;
		}
	}

	public unsafe FVector BulletPosition
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletPosition));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletPosition), value);
		}
	}

	public unsafe bool Hit
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hit);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hit) = value;
		}
	}

	public unsafe UMaterialInstanceDynamic? DMI
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? DMI_LOD0
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_LOD0));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_LOD0), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FTransformDouble BaseTransform
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransformDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BaseTransform));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BaseTransform), value);
		}
	}

	public unsafe FVector RotationDir
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationDir));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationDir), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/FluffyBallInteraction/BP_FluffyBall_Interaction.BP_FluffyBall_Interaction_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	int IBulletHitActorInterface.InterfaceOffset()
	{
		return __InterfaceOffset_IBulletHitActorInterface;
	}

	public BP_FluffyBall_Interaction_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_FluffyBall_Interaction_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateParams(float dt)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__UpdateParams_FunctionParams* ptr = (__UpdateParams_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateParams_NativeFunctionPtr), (void*)ptr, 1);
		ptr->dt = dt;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateParams_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Reset()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Reset_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void HitDetection(FVectorDouble HitPos)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		__HitDetection_FunctionParams* ptr = (__HitDetection_FunctionParams*)(((long)stackalloc byte[247] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HitDetection_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->HitPos, HitPos);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HitDetection_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnBulletHit(int BulletEntityId, in FVectorDouble HitPoint)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		__OnBulletHit_FunctionParams* ptr = (__OnBulletHit_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnBulletHit_NativeFunctionPtr), (void*)ptr, 1);
		ptr->BulletEntityId = BulletEntityId;
		Unsafe.Write(&ptr->HitPoint, HitPoint);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnBulletHit_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnBulletHit_Implementation(int BulletEntityId, in FVectorDouble HitPoint)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		__OnBulletHit_FunctionParams* ptr = (__OnBulletHit_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnBulletHit_NativeFunctionPtr), (void*)ptr, 1);
		ptr->BulletEntityId = BulletEntityId;
		Unsafe.Write(&ptr->HitPoint, HitPoint);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnBulletHit_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_FluffyBall_Interaction_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
