using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIPlayTween_Vector3")]
[UnrealStructLayout(240, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 240)]
public class ULGUIPlayTween_Vector3 : ULGUIPlayTween, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIPlayTween_Vector3";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_from;

	internal static int __PropertyOffset_to;

	public unsafe FVector from
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_from);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_from) = value;
		}
	}

	public unsafe FVector to
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_to);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_to) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUIPlayTween_Vector3()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUIPlayTween_Vector3(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULGUIPlayTween_Vector3()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIPlayTween_Vector3");
	}

	protected ULGUIPlayTween_Vector3(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
