using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/XeFGBlueprint.XeFGBlueprintLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UXeFGBlueprintLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/XeFGBlueprint.XeFGBlueprintLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UXeFGBlueprintLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UXeFGBlueprintLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsXeFGSupported();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IfRelaunchRequiredByXeFG();

	static UXeFGBlueprintLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/XeFGBlueprint.XeFGBlueprintLibrary");
	}

	protected UXeFGBlueprintLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
