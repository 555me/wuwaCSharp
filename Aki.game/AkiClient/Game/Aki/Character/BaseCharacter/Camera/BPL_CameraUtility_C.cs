using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/BPL_CameraUtility.BPL_CameraUtility_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BPL_CameraUtility_C : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 2232)]
	protected ref struct __DtGetCameraConfigList_FunctionParams
	{
		[FieldOffset(0)]
		public byte CameraSettings;

		[FieldOffset(16)]
		public nint DataTable;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 272)]
	protected ref struct __DtGetCameraConfigs_FunctionParams
	{
		[FieldOffset(0)]
		public byte CameraSettings;

		[FieldOffset(16)]
		public nint DataTable;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/BPL_CameraUtility.BPL_CameraUtility_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __DtGetCameraConfigList_NativeFunctionPtr;

	private static nint __DtGetCameraConfigs_NativeFunctionPtr;

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/Camera/BPL_CameraUtility.BPL_CameraUtility_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BPL_CameraUtility_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BPL_CameraUtility_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe static void DtGetCameraConfigList(ref TArray<SCameraConfig>? CameraSettings, UDataTable? DataTable, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__DtGetCameraConfigList_FunctionParams* ptr = (__DtGetCameraConfigList_FunctionParams*)(((long)stackalloc byte[2247] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__DtGetCameraConfigList_NativeFunctionPtr), (void*)ptr, 1);
		TArray<SCameraConfig>? obj = CameraSettings;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<SCameraConfig>(obj, (nint)(&ptr->CameraSettings));
		}
		ptr->DataTable = ((DataTable != null) ? ((UnrealObject)DataTable).NativePtr : IntPtr.Zero);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __DtGetCameraConfigList_NativeFunctionPtr, (void*)ptr);
		TArray<SCameraConfig>? obj2 = CameraSettings;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->CameraSettings));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__DtGetCameraConfigList_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static void DtGetCameraConfigs(ref TArray<SCamera_Setting>? CameraSettings, UDataTable? DataTable, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__DtGetCameraConfigs_FunctionParams* ptr = (__DtGetCameraConfigs_FunctionParams*)(((long)stackalloc byte[287] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__DtGetCameraConfigs_NativeFunctionPtr), (void*)ptr, 1);
		TArray<SCamera_Setting>? obj = CameraSettings;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<SCamera_Setting>(obj, (nint)(&ptr->CameraSettings));
		}
		ptr->DataTable = ((DataTable != null) ? ((UnrealObject)DataTable).NativePtr : IntPtr.Zero);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __DtGetCameraConfigs_NativeFunctionPtr, (void*)ptr);
		TArray<SCamera_Setting>? obj2 = CameraSettings;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->CameraSettings));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__DtGetCameraConfigs_NativeFunctionPtr), (void*)ptr, 1);
	}

	protected BPL_CameraUtility_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
