using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIEventSystemActor")]
[UnrealStructLayout(1048, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1048)]
public class ALGUIEventSystemActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIEventSystemActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_EventSystem;

	public unsafe ULGUIEventSystem? EventSystem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUIEventSystem>((void**)(NativePtr + __PropertyOffset_EventSystem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_EventSystem), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ALGUIEventSystemActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ALGUIEventSystemActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void PreDestroy()
	{
		__PreDestroy_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PreDestroy_Internal(nint @this);

	static ALGUIEventSystemActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIEventSystemActor");
	}

	protected ALGUIEventSystemActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
