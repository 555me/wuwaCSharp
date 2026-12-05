using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroNetwork.KuroHttp")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroHttp : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __PostRpt2_FunctionParams
	{
		[FieldOffset(0)]
		public FString Url;

		[FieldOffset(16)]
		public FString ContentStr;

		[FieldOffset(32)]
		public FString Content1Str;

		[FieldOffset(48)]
		public byte Handle;

		[FieldOffset(88)]
		public float InTimeoutSecs;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __PostRpt1_FunctionParams
	{
		[FieldOffset(0)]
		public FString ContentStr;

		[FieldOffset(16)]
		public FString Content1Str;

		[FieldOffset(32)]
		public bool IsGlobal;

		[FieldOffset(40)]
		public byte Handle;

		[FieldOffset(80)]
		public float InTimeoutSecs;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __PostRpt_FunctionParams
	{
		[FieldOffset(0)]
		public FString ContentStr;

		[FieldOffset(16)]
		public bool IsGlobal;

		[FieldOffset(24)]
		public byte Handle;

		[FieldOffset(64)]
		public float InTimeoutSecs;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __PostAli_FunctionParams
	{
		[FieldOffset(0)]
		public byte QueryParameter;

		[FieldOffset(80)]
		public byte Handle;

		[FieldOffset(120)]
		public float InTimeoutSecs;
	}

	[StructLayout(LayoutKind.Explicit, Size = 160)]
	protected ref struct __Post_FunctionParams
	{
		[FieldOffset(0)]
		public FString URL;

		[FieldOffset(16)]
		public byte HeaderParam;

		[FieldOffset(96)]
		public FString Content;

		[FieldOffset(112)]
		public byte Handle;

		[FieldOffset(152)]
		public float InTimeoutSecs;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetDefaultHeader_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 144)]
	protected ref struct __Get_FunctionParams
	{
		[FieldOffset(0)]
		public FString URL;

		[FieldOffset(16)]
		public byte HeaderParam;

		[FieldOffset(96)]
		public byte Handle;

		[FieldOffset(136)]
		public float InTimeoutSecs;
	}

	public new const string __ObjectPath = "/Script/KuroNetwork.KuroHttp";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __PostRpt2_NativeFunctionPtr;

	private static nint __PostRpt1_NativeFunctionPtr;

	private static nint __PostRpt_NativeFunctionPtr;

	private static nint __PostAli_NativeFunctionPtr;

	private static nint __Post_NativeFunctionPtr;

	private static nint __GetDefaultHeader_NativeFunctionPtr;

	private static nint __Get_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroHttp()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroHttp(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void PostRpt2(string Url, string ContentStr, string Content1Str, FRptResponseHandle? Handle, float InTimeoutSecs = 0f)
	{
		__PostRpt2_FunctionParams* ptr = (__PostRpt2_FunctionParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PostRpt2_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Url, Url);
		FString.CopyFrom(&ptr->ContentStr, ContentStr);
		FString.CopyFrom(&ptr->Content1Str, Content1Str);
		FScriptDelegate.NativeCopy((nint)(&ptr->Handle), Handle?.NativePtr ?? 0);
		ptr->InTimeoutSecs = InTimeoutSecs;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PostRpt2_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__PostRpt2_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void PostRpt1(string ContentStr, string Content1Str, bool IsGlobal, FRptResponseHandle? Handle, float InTimeoutSecs = 0f)
	{
		__PostRpt1_FunctionParams* ptr = (__PostRpt1_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PostRpt1_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->ContentStr, ContentStr);
		FString.CopyFrom(&ptr->Content1Str, Content1Str);
		ptr->IsGlobal = IsGlobal;
		FScriptDelegate.NativeCopy((nint)(&ptr->Handle), Handle?.NativePtr ?? 0);
		ptr->InTimeoutSecs = InTimeoutSecs;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PostRpt1_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__PostRpt1_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void PostRpt(string ContentStr, bool IsGlobal, FRptResponseHandle? Handle, float InTimeoutSecs = 0f)
	{
		__PostRpt_FunctionParams* ptr = (__PostRpt_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PostRpt_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->ContentStr, ContentStr);
		ptr->IsGlobal = IsGlobal;
		FScriptDelegate.NativeCopy((nint)(&ptr->Handle), Handle?.NativePtr ?? 0);
		ptr->InTimeoutSecs = InTimeoutSecs;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PostRpt_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__PostRpt_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void PostAli(in TMap<string, string>? QueryParameter, FHttpResponseHandle? Handle, float InTimeoutSecs = 0f)
	{
		__PostAli_FunctionParams* ptr = (__PostAli_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PostAli_NativeFunctionPtr, ptr);
		TMap<string, string>? obj = QueryParameter;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->QueryParameter));
		}
		FScriptDelegate.NativeCopy((nint)(&ptr->Handle), Handle?.NativePtr ?? 0);
		ptr->InTimeoutSecs = InTimeoutSecs;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PostAli_NativeFunctionPtr, ptr);
		QueryParameter?.MoveAssign((nint)(&ptr->QueryParameter));
		UnrealReflectionUtils.DestroyStruct(__PostAli_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void Post(string URL, in TMap<string, string>? HeaderParam, string Content, FHttpResponseHandle? Handle, float InTimeoutSecs = 0f)
	{
		__Post_FunctionParams* ptr = (__Post_FunctionParams*)(((long)stackalloc byte[175] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Post_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->URL, URL);
		TMap<string, string>? obj = HeaderParam;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->HeaderParam));
		}
		FString.CopyFrom(&ptr->Content, Content);
		FScriptDelegate.NativeCopy((nint)(&ptr->Handle), Handle?.NativePtr ?? 0);
		ptr->InTimeoutSecs = InTimeoutSecs;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Post_NativeFunctionPtr, ptr);
		HeaderParam?.MoveAssign((nint)(&ptr->HeaderParam));
		UnrealReflectionUtils.DestroyStruct(__Post_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static TMap<string, string> GetDefaultHeader()
	{
		__GetDefaultHeader_FunctionParams* ptr = (__GetDefaultHeader_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetDefaultHeader_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetDefaultHeader_NativeFunctionPtr, ptr);
		TMap<string, string> result = new TMap<string, string>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetDefaultHeader_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void Get(string URL, in TMap<string, string>? HeaderParam, FHttpResponseHandle? Handle, float InTimeoutSecs = 0f)
	{
		__Get_FunctionParams* ptr = (__Get_FunctionParams*)(((long)stackalloc byte[159] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Get_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->URL, URL);
		TMap<string, string>? obj = HeaderParam;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->HeaderParam));
		}
		FScriptDelegate.NativeCopy((nint)(&ptr->Handle), Handle?.NativePtr ?? 0);
		ptr->InTimeoutSecs = InTimeoutSecs;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Get_NativeFunctionPtr, ptr);
		HeaderParam?.MoveAssign((nint)(&ptr->HeaderParam));
		UnrealReflectionUtils.DestroyStruct(__Get_NativeFunctionPtr, ptr);
	}

	static UKuroHttp()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroNetwork.KuroHttp");
	}

	protected UKuroHttp(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
