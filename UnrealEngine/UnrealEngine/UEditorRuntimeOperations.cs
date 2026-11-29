using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroEditorRuntime.EditorRuntimeOperations")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UEditorRuntimeOperations : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SendMessage_FunctionParams
	{
		[FieldOffset(0)]
		public FString Msg;

		[FieldOffset(16)]
		public FString Ip;

		[FieldOffset(32)]
		public int Port;

		[FieldOffset(36)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 176)]
	protected ref struct __SendHttpRequest_FunctionParams
	{
		[FieldOffset(0)]
		public FString Method;

		[FieldOffset(16)]
		public FString Url;

		[FieldOffset(32)]
		public byte HeaderParam;

		[FieldOffset(112)]
		public FString Content;

		[FieldOffset(128)]
		public byte Handler;

		[FieldOffset(168)]
		public float Timeout;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __ReadFileAsync_FunctionParams
	{
		[FieldOffset(0)]
		public FString FilePath;

		[FieldOffset(16)]
		public byte OnFileRead;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __ReadBatchFilesAsync_FunctionParams
	{
		[FieldOffset(0)]
		public byte FilePaths;

		[FieldOffset(16)]
		public byte OnAllFilesRead;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __IsUdpPortInUse_FunctionParams
	{
		[FieldOffset(0)]
		public int Port;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __IsTcpPortInUse_FunctionParams
	{
		[FieldOffset(0)]
		public int Port;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __IsPortInUse_FunctionParams
	{
		[FieldOffset(0)]
		public int Port;

		[FieldOffset(4)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/KuroEditorRuntime.EditorRuntimeOperations";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __SendMessage_NativeFunctionPtr;

	private static nint __SendHttpRequest_NativeFunctionPtr;

	private static nint __ReadFileAsync_NativeFunctionPtr;

	private static nint __ReadBatchFilesAsync_NativeFunctionPtr;

	private static nint __IsUdpPortInUse_NativeFunctionPtr;

	private static nint __IsTcpPortInUse_NativeFunctionPtr;

	private static nint __IsPortInUse_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEditorRuntimeOperations()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEditorRuntimeOperations(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static bool SendMessage(string Msg, string Ip, int Port)
	{
		__SendMessage_FunctionParams* ptr = (__SendMessage_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SendMessage_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Msg, Msg);
		FString.CopyFrom(&ptr->Ip, Ip);
		ptr->Port = Port;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SendMessage_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__SendMessage_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void SendHttpRequest(string Method, string Url, in TMap<string, string>? HeaderParam, string Content, FHttpResponseRuntimeHandler? Handler, float Timeout = 0f)
	{
		__SendHttpRequest_FunctionParams* ptr = (__SendHttpRequest_FunctionParams*)(((long)stackalloc byte[191] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SendHttpRequest_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Method, Method);
		FString.CopyFrom(&ptr->Url, Url);
		TMap<string, string>? obj = HeaderParam;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->HeaderParam));
		}
		FString.CopyFrom(&ptr->Content, Content);
		FScriptDelegate.NativeCopy((nint)(&ptr->Handler), Handler?.NativePtr ?? 0);
		ptr->Timeout = Timeout;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SendHttpRequest_NativeFunctionPtr, ptr);
		HeaderParam?.MoveAssign((nint)(&ptr->HeaderParam));
		UnrealReflectionUtils.DestroyStruct(__SendHttpRequest_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ReadFileAsync(string FilePath, FOnFileReadAsync? OnFileRead)
	{
		__ReadFileAsync_FunctionParams* ptr = (__ReadFileAsync_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ReadFileAsync_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->FilePath, FilePath);
		FScriptDelegate.NativeCopy((nint)(&ptr->OnFileRead), OnFileRead?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ReadFileAsync_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__ReadFileAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ReadBatchFilesAsync(TArray<string>? FilePaths, FOnBatchFilesReadAsync? OnAllFilesRead)
	{
		__ReadBatchFilesAsync_FunctionParams* ptr = (__ReadBatchFilesAsync_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ReadBatchFilesAsync_NativeFunctionPtr, ptr);
		FilePaths?.CopyTo((nint)(&ptr->FilePaths));
		FScriptDelegate.NativeCopy((nint)(&ptr->OnAllFilesRead), OnAllFilesRead?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ReadBatchFilesAsync_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__ReadBatchFilesAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool IsUdpPortInUse(int Port)
	{
		__IsUdpPortInUse_FunctionParams* ptr = (__IsUdpPortInUse_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsUdpPortInUse_NativeFunctionPtr, ptr);
		ptr->Port = Port;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsUdpPortInUse_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsTcpPortInUse(int Port)
	{
		__IsTcpPortInUse_FunctionParams* ptr = (__IsTcpPortInUse_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsTcpPortInUse_NativeFunctionPtr, ptr);
		ptr->Port = Port;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsTcpPortInUse_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsPortInUse(int Port)
	{
		__IsPortInUse_FunctionParams* ptr = (__IsPortInUse_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsPortInUse_NativeFunctionPtr, ptr);
		ptr->Port = Port;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsPortInUse_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UEditorRuntimeOperations()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroEditorRuntime.EditorRuntimeOperations");
	}

	protected UEditorRuntimeOperations(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
