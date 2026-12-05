using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroApplicationLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroApplicationLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __UnBind_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __Test_FunctionParams
	{
		[FieldOffset(0)]
		public int Type;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ProjectContentDir_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsWithStat_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsWithEditor_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsBuildTest_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsBuildShipping_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsAsyncLoadingThreadEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __IniPlatformNameIncludeEditor_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __IniPlatformName_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSessionCachedUserName_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetCommandLine_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAppReleaseType_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ExitWithReason_FunctionParams
	{
		[FieldOffset(0)]
		public bool bForceExit;

		[FieldOffset(8)]
		public FString Reason;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ExitWithCode_FunctionParams
	{
		[FieldOffset(0)]
		public bool bForceExit;

		[FieldOffset(8)]
		public FString Reason;

		[FieldOffset(24)]
		public int ExitCode;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __AddWindowActivationDelegate_FunctionParams
	{
		[FieldOffset(0)]
		public byte InDelegate;

		[FieldOffset(40)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __AddEditorPreEndPIEDelegate_FunctionParams
	{
		[FieldOffset(0)]
		public byte InDelegate;

		[FieldOffset(40)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __AddApplicationLifetimeDelegate_FunctionParams
	{
		[FieldOffset(0)]
		public byte InDelegate;

		[FieldOffset(40)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/KuroUtility.KuroApplicationLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __UnBind_NativeFunctionPtr;

	private static nint __Test_NativeFunctionPtr;

	private static nint __ProjectContentDir_NativeFunctionPtr;

	private static nint __IsWithStat_NativeFunctionPtr;

	private static nint __IsWithEditor_NativeFunctionPtr;

	private static nint __IsBuildTest_NativeFunctionPtr;

	private static nint __IsBuildShipping_NativeFunctionPtr;

	private static nint __IsAsyncLoadingThreadEnabled_NativeFunctionPtr;

	private static nint __IniPlatformNameIncludeEditor_NativeFunctionPtr;

	private static nint __IniPlatformName_NativeFunctionPtr;

	private static nint __GetSessionCachedUserName_NativeFunctionPtr;

	private static nint __GetCommandLine_NativeFunctionPtr;

	private static nint __GetAppReleaseType_NativeFunctionPtr;

	private static nint __ExitWithReason_NativeFunctionPtr;

	private static nint __ExitWithCode_NativeFunctionPtr;

	private static nint __AddWindowActivationDelegate_NativeFunctionPtr;

	private static nint __AddEditorPreEndPIEDelegate_NativeFunctionPtr;

	private static nint __AddApplicationLifetimeDelegate_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroApplicationLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroApplicationLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static bool UnBind()
	{
		__UnBind_FunctionParams* ptr = (__UnBind_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UnBind_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UnBind_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool Test(int Type)
	{
		__Test_FunctionParams* ptr = (__Test_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Test_NativeFunctionPtr, ptr);
		ptr->Type = Type;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Test_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static string ProjectContentDir()
	{
		__ProjectContentDir_FunctionParams* ptr = (__ProjectContentDir_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ProjectContentDir_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ProjectContentDir_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__ProjectContentDir_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsWithStat()
	{
		__IsWithStat_FunctionParams* ptr = (__IsWithStat_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsWithStat_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsWithStat_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsWithEditor()
	{
		__IsWithEditor_FunctionParams* ptr = (__IsWithEditor_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsWithEditor_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsWithEditor_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsBuildTest()
	{
		__IsBuildTest_FunctionParams* ptr = (__IsBuildTest_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsBuildTest_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsBuildTest_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsBuildShipping()
	{
		__IsBuildShipping_FunctionParams* ptr = (__IsBuildShipping_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsBuildShipping_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsBuildShipping_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsAsyncLoadingThreadEnabled()
	{
		__IsAsyncLoadingThreadEnabled_FunctionParams* ptr = (__IsAsyncLoadingThreadEnabled_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsAsyncLoadingThreadEnabled_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsAsyncLoadingThreadEnabled_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static string IniPlatformNameIncludeEditor()
	{
		__IniPlatformNameIncludeEditor_FunctionParams* ptr = (__IniPlatformNameIncludeEditor_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IniPlatformNameIncludeEditor_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IniPlatformNameIncludeEditor_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__IniPlatformNameIncludeEditor_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static string IniPlatformName()
	{
		__IniPlatformName_FunctionParams* ptr = (__IniPlatformName_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IniPlatformName_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IniPlatformName_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__IniPlatformName_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static string GetSessionCachedUserName()
	{
		__GetSessionCachedUserName_FunctionParams* ptr = (__GetSessionCachedUserName_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSessionCachedUserName_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetSessionCachedUserName_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetSessionCachedUserName_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static string GetCommandLine()
	{
		__GetCommandLine_FunctionParams* ptr = (__GetCommandLine_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCommandLine_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetCommandLine_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetCommandLine_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static string GetAppReleaseType()
	{
		__GetAppReleaseType_FunctionParams* ptr = (__GetAppReleaseType_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAppReleaseType_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetAppReleaseType_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetAppReleaseType_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void ExitWithReason(bool bForceExit, string Reason)
	{
		__ExitWithReason_FunctionParams* ptr = (__ExitWithReason_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ExitWithReason_NativeFunctionPtr, ptr);
		ptr->bForceExit = bForceExit;
		FString.CopyFrom(&ptr->Reason, Reason);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ExitWithReason_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__ExitWithReason_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ExitWithCode(bool bForceExit, string Reason, int ExitCode)
	{
		__ExitWithCode_FunctionParams* ptr = (__ExitWithCode_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ExitWithCode_NativeFunctionPtr, ptr);
		ptr->bForceExit = bForceExit;
		FString.CopyFrom(&ptr->Reason, Reason);
		ptr->ExitCode = ExitCode;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ExitWithCode_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__ExitWithCode_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool AddWindowActivationDelegate(in FWindowActivation? InDelegate)
	{
		__AddWindowActivationDelegate_FunctionParams* ptr = (__AddWindowActivationDelegate_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddWindowActivationDelegate_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->InDelegate), InDelegate?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AddWindowActivationDelegate_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__AddWindowActivationDelegate_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool AddEditorPreEndPIEDelegate(in FOnEditorPreEndPIE? InDelegate)
	{
		__AddEditorPreEndPIEDelegate_FunctionParams* ptr = (__AddEditorPreEndPIEDelegate_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddEditorPreEndPIEDelegate_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->InDelegate), InDelegate?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AddEditorPreEndPIEDelegate_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__AddEditorPreEndPIEDelegate_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool AddApplicationLifetimeDelegate(in FOnApplicationLifeTime? InDelegate)
	{
		__AddApplicationLifetimeDelegate_FunctionParams* ptr = (__AddApplicationLifetimeDelegate_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddApplicationLifetimeDelegate_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->InDelegate), InDelegate?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AddApplicationLifetimeDelegate_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__AddApplicationLifetimeDelegate_NativeFunctionPtr, ptr);
		return _Result;
	}

	static UKuroApplicationLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroApplicationLibrary");
	}

	protected UKuroApplicationLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
