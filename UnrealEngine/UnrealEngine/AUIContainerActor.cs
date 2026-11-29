using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIContainerActor")]
[UnrealStructLayout(1672, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1672)]
public class AUIContainerActor : AUIBaseActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIContainerActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_UIItem;

	public unsafe UUIItem? UIItem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UUIItem>((void**)(NativePtr + __PropertyOffset_UIItem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_UIItem), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AUIContainerActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AUIContainerActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static AUIContainerActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIContainerActor");
	}

	protected AUIContainerActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
