using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UISprite")]
[UnrealStructLayout(2304, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2304)]
public class UUISprite : UUISpriteBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UISprite";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_type;

	internal static int __PropertyOffset_fillMethod;

	internal static int __PropertyOffset_fillOrigin;

	internal static int __PropertyOffset_fillDirectionFlip;

	internal static int __PropertyOffset_fillAmount;

	internal static int __PropertyOffset_hideHeadAtEndAndTailAtStart;

	internal static int __PropertyOffset_bTileAutoFit;

	internal static int __PropertyOffset_clampEdge;

	internal static int __PropertyOffset_tileX;

	internal static int __PropertyOffset_tileY;

	internal static int __PropertyOffset_offsetX;

	internal static int __PropertyOffset_offsetY;

	internal static int __PropertyOffset_HistoryCustomMaterial;

	public unsafe UISpriteType type
	{
		get
		{
			return *(UISpriteType*)(NativePtr + __PropertyOffset_type);
		}
		set
		{
			*(UISpriteType*)(NativePtr + __PropertyOffset_type) = value;
		}
	}

	public unsafe UISpriteFillMethod fillMethod
	{
		get
		{
			return *(UISpriteFillMethod*)(NativePtr + __PropertyOffset_fillMethod);
		}
		set
		{
			*(UISpriteFillMethod*)(NativePtr + __PropertyOffset_fillMethod) = value;
		}
	}

	public unsafe byte fillOrigin
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_fillOrigin);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_fillOrigin) = value;
		}
	}

	public unsafe bool fillDirectionFlip
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_fillDirectionFlip);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_fillDirectionFlip) = value;
		}
	}

	public unsafe float fillAmount
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_fillAmount);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_fillAmount) = value;
		}
	}

	public unsafe bool hideHeadAtEndAndTailAtStart
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_hideHeadAtEndAndTailAtStart);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_hideHeadAtEndAndTailAtStart) = value;
		}
	}

	public unsafe bool bTileAutoFit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bTileAutoFit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bTileAutoFit) = value;
		}
	}

	public unsafe float clampEdge
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_clampEdge);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_clampEdge) = value;
		}
	}

	public unsafe float tileX
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_tileX);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_tileX) = value;
		}
	}

	public unsafe float tileY
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_tileY);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_tileY) = value;
		}
	}

	public unsafe float offsetX
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_offsetX);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_offsetX) = value;
		}
	}

	public unsafe float offsetY
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_offsetY);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_offsetY) = value;
		}
	}

	public unsafe UMaterialInterface? HistoryCustomMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_HistoryCustomMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_HistoryCustomMaterial), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUISprite()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUISprite(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetTileY(float newValue)
	{
		__SetTileY_Internal(NativePtr, newValue);
	}

	public void SetTileX(float newValue)
	{
		__SetTileX_Internal(NativePtr, newValue);
	}

	public void SetTileOffset(in FLinearColor In)
	{
		__SetTileOffset_Internal(NativePtr, in In);
	}

	public void SetSpriteType(UISpriteType newType)
	{
		__SetSpriteType_Internal(NativePtr, newType);
	}

	public void SetOffsetY(float newValue)
	{
		__SetOffsetY_Internal(NativePtr, newValue);
	}

	public void SetOffsetX(float newValue)
	{
		__SetOffsetX_Internal(NativePtr, newValue);
	}

	public void SetFillOrigin(byte newValue)
	{
		__SetFillOrigin_Internal(NativePtr, newValue);
	}

	public void SetFillMethod(UISpriteFillMethod newValue)
	{
		__SetFillMethod_Internal(NativePtr, newValue);
	}

	public void SetFillDirectionFlip(bool newValue)
	{
		__SetFillDirectionFlip_Internal(NativePtr, newValue);
	}

	public void SetFillAmount(float newValue)
	{
		__SetFillAmount_Internal(NativePtr, newValue);
	}

	public UISpriteType GetSpriteType()
	{
		return __GetSpriteType_Internal(NativePtr);
	}

	public byte GetFillOrigin()
	{
		return __GetFillOrigin_Internal(NativePtr);
	}

	public UISpriteFillMethod GetFillMethod()
	{
		return __GetFillMethod_Internal(NativePtr);
	}

	public bool GetFillDirectionFlip()
	{
		return __GetFillDirectionFlip_Internal(NativePtr);
	}

	public float GetFillAmount()
	{
		return __GetFillAmount_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTileY_Internal(nint @this, float newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTileX_Internal(nint @this, float newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTileOffset_Internal(nint @this, in FLinearColor In);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSpriteType_Internal(nint @this, UISpriteType newType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOffsetY_Internal(nint @this, float newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOffsetX_Internal(nint @this, float newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFillOrigin_Internal(nint @this, byte newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFillMethod_Internal(nint @this, UISpriteFillMethod newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFillDirectionFlip_Internal(nint @this, bool newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFillAmount_Internal(nint @this, float newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern UISpriteType __GetSpriteType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern byte __GetFillOrigin_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern UISpriteFillMethod __GetFillMethod_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetFillDirectionFlip_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFillAmount_Internal(nint @this);

	static UUISprite()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UISprite");
	}

	protected UUISprite(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
