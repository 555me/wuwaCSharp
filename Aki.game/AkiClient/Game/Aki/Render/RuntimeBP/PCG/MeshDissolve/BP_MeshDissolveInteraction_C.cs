using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.PCG.MeshDissolve;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/PCG/MeshDissolve/BP_MeshDissolveInteraction.BP_MeshDissolveInteraction_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_MeshDissolveInteraction_C : AKuroBPActor, IUnrealUObject, IUnrealObject, IBulletHitActorInterface, IUnrealNativeInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 176)]
	protected ref struct __StartDissolve_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble HitPos;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __UpdateParams_FunctionParams
	{
		[FieldOffset(0)]
		public float dt;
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

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/PCG/MeshDissolve/BP_MeshDissolveInteraction.BP_MeshDissolveInteraction_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NS_Fx_MeshDissolve;

	internal static int __PropertyOffset_Mesh;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_DMI;

	private TArray<UMaterialInstanceDynamic>? _DMI;

	internal static int __PropertyOffset_Radius;

	internal static int __PropertyOffset_Dissolve;

	internal static int __PropertyOffset_DeltaTime;

	internal static int __PropertyOffset_BulletPosition;

	internal static int __PropertyOffset_Visbility;

	internal static int __PropertyOffset_Speed;

	internal static int __PropertyOffset_DissolveColor;

	private static nint __StartDissolve_NativeFunctionPtr;

	private static nint __Reset_NativeFunctionPtr;

	private static nint __UpdateParams_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __OnBulletHit_NativeFunctionPtr;

	public unsafe UNiagaraComponent? NS_Fx_MeshDissolve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_MeshDissolve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_MeshDissolve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? Mesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Mesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Mesh), (IUnrealUObject)(object)value);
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

	public TArray<UMaterialInstanceDynamic> DMI
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DMI ?? (_DMI = new TArray<UMaterialInstanceDynamic>(((UnrealObject)this).NativePtr + __PropertyOffset_DMI, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UMaterialInstanceDynamic>(DMI, value);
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

	public unsafe bool Dissolve
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Dissolve);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Dissolve) = value;
		}
	}

	public unsafe float DeltaTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaTime) = value;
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

	public unsafe bool Visbility
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Visbility);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Visbility) = value;
		}
	}

	public unsafe float Speed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Speed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Speed) = value;
		}
	}

	public unsafe FLinearColor DissolveColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveColor), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/PCG/MeshDissolve/BP_MeshDissolveInteraction.BP_MeshDissolveInteraction_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	int IBulletHitActorInterface.InterfaceOffset()
	{
		return __InterfaceOffset_IBulletHitActorInterface;
	}

	public BP_MeshDissolveInteraction_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_MeshDissolveInteraction_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void StartDissolve(FVectorDouble HitPos)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		__StartDissolve_FunctionParams* ptr = (__StartDissolve_FunctionParams*)(((long)stackalloc byte[191] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__StartDissolve_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->HitPos, HitPos);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __StartDissolve_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Reset()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Reset_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateParams(float dt)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__UpdateParams_FunctionParams* ptr = (__UpdateParams_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateParams_NativeFunctionPtr), (void*)ptr, 1);
		ptr->dt = dt;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateParams_NativeFunctionPtr, (void*)ptr);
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

	protected BP_MeshDissolveInteraction_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
