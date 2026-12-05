using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroLogAnalyzer.KuroLogAnalyzerLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroLogAnalyzerLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroLogAnalyzer.KuroLogAnalyzerLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroLogAnalyzerLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroLogAnalyzerLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetEnable(bool bEnable);

	public static bool Initialize(int InVerbosity, in FLogDelegate? InLogDelegate, int InMessageMaxSize = 4096)
	{
		return __Initialize_Internal(InVerbosity, InLogDelegate?.NativePtr ?? 0, InMessageMaxSize);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Clear();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Initialize_Internal(int InVerbosity, nint InLogDelegate, int InMessageMaxSize);

	static UKuroLogAnalyzerLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroLogAnalyzer.KuroLogAnalyzerLibrary");
	}

	protected UKuroLogAnalyzerLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
