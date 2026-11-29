using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIBaseEventData")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 64)]
public class ULGUIBaseEventData : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIBaseEventData";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_selectedComponent;

	internal static int __PropertyOffset_eventType;

	public unsafe USceneComponent? selectedComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_selectedComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_selectedComponent), value);
		}
	}

	public unsafe EPointerEventType eventType
	{
		get
		{
			return *(EPointerEventType*)(NativePtr + __PropertyOffset_eventType);
		}
		set
		{
			*(EPointerEventType*)(NativePtr + __PropertyOffset_eventType) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUIBaseEventData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUIBaseEventData(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public new unsafe string ToString()
	{
		return FString.ToStringAndDeleteNativePtr(__ToString_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ToString_Internal(nint @this);

	static ULGUIBaseEventData()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIBaseEventData");
	}

	protected ULGUIBaseEventData(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
