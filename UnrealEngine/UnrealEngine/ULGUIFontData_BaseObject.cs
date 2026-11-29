using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIFontData_BaseObject")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public abstract class ULGUIFontData_BaseObject : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIFontData_BaseObject";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static ULGUIFontData_BaseObject()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIFontData_BaseObject");
	}

	protected ULGUIFontData_BaseObject()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ULGUIFontData_BaseObject(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
