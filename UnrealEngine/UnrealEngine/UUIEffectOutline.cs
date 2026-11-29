using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIEffectOutline")]
[UnrealStructLayout(296, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 296)]
public class UUIEffectOutline : UUIGeometryModifierWithRenderableBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIEffectOutline";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_outlineColor;

	internal static int __PropertyOffset_outlineSize;

	internal static int __PropertyOffset_multiplySourceAlpha;

	internal static int __PropertyOffset_use8Direction;

	public unsafe FColor outlineColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_outlineColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_outlineColor) = value;
		}
	}

	public unsafe FVector2D outlineSize
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_outlineSize);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_outlineSize) = value;
		}
	}

	public unsafe bool multiplySourceAlpha
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_multiplySourceAlpha);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_multiplySourceAlpha) = value;
		}
	}

	public unsafe bool use8Direction
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_use8Direction);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_use8Direction) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIEffectOutline()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIEffectOutline(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetUse8Direction(bool newValue)
	{
		__SetUse8Direction_Internal(NativePtr, newValue);
	}

	public void SetOutlineSize(FVector2D newSize)
	{
		__SetOutlineSize_Internal(NativePtr, newSize);
	}

	public void SetOutlineColor(FColor newColor)
	{
		__SetOutlineColor_Internal(NativePtr, newColor);
	}

	public bool GetUse8Direction()
	{
		return __GetUse8Direction_Internal(NativePtr);
	}

	public FVector2D GetOutlineSize()
	{
		return __GetOutlineSize_Internal(NativePtr);
	}

	public FColor GetOutlineColor()
	{
		return __GetOutlineColor_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUse8Direction_Internal(nint @this, bool newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOutlineSize_Internal(nint @this, FVector2D newSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOutlineColor_Internal(nint @this, FColor newColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetUse8Direction_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetOutlineSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor __GetOutlineColor_Internal(nint @this);

	static UUIEffectOutline()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIEffectOutline");
	}

	protected UUIEffectOutline(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
