using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroFuncOpenLibrary.KuroCharacterShadowLibraryLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroCharacterShadowLibraryLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroFuncOpenLibrary.KuroCharacterShadowLibraryLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCharacterShadowLibraryLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCharacterShadowLibraryLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetR(FArrayBuffer R);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Set(FGuid Guid);

	static UKuroCharacterShadowLibraryLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroFuncOpenLibrary.KuroCharacterShadowLibraryLibrary");
	}

	protected UKuroCharacterShadowLibraryLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
