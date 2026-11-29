using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SharpherealTest.SharpherealTestSimpleClassDerived")]
[UnrealStructLayout(96, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 96)]
public class USharpherealTestSimpleClassDerived : USharpherealTestSimpleClass, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestSimpleClassDerived";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USharpherealTestSimpleClassDerived()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USharpherealTestSimpleClassDerived(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static USharpherealTestSimpleClassDerived()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SharpherealTest.SharpherealTestSimpleClassDerived");
	}

	protected USharpherealTestSimpleClassDerived(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
