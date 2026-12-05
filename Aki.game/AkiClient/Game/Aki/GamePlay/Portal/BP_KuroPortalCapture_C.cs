using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.Portal;

[UnrealObjectPath("/Game/Aki/GamePlay/Portal/BP_KuroPortalCapture.BP_KuroPortalCapture_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_KuroPortalCapture_C : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ToggleDebug_FunctionParams
	{
		[FieldOffset(0)]
		public bool Enable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetPair_FunctionParams
	{
		[FieldOffset(0)]
		public nint Target;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __GetPortalTrans_FunctionParams
	{
		[FieldOffset(0)]
		public FTransformDouble NewParam;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetPbDataId_FunctionParams
	{
		[FieldOffset(0)]
		public int PbdataId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetPair_FunctionParams
	{
		[FieldOffset(0)]
		public nint Pair;
	}

	[StructLayout(LayoutKind.Explicit, Size = 3120)]
	protected ref struct __Teleport_FunctionParams
	{
		[FieldOffset(0)]
		public FTransformDouble InTrans;

		[FieldOffset(64)]
		public nint InActor;

		[FieldOffset(72)]
		public bool IsRole;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/GamePlay/Portal/BP_KuroPortalCapture.BP_KuroPortalCapture_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __RoleTeleport__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_Arrow1;

	internal static int __PropertyOffset_Arrow;

	internal static int __PropertyOffset_Plane;

	internal static int __PropertyOffset_Scene;

	internal static int __PropertyOffset_Target;

	internal static int __PropertyOffset_offset;

	internal static int __PropertyOffset_EnableCamera;

	internal static int __PropertyOffset_RoleTeleport;

	private RoleTeleport? _RoleTeleport;

	internal static int __PropertyOffset_PbdataId;

	internal static int __PropertyOffset_Hight;

	private static nint __ToggleDebug_NativeFunctionPtr;

	private static nint __GetPair_NativeFunctionPtr;

	private static nint __GetPortalTrans_NativeFunctionPtr;

	private static nint __SetPbDataId_NativeFunctionPtr;

	private static nint __SetPair_NativeFunctionPtr;

	private static nint __Teleport_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	public unsafe UArrowComponent? Arrow1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UArrowComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Arrow1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Arrow1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UArrowComponent? Arrow
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UArrowComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Arrow));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Arrow), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? Plane
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Plane));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Plane), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? Scene
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Scene));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Scene), (IUnrealUObject)(object)value);
		}
	}

	public unsafe AActor? Target
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Target), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float offset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_offset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_offset) = value;
		}
	}

	public unsafe bool EnableCamera
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableCamera);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableCamera) = value;
		}
	}

	public RoleTeleport RoleTeleport
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RoleTeleport ?? (_RoleTeleport = new RoleTeleport(((UnrealObject)this).NativePtr + __PropertyOffset_RoleTeleport, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_RoleTeleport, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public unsafe int PbdataId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PbdataId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PbdataId) = value;
		}
	}

	public unsafe float Hight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hight) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/GamePlay/Portal/BP_KuroPortalCapture.BP_KuroPortalCapture_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_KuroPortalCapture_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_KuroPortalCapture_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void ToggleDebug(bool Enable)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ToggleDebug_FunctionParams* ptr = (__ToggleDebug_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ToggleDebug_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Enable = Enable;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ToggleDebug_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetPair(ref BP_KuroPortalCapture_C? Target)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetPair_FunctionParams* ptr = (__GetPair_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetPair_NativeFunctionPtr), (void*)ptr, 1);
		BP_KuroPortalCapture_C? obj = Target;
		ptr->Target = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetPair_NativeFunctionPtr, (void*)ptr);
		Target = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_KuroPortalCapture_C>(ptr->Target);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetPortalTrans(ref FTransformDouble NewParam)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		__GetPortalTrans_FunctionParams* ptr = (__GetPortalTrans_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetPortalTrans_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->NewParam, NewParam);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetPortalTrans_NativeFunctionPtr, (void*)ptr);
		NewParam = ptr->NewParam;
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPbDataId(int PbdataId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetPbDataId_FunctionParams* ptr = (__SetPbDataId_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPbDataId_NativeFunctionPtr), (void*)ptr, 1);
		ptr->PbdataId = PbdataId;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPbDataId_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPair(AActor? Pair)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetPair_FunctionParams* ptr = (__SetPair_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPair_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Pair = ((Pair != null) ? ((UnrealObject)Pair).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPair_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Teleport(FTransformDouble InTrans, AActor? InActor, bool IsRole)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		__Teleport_FunctionParams* ptr = (__Teleport_FunctionParams*)(((long)stackalloc byte[3135] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Teleport_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->InTrans, InTrans);
		ptr->InActor = ((InActor != null) ? ((UnrealObject)InActor).NativePtr : IntPtr.Zero);
		ptr->IsRole = IsRole;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Teleport_NativeFunctionPtr, (void*)ptr);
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

	protected BP_KuroPortalCapture_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
