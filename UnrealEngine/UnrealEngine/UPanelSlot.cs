using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.PanelSlot")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 64)]
public class UPanelSlot : UVisual, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.PanelSlot";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Parent;

	internal static int __PropertyOffset_Content;

	public unsafe UPanelWidget? Parent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPanelWidget>((void**)(NativePtr + __PropertyOffset_Parent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Parent), value);
		}
	}

	public unsafe UWidget? Content
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UWidget>((void**)(NativePtr + __PropertyOffset_Content));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Content), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UPanelSlot()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UPanelSlot(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UPanelSlot()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.PanelSlot");
	}

	protected UPanelSlot(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
