using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroLoggingLibraryLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroLoggingLibraryLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroLoggingLibraryLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroLoggingLibraryLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroLoggingLibraryLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void SetCategoryVerbosity(string CategoryName, byte Verbosity)
	{
		FString CategoryName2 = FString.AllocTemp(CategoryName);
		__SetCategoryVerbosity_Internal(in CategoryName2, Verbosity);
		FString.NativeDestruct(&CategoryName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ResetGlobalLogVerbosity();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RegisterTerminateDelegate();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void PromoteGlobalLogVerbosity(byte Verbosity);

	public unsafe static string GetLogFilename()
	{
		return FString.ToStringAndDeleteNativePtr(__GetLogFilename_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCategoryVerbosity_Internal(in FString CategoryName, byte Verbosity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetLogFilename_Internal();

	static UKuroLoggingLibraryLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroLoggingLibraryLibrary");
	}

	protected UKuroLoggingLibraryLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
