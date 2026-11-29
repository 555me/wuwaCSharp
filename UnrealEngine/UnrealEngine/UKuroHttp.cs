using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroNetwork.KuroHttp")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroHttp : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroNetwork.KuroHttp";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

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

	public unsafe static void PostRpt2(string Url, string ContentStr, string Content1Str, FRptResponseHandle? Handle, float InTimeoutSecs = 0f)
	{
		FString Url2 = FString.AllocTemp(Url);
		FString ContentStr2 = FString.AllocTemp(ContentStr);
		FString Content1Str2 = FString.AllocTemp(Content1Str);
		__PostRpt2_Internal(in Url2, in ContentStr2, in Content1Str2, Handle?.NativePtr ?? 0, InTimeoutSecs);
		FString.NativeDestruct(&Url2);
		FString.NativeDestruct(&ContentStr2);
		FString.NativeDestruct(&Content1Str2);
	}

	public unsafe static void PostRpt1(string ContentStr, string Content1Str, bool IsGlobal, FRptResponseHandle? Handle, float InTimeoutSecs = 0f)
	{
		FString ContentStr2 = FString.AllocTemp(ContentStr);
		FString Content1Str2 = FString.AllocTemp(Content1Str);
		__PostRpt1_Internal(in ContentStr2, in Content1Str2, IsGlobal, Handle?.NativePtr ?? 0, InTimeoutSecs);
		FString.NativeDestruct(&ContentStr2);
		FString.NativeDestruct(&Content1Str2);
	}

	public unsafe static void PostRpt(string ContentStr, bool IsGlobal, FRptResponseHandle? Handle, float InTimeoutSecs = 0f)
	{
		FString ContentStr2 = FString.AllocTemp(ContentStr);
		__PostRpt_Internal(in ContentStr2, IsGlobal, Handle?.NativePtr ?? 0, InTimeoutSecs);
		FString.NativeDestruct(&ContentStr2);
	}

	public static void PostAli(in TMap<string, string>? QueryParameter, FHttpResponseHandle? Handle, float InTimeoutSecs = 0f)
	{
		__PostAli_Internal((QueryParameter ?? new TMap<string, string>()).NativeMapPtr, Handle?.NativePtr ?? 0, InTimeoutSecs);
	}

	public unsafe static void Post(string URL, in TMap<string, string>? HeaderParam, string Content, FHttpResponseHandle? Handle, float InTimeoutSecs = 0f)
	{
		FString URL2 = FString.AllocTemp(URL);
		FString Content2 = FString.AllocTemp(Content);
		__Post_Internal(in URL2, (HeaderParam ?? new TMap<string, string>()).NativeMapPtr, in Content2, Handle?.NativePtr ?? 0, InTimeoutSecs);
		FString.NativeDestruct(&URL2);
		FString.NativeDestruct(&Content2);
	}

	public static TMap<string, string> GetDefaultHeader()
	{
		return new TMap<string, string>(__GetDefaultHeader_Internal(), null);
	}

	public unsafe static void Get(string URL, in TMap<string, string>? HeaderParam, FHttpResponseHandle? Handle, float InTimeoutSecs = 0f)
	{
		FString URL2 = FString.AllocTemp(URL);
		__Get_Internal(in URL2, (HeaderParam ?? new TMap<string, string>()).NativeMapPtr, Handle?.NativePtr ?? 0, InTimeoutSecs);
		FString.NativeDestruct(&URL2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostRpt2_Internal(in FString Url, in FString ContentStr, in FString Content1Str, nint Handle, float InTimeoutSecs);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostRpt1_Internal(in FString ContentStr, in FString Content1Str, bool IsGlobal, nint Handle, float InTimeoutSecs);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostRpt_Internal(in FString ContentStr, bool IsGlobal, nint Handle, float InTimeoutSecs);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostAli_Internal(nint QueryParameter, nint Handle, float InTimeoutSecs);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Post_Internal(in FString URL, nint HeaderParam, in FString Content, nint Handle, float InTimeoutSecs);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDefaultHeader_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Get_Internal(in FString URL, nint HeaderParam, nint Handle, float InTimeoutSecs);

	static UKuroHttp()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroNetwork.KuroHttp");
	}

	protected UKuroHttp(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
