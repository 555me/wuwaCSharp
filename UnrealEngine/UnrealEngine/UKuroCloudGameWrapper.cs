#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCloudGame.KuroCloudGameWrapper")]
[UnrealStructLayout(168, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 168)]
public class UKuroCloudGameWrapper : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SendDataToPipeBinaryWithKey_FunctionParams
	{
		[FieldOffset(0)]
		public FString Key;

		[FieldOffset(16)]
		public FString Data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SendDataToPipeBinary_FunctionParams
	{
		[FieldOffset(0)]
		public FString Data;
	}

	public new const string __ObjectPath = "/Script/KuroCloudGame.KuroCloudGameWrapper";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CloudGameOnReceiveDataDelegate;

	private FCloudGameOnReceiveDataDelegate? _CloudGameOnReceiveDataDelegate;

	internal static int __PropertyOffset_CloudGameOnReceiveDataWithKeyDelegate;

	private FCloudGameOnReceiveDataWithKeyDelegate? _CloudGameOnReceiveDataWithKeyDelegate;

	internal static int __PropertyOffset_CloudGameOnChangeResolutionDelegate;

	private FCloudGameOnChangeResolutionDelegate? _CloudGameOnChangeResolutionDelegate;

	private static nint __SendDataToPipeBinaryWithKey_NativeFunctionPtr;

	private static nint __SendDataToPipeBinary_NativeFunctionPtr;

	private static nint __ClipBoardPaste_NativeFunctionPtr;

	public FCloudGameOnReceiveDataDelegate CloudGameOnReceiveDataDelegate
	{
		get
		{
			FastCheckIsValid();
			return _CloudGameOnReceiveDataDelegate ?? (_CloudGameOnReceiveDataDelegate = new FCloudGameOnReceiveDataDelegate(NativePtr + __PropertyOffset_CloudGameOnReceiveDataDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_CloudGameOnReceiveDataDelegate, value?.NativePtr ?? 0);
		}
	}

	public FCloudGameOnReceiveDataWithKeyDelegate CloudGameOnReceiveDataWithKeyDelegate
	{
		get
		{
			FastCheckIsValid();
			return _CloudGameOnReceiveDataWithKeyDelegate ?? (_CloudGameOnReceiveDataWithKeyDelegate = new FCloudGameOnReceiveDataWithKeyDelegate(NativePtr + __PropertyOffset_CloudGameOnReceiveDataWithKeyDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_CloudGameOnReceiveDataWithKeyDelegate, value?.NativePtr ?? 0);
		}
	}

	public FCloudGameOnChangeResolutionDelegate CloudGameOnChangeResolutionDelegate
	{
		get
		{
			FastCheckIsValid();
			return _CloudGameOnChangeResolutionDelegate ?? (_CloudGameOnChangeResolutionDelegate = new FCloudGameOnChangeResolutionDelegate(NativePtr + __PropertyOffset_CloudGameOnChangeResolutionDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_CloudGameOnChangeResolutionDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCloudGameWrapper()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCloudGameWrapper(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void SendDataToPipeBinaryWithKey(string Key, string Data)
	{
		__SendDataToPipeBinaryWithKey_FunctionParams* ptr = (__SendDataToPipeBinaryWithKey_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SendDataToPipeBinaryWithKey_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Key, Key);
		FString.CopyFrom(&ptr->Data, Data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SendDataToPipeBinaryWithKey_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SendDataToPipeBinaryWithKey_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SendDataToPipeBinary(string Data)
	{
		__SendDataToPipeBinary_FunctionParams* ptr = (__SendDataToPipeBinary_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SendDataToPipeBinary_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Data, Data);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SendDataToPipeBinary_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SendDataToPipeBinary_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ClipBoardPaste()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClipBoardPaste_NativeFunctionPtr, null);
	}

	static UKuroCloudGameWrapper()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroCloudGame.KuroCloudGameWrapper");
	}

	protected UKuroCloudGameWrapper(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
