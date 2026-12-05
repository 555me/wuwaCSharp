using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIPlayTween_Vector2")]
[UnrealStructLayout(232, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 232)]
public class ULGUIPlayTween_Vector2 : ULGUIPlayTween, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIPlayTween_Vector2";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_from;

	internal static int __PropertyOffset_to;

	public unsafe FVector2D from
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_from);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_from) = value;
		}
	}

	public unsafe FVector2D to
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_to);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_to) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUIPlayTween_Vector2()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUIPlayTween_Vector2(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULGUIPlayTween_Vector2()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIPlayTween_Vector2");
	}

	protected ULGUIPlayTween_Vector2(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
