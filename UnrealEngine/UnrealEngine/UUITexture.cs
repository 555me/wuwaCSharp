#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UITexture")]
[UnrealStructLayout(2528, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2528)]
public class UUITexture : UUITextureBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UITexture";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_type;

	internal static int __PropertyOffset_spriteData;

	private FLGUISpriteInfo? _spriteData;

	internal static int __PropertyOffset_uvRect;

	internal static int __PropertyOffset_fillMethod;

	internal static int __PropertyOffset_fillOrigin;

	internal static int __PropertyOffset_fillDirectionFlip;

	internal static int __PropertyOffset_fillAmount;

	internal static int __PropertyOffset_bTileAutoFit;

	internal static int __PropertyOffset_clampEdge;

	internal static int __PropertyOffset_tileX;

	internal static int __PropertyOffset_tileY;

	internal static int __PropertyOffset_offsetX;

	internal static int __PropertyOffset_offsetY;

	internal static int __PropertyOffset_HistoryCustomMaterial;

	internal static int __PropertyOffset_bIsFrameAnimate;

	internal static int __PropertyOffset_bUseFrameSize;

	internal static int __PropertyOffset_FrameAnimateRows;

	internal static int __PropertyOffset_FrameAnimateColumn;

	internal static int __PropertyOffset_CurFrame;

	internal static int __PropertyOffset_FrameSize;

	internal static int __PropertyOffset_DynamicAtlasTexture;

	public unsafe UITextureType type
	{
		get
		{
			return *(UITextureType*)(NativePtr + __PropertyOffset_type);
		}
		set
		{
			*(UITextureType*)(NativePtr + __PropertyOffset_type) = value;
		}
	}

	public FLGUISpriteInfo spriteData
	{
		get
		{
			FastCheckIsValid();
			return _spriteData ?? (_spriteData = new FLGUISpriteInfo(NativePtr + __PropertyOffset_spriteData, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FLGUISpriteInfo.StaticStruct(), NativePtr + __PropertyOffset_spriteData, value.NativePtr);
		}
	}

	public unsafe FVector4 uvRect
	{
		get
		{
			return *(FVector4*)(NativePtr + __PropertyOffset_uvRect);
		}
		set
		{
			*(FVector4*)(NativePtr + __PropertyOffset_uvRect) = value;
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

	public unsafe bool bIsFrameAnimate
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsFrameAnimate);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsFrameAnimate) = value;
		}
	}

	public unsafe bool bUseFrameSize
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseFrameSize);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseFrameSize) = value;
		}
	}

	public unsafe int FrameAnimateRows
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_FrameAnimateRows);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_FrameAnimateRows) = value;
		}
	}

	public unsafe int FrameAnimateColumn
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_FrameAnimateColumn);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_FrameAnimateColumn) = value;
		}
	}

	public unsafe float CurFrame
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurFrame);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurFrame) = value;
		}
	}

	public unsafe FVector2D FrameSize
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_FrameSize);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_FrameSize) = value;
		}
	}

	public unsafe UTexture? DynamicAtlasTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_DynamicAtlasTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DynamicAtlasTexture), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUITexture()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUITexture(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void SetUVRect(FVector4 newUVRect)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = newUVRect;
		__SetUVRect_Internal(NativePtr, in reference);
	}

	public void SetTextureType(UITextureType newType)
	{
		__SetTextureType_Internal(NativePtr, newType);
	}

	public void SetSpriteData(FLGUISpriteInfo? newSpriteData)
	{
		__SetSpriteData_Internal(NativePtr, (newSpriteData ?? new FLGUISpriteInfo()).NativePtr);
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

	public void SetCurFrame(float newCurFrame)
	{
		__SetCurFrame_Internal(NativePtr, newCurFrame);
	}

	public FVector4 GetUVRect()
	{
		return __GetUVRect_Internal(NativePtr);
	}

	public UITextureType GetTextureType()
	{
		return __GetTextureType_Internal(NativePtr);
	}

	public FLGUISpriteInfo GetSpriteData()
	{
		return new FLGUISpriteInfo(__GetSpriteData_Internal(NativePtr), null);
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
	private static extern void __SetUVRect_Internal(nint @this, in FVector4 newUVRect);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTextureType_Internal(nint @this, UITextureType newType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSpriteData_Internal(nint @this, nint newSpriteData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFillOrigin_Internal(nint @this, byte newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFillMethod_Internal(nint @this, UISpriteFillMethod newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFillDirectionFlip_Internal(nint @this, bool newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFillAmount_Internal(nint @this, float newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCurFrame_Internal(nint @this, float newCurFrame);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 __GetUVRect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern UITextureType __GetTextureType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSpriteData_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern byte __GetFillOrigin_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern UISpriteFillMethod __GetFillMethod_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetFillDirectionFlip_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFillAmount_Internal(nint @this);

	static UUITexture()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UITexture");
	}

	protected UUITexture(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
