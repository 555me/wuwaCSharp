using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.BrushComponent")]
[UnrealStructLayout(1680, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1680)]
public class UBrushComponent : UPrimitiveComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.BrushComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BrushBodySetup;

	public unsafe UBodySetup? BrushBodySetup
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBodySetup>((void**)(NativePtr + __PropertyOffset_BrushBodySetup));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BrushBodySetup), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBrushComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBrushComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UBrushComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.BrushComponent");
	}

	protected UBrushComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
