using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroNetwork.KuroHttpServerRequestProxy")]
[UnrealStructLayout(256, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 256)]
public class UKuroHttpServerRequestProxy : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __Response_FunctionParams
	{
		[FieldOffset(0)]
		public FString Json;

		[FieldOffset(16)]
		public bool bSuccess;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetRequest_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetHeader_FunctionParams
	{
		[FieldOffset(0)]
		public FString Key;

		[FieldOffset(16)]
		public byte OutHeader;

		[FieldOffset(32)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/KuroNetwork.KuroHttpServerRequestProxy";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __Response_NativeFunctionPtr;

	private static nint __GetRequest_NativeFunctionPtr;

	private static nint __GetHeader_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroHttpServerRequestProxy()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroHttpServerRequestProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void Response(string Json, bool bSuccess = true)
	{
		__Response_FunctionParams* ptr = (__Response_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Response_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Json, Json);
		ptr->bSuccess = bSuccess;
		UnrealReflectionUtils.CallUFunction(NativePtr, __Response_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__Response_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe string GetRequest()
	{
		__GetRequest_FunctionParams* ptr = (__GetRequest_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetRequest_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetRequest_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetRequest_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe bool GetHeader(string Key, ref TArray<string>? OutHeader)
	{
		__GetHeader_FunctionParams* ptr = (__GetHeader_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetHeader_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Key, Key);
		TArray<string>? obj = OutHeader;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutHeader));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetHeader_NativeFunctionPtr, ptr);
		OutHeader?.MoveAssign((nint)(&ptr->OutHeader));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetHeader_NativeFunctionPtr, ptr);
		return _Result;
	}

	static UKuroHttpServerRequestProxy()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroNetwork.KuroHttpServerRequestProxy");
	}

	protected UKuroHttpServerRequestProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
