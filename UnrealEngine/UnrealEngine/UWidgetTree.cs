using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.WidgetTree")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 72)]
public class UWidgetTree : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.WidgetTree";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RootWidget;

	public unsafe UWidget? RootWidget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UWidget>((void**)(NativePtr + __PropertyOffset_RootWidget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RootWidget), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UWidgetTree()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UWidgetTree(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UWidgetTree()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.WidgetTree");
	}

	protected UWidgetTree(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
