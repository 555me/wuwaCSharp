using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UITextActor")]
[UnrealStructLayout(1672, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1672)]
public class AUITextActor : AUIBaseActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UITextActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_UIText;

	public unsafe UUIText? UIText
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UUIText>((void**)(NativePtr + __PropertyOffset_UIText));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_UIText), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AUITextActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AUITextActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static AUITextActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UITextActor");
	}

	protected AUITextActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
