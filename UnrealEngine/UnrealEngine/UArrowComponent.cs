using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.ArrowComponent")]
[UnrealStructLayout(1664, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1664)]
public class UArrowComponent : UPrimitiveComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.ArrowComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ArrowColor;

	internal static int __PropertyOffset_ArrowSize;

	internal static int __PropertyOffset_ArrowLength;

	internal static int __PropertyOffset_ScreenSize;

	internal static int __PropertyOffset_bIsScreenSizeScaled;

	internal static byte __PropertyMask_bIsScreenSizeScaled;

	internal static int __PropertyOffset_bTreatAsASprite;

	internal static byte __PropertyMask_bTreatAsASprite;

	public unsafe FColor ArrowColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_ArrowColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_ArrowColor) = value;
		}
	}

	public unsafe float ArrowSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ArrowSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ArrowSize) = value;
		}
	}

	public unsafe float ArrowLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ArrowLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ArrowLength) = value;
		}
	}

	public unsafe float ScreenSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScreenSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScreenSize) = value;
		}
	}

	public unsafe bool bIsScreenSizeScaled
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsScreenSizeScaled) & __PropertyMask_bIsScreenSizeScaled) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsScreenSizeScaled) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsScreenSizeScaled) & ~__PropertyMask_bIsScreenSizeScaled) | (value ? __PropertyMask_bIsScreenSizeScaled : 0));
		}
	}

	public unsafe bool bTreatAsASprite
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTreatAsASprite) & __PropertyMask_bTreatAsASprite) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTreatAsASprite) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTreatAsASprite) & ~__PropertyMask_bTreatAsASprite) | (value ? __PropertyMask_bTreatAsASprite : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UArrowComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UArrowComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetArrowColor(FLinearColor NewColor)
	{
		__SetArrowColor_Internal(NativePtr, NewColor);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetArrowColor_Internal(nint @this, FLinearColor NewColor);

	static UArrowComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.ArrowComponent");
	}

	protected UArrowComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
