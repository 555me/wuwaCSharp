using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KRDataAnalyticsPlugin.KuroAnalyticsForCSharpLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroAnalyticsForCSharpLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KRDataAnalyticsPlugin.KuroAnalyticsForCSharpLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAnalyticsForCSharpLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAnalyticsForCSharpLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static bool Track(string EventName, string Properties, int Index = 0)
	{
		FString EventName2 = FString.AllocTemp(EventName);
		FString Properties2 = FString.AllocTemp(Properties);
		bool result = __Track_Internal(in EventName2, in Properties2, Index);
		FString.NativeDestruct(&EventName2);
		FString.NativeDestruct(&Properties2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Flush(int Index = 0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Track_Internal(in FString EventName, in FString Properties, int Index);

	static UKuroAnalyticsForCSharpLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KRDataAnalyticsPlugin.KuroAnalyticsForCSharpLibrary");
	}

	protected UKuroAnalyticsForCSharpLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
