using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroApplicationLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroApplicationLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroApplicationLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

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

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool UnBind();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Test(int Type);

	public unsafe static string ProjectContentDir()
	{
		return FString.ToStringAndDeleteNativePtr(__ProjectContentDir_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsWithStat();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsWithEditor();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsBuildTest();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsBuildShipping();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsAsyncLoadingThreadEnabled();

	public unsafe static string IniPlatformNameIncludeEditor()
	{
		return FString.ToStringAndDeleteNativePtr(__IniPlatformNameIncludeEditor_Internal());
	}

	public unsafe static string IniPlatformName()
	{
		return FString.ToStringAndDeleteNativePtr(__IniPlatformName_Internal());
	}

	public unsafe static string GetSessionCachedUserName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetSessionCachedUserName_Internal());
	}

	public unsafe static string GetCommandLine()
	{
		return FString.ToStringAndDeleteNativePtr(__GetCommandLine_Internal());
	}

	public unsafe static string GetAppReleaseType()
	{
		return FString.ToStringAndDeleteNativePtr(__GetAppReleaseType_Internal());
	}

	public unsafe static void ExitWithReason(bool bForceExit, string Reason)
	{
		FString Reason2 = FString.AllocTemp(Reason);
		__ExitWithReason_Internal(bForceExit, in Reason2);
		FString.NativeDestruct(&Reason2);
	}

	public unsafe static void ExitWithCode(bool bForceExit, string Reason, int ExitCode)
	{
		FString Reason2 = FString.AllocTemp(Reason);
		__ExitWithCode_Internal(bForceExit, in Reason2, ExitCode);
		FString.NativeDestruct(&Reason2);
	}

	public static bool AddWindowActivationDelegate(in FWindowActivation? InDelegate)
	{
		return __AddWindowActivationDelegate_Internal(InDelegate?.NativePtr ?? 0);
	}

	public static bool AddEditorPreEndPIEDelegate(in FOnEditorPreEndPIE? InDelegate)
	{
		return __AddEditorPreEndPIEDelegate_Internal(InDelegate?.NativePtr ?? 0);
	}

	public static bool AddApplicationLifetimeDelegate(in FOnApplicationLifeTime? InDelegate)
	{
		return __AddApplicationLifetimeDelegate_Internal(InDelegate?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ProjectContentDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __IniPlatformNameIncludeEditor_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __IniPlatformName_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetSessionCachedUserName_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCommandLine_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAppReleaseType_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ExitWithReason_Internal(bool bForceExit, in FString Reason);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ExitWithCode_Internal(bool bForceExit, in FString Reason, int ExitCode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddWindowActivationDelegate_Internal(nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddEditorPreEndPIEDelegate_Internal(nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddApplicationLifetimeDelegate_Internal(nint InDelegate);

	static UKuroApplicationLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroApplicationLibrary");
	}

	protected UKuroApplicationLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
