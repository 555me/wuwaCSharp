using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIPlayTween_Int")]
[UnrealStructLayout(224, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 224)]
public class ULGUIPlayTween_Int : ULGUIPlayTween, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIPlayTween_Int";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_from;

	internal static int __PropertyOffset_to;

	public unsafe int from
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_from);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_from) = value;
		}
	}

	public unsafe int to
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_to);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_to) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUIPlayTween_Int()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUIPlayTween_Int(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULGUIPlayTween_Int()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIPlayTween_Int");
	}

	protected ULGUIPlayTween_Int(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
