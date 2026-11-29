using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroShaderReadiness.KuroShaderReadinessLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroShaderReadinessLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroShaderReadiness.KuroShaderReadinessLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroShaderReadinessLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroShaderReadinessLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetEnabled(bool InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetEarlyCompileEnabled(bool bEnabled);

	public static void ReportRestoredFiles(in TArray<string>? CompletedFinalPaths)
	{
		__ReportRestoredFiles_Internal((CompletedFinalPaths ?? new TArray<string>()).NativePtr);
	}

	public unsafe static bool RegisterTargets(string PackageVersion, in TArray<FKuroShaderPakTarget>? Targets)
	{
		FString PackageVersion2 = FString.AllocTemp(PackageVersion);
		bool result = __RegisterTargets_Internal(in PackageVersion2, (Targets ?? new TArray<FKuroShaderPakTarget>()).NativePtr);
		FString.NativeDestruct(&PackageVersion2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsEnabled();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern EKuroShaderReadinessState GetState();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Cancel();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReportRestoredFiles_Internal(nint CompletedFinalPaths);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RegisterTargets_Internal(in FString PackageVersion, nint Targets);

	static UKuroShaderReadinessLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroShaderReadiness.KuroShaderReadinessLibrary");
	}

	protected UKuroShaderReadinessLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
