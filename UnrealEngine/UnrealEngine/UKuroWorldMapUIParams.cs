using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.KuroWorldMapUIParams")]
[UnrealStructLayout(232, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 232)]
public class UKuroWorldMapUIParams : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.KuroWorldMapUIParams";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MarkMenuRectSize;

	internal static int __PropertyOffset_FocusMark_AnchoredPosition;

	internal static int __PropertyOffset_TweenTime;

	internal static int __PropertyOffset_TweenTypeEase;

	internal static int __PropertyOffset_GamePadTweenTime;

	internal static int __PropertyOffset_GamePadMoveSpeed;

	public unsafe int MarkMenuRectSize
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MarkMenuRectSize);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MarkMenuRectSize) = value;
		}
	}

	public unsafe FVector2D FocusMark_AnchoredPosition
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_FocusMark_AnchoredPosition);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_FocusMark_AnchoredPosition) = value;
		}
	}

	public unsafe float TweenTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TweenTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TweenTime) = value;
		}
	}

	public unsafe LTweenEase TweenTypeEase
	{
		get
		{
			return *(LTweenEase*)(NativePtr + __PropertyOffset_TweenTypeEase);
		}
		set
		{
			*(LTweenEase*)(NativePtr + __PropertyOffset_TweenTypeEase) = value;
		}
	}

	public unsafe float GamePadTweenTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GamePadTweenTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GamePadTweenTime) = value;
		}
	}

	public unsafe float GamePadMoveSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GamePadMoveSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GamePadMoveSpeed) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroWorldMapUIParams()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroWorldMapUIParams(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroWorldMapUIParams()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.KuroWorldMapUIParams");
	}

	protected UKuroWorldMapUIParams(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
