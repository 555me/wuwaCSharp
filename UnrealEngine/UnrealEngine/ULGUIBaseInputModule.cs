using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIBaseInputModule")]
[UnrealStructLayout(200, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 200)]
public abstract class ULGUIBaseInputModule : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIBaseInputModule";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void ClearEvent()
	{
		__ClearEvent_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearEvent_Internal(nint @this);

	static ULGUIBaseInputModule()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIBaseInputModule");
	}

	protected ULGUIBaseInputModule()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ULGUIBaseInputModule(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
