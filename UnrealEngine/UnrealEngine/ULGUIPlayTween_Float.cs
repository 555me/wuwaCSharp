using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIPlayTween_Float")]
[UnrealStructLayout(224, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 224)]
public class ULGUIPlayTween_Float : ULGUIPlayTween, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIPlayTween_Float";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_from;

	internal static int __PropertyOffset_to;

	public unsafe float from
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_from);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_from) = value;
		}
	}

	public unsafe float to
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_to);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_to) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUIPlayTween_Float()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUIPlayTween_Float(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULGUIPlayTween_Float()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIPlayTween_Float");
	}

	protected ULGUIPlayTween_Float(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
