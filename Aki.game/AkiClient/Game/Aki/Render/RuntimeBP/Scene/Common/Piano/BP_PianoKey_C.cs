using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Common.Piano;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Common/Piano/BP_PianoKey.BP_PianoKey_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_PianoKey_C : AActor, IUnrealUObject, IUnrealObject, IBulletHitActorInterface, IUnrealNativeInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 184)]
	protected ref struct __BndEvt__BP_PianoKeyBase_BoxCollision_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_FunctionParams
	{
		[FieldOffset(0)]
		public nint OverlappedComponent;

		[FieldOffset(8)]
		public nint OtherActor;

		[FieldOffset(16)]
		public nint OtherComp;

		[FieldOffset(24)]
		public int OtherBodyIndex;

		[FieldOffset(28)]
		public bool bFromSweep;

		[FieldOffset(32)]
		public byte SweepResult;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __BndEvt__BP_PianoKeyBase_BoxCollision_K2Node_ComponentBoundEvent_1_ComponentEndOverlapSignature__DelegateSignature_FunctionParams
	{
		[FieldOffset(0)]
		public nint OverlappedComponent;

		[FieldOffset(8)]
		public nint OtherActor;

		[FieldOffset(16)]
		public nint OtherComp;

		[FieldOffset(24)]
		public int OtherBodyIndex;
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

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Common/Piano/BP_PianoKey.BP_PianoKey_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __EventDispatcher__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_Effect_Slot;

	internal static int __PropertyOffset_BoxCollision;

	internal static int __PropertyOffset_StaticMesh;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_PressKey_Material;

	internal static int __PropertyOffset_PressKey_Animation;

	internal static int __PropertyOffset_IsPressed;

	internal static int __PropertyOffset_KeyMesh;

	internal static int __PropertyOffset_CollisionExtent;

	internal static int __PropertyOffset_CollisionLocation;

	internal static int __PropertyOffset_CollisionRotator;

	internal static int __PropertyOffset_IsPressing;

	internal static int __PropertyOffset_CurrentRotator;

	internal static int __PropertyOffset_PressedEffectDA;

	internal static int __PropertyOffset_MaterialInstanceArray;

	private TArray<UMaterialInstanceDynamic>? _MaterialInstanceArray;

	internal static int __PropertyOffset_EffectSlotLocation;

	internal static int __PropertyOffset_PressByBullet;

	private static nint __Tick_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __PressKey_Animation__FinishedFunc_NativeFunctionPtr;

	private static nint __PressKey_Animation__UpdateFunc_NativeFunctionPtr;

	private static nint __PressKey_Material__FinishedFunc_NativeFunctionPtr;

	private static nint __PressKey_Material__UpdateFunc_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __BndEvt__BP_PianoKeyBase_BoxCollision_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_NativeFunctionPtr;

	private static nint __BndEvt__BP_PianoKeyBase_BoxCollision_K2Node_ComponentBoundEvent_1_ComponentEndOverlapSignature__DelegateSignature_NativeFunctionPtr;

	private static nint __CustomEvent_0_NativeFunctionPtr;

	private static nint __OnBulletHit_NativeFunctionPtr;

	public unsafe USceneComponent? Effect_Slot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Effect_Slot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Effect_Slot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UBoxComponent? BoxCollision
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BoxCollision));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BoxCollision), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? StaticMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh), (IUnrealUObject)(object)value);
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

	public unsafe UTimelineComponent? PressKey_Material
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTimelineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PressKey_Material));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PressKey_Material), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTimelineComponent? PressKey_Animation
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTimelineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PressKey_Animation));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PressKey_Animation), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool IsPressed
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPressed);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPressed) = value;
		}
	}

	public unsafe UStaticMesh? KeyMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KeyMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KeyMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVector CollisionExtent
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionExtent));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionExtent), value);
		}
	}

	public unsafe FVector CollisionLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionLocation), value);
		}
	}

	public unsafe FRotator CollisionRotator
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionRotator));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionRotator), value);
		}
	}

	public unsafe bool IsPressing
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPressing);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPressing) = value;
		}
	}

	public unsafe FRotator CurrentRotator
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentRotator));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentRotator), value);
		}
	}

	public unsafe UObject? PressedEffectDA
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PressedEffectDA));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PressedEffectDA), (IUnrealUObject)(object)value);
		}
	}

	public TArray<UMaterialInstanceDynamic> MaterialInstanceArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MaterialInstanceArray ?? (_MaterialInstanceArray = new TArray<UMaterialInstanceDynamic>(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialInstanceArray, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UMaterialInstanceDynamic>(MaterialInstanceArray, value);
		}
	}

	public unsafe FVector EffectSlotLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectSlotLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectSlotLocation), value);
		}
	}

	public unsafe bool PressByBullet
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PressByBullet);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PressByBullet) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Scene/Common/Piano/BP_PianoKey.BP_PianoKey_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	int IBulletHitActorInterface.InterfaceOffset()
	{
		return __InterfaceOffset_IBulletHitActorInterface;
	}

	public BP_PianoKey_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_PianoKey_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void Tick()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Tick_NativeFunctionPtr, (void*)null);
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
	public unsafe virtual void PressKey_Animation__FinishedFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PressKey_Animation__FinishedFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void PressKey_Animation__UpdateFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PressKey_Animation__UpdateFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void PressKey_Material__FinishedFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PressKey_Material__FinishedFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void PressKey_Material__UpdateFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PressKey_Material__UpdateFunc_NativeFunctionPtr, (void*)null);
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
	public unsafe virtual void BndEvt__BP_PianoKeyBase_BoxCollision_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature(UPrimitiveComponent? OverlappedComponent, AActor? OtherActor, UPrimitiveComponent? OtherComp, int OtherBodyIndex, bool bFromSweep, in FHitResult? SweepResult)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		__BndEvt__BP_PianoKeyBase_BoxCollision_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_FunctionParams* ptr = (__BndEvt__BP_PianoKeyBase_BoxCollision_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_FunctionParams*)(((long)stackalloc byte[199] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BndEvt__BP_PianoKeyBase_BoxCollision_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OverlappedComponent = ((OverlappedComponent != null) ? ((UnrealObject)OverlappedComponent).NativePtr : IntPtr.Zero);
		ptr->OtherActor = ((OtherActor != null) ? ((UnrealObject)OtherActor).NativePtr : IntPtr.Zero);
		ptr->OtherComp = ((OtherComp != null) ? ((UnrealObject)OtherComp).NativePtr : IntPtr.Zero);
		ptr->OtherBodyIndex = OtherBodyIndex;
		ptr->bFromSweep = bFromSweep;
		if ((UnrealScriptStructProxy)(object)SweepResult != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), (nint)(&ptr->SweepResult), ((UnrealObject)SweepResult).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BndEvt__BP_PianoKeyBase_BoxCollision_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void BndEvt__BP_PianoKeyBase_BoxCollision_K2Node_ComponentBoundEvent_1_ComponentEndOverlapSignature__DelegateSignature(UPrimitiveComponent? OverlappedComponent, AActor? OtherActor, UPrimitiveComponent? OtherComp, int OtherBodyIndex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BndEvt__BP_PianoKeyBase_BoxCollision_K2Node_ComponentBoundEvent_1_ComponentEndOverlapSignature__DelegateSignature_FunctionParams* ptr = (__BndEvt__BP_PianoKeyBase_BoxCollision_K2Node_ComponentBoundEvent_1_ComponentEndOverlapSignature__DelegateSignature_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BndEvt__BP_PianoKeyBase_BoxCollision_K2Node_ComponentBoundEvent_1_ComponentEndOverlapSignature__DelegateSignature_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OverlappedComponent = ((OverlappedComponent != null) ? ((UnrealObject)OverlappedComponent).NativePtr : IntPtr.Zero);
		ptr->OtherActor = ((OtherActor != null) ? ((UnrealObject)OtherActor).NativePtr : IntPtr.Zero);
		ptr->OtherComp = ((OtherComp != null) ? ((UnrealObject)OtherComp).NativePtr : IntPtr.Zero);
		ptr->OtherBodyIndex = OtherBodyIndex;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BndEvt__BP_PianoKeyBase_BoxCollision_K2Node_ComponentBoundEvent_1_ComponentEndOverlapSignature__DelegateSignature_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void CustomEvent_0()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CustomEvent_0_NativeFunctionPtr, (void*)null);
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

	protected BP_PianoKey_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
