using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIEffectShadow")]
[UnrealStructLayout(296, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 296)]
public class UUIEffectShadow : UUIGeometryModifierWithRenderableBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIEffectShadow";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_shadowColor;

	internal static int __PropertyOffset_multiplySourceAlpha;

	internal static int __PropertyOffset_shadowOffset;

	public unsafe FColor shadowColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_shadowColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_shadowColor) = value;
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

	public unsafe FVector2D shadowOffset
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_shadowOffset);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_shadowOffset) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIEffectShadow()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIEffectShadow(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetShadowOffset(FVector2D newOffset)
	{
		__SetShadowOffset_Internal(NativePtr, newOffset);
	}

	public void SetShadowColor(FColor newColor)
	{
		__SetShadowColor_Internal(NativePtr, newColor);
	}

	public FVector2D GetShadowOffset()
	{
		return __GetShadowOffset_Internal(NativePtr);
	}

	public FColor GetShadowColor()
	{
		return __GetShadowColor_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShadowOffset_Internal(nint @this, FVector2D newOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShadowColor_Internal(nint @this, FColor newColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetShadowOffset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor __GetShadowColor_Internal(nint @this);

	static UUIEffectShadow()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIEffectShadow");
	}

	protected UUIEffectShadow(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
