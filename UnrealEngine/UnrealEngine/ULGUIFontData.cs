#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIFontData")]
[UnrealStructLayout(1304, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1304)]
public class ULGUIFontData : ULGUIFontData_BaseObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIFontData";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CurrentMainCulture;

	internal static int __PropertyOffset_fontFilePath;

	internal static int __PropertyOffset_useRelativeFilePath;

	internal static int __PropertyOffset_useExternalFileOrEmbedInToUAsset;

	internal static int __PropertyOffset_fontFace;

	internal static int __PropertyOffset_fixedVerticalOffset;

	internal static int __PropertyOffset_italicAngle;

	internal static int __PropertyOffset_boldRatio;

	internal static int __PropertyOffset_boldDrawNum;

	internal static int __PropertyOffset_packingTag;

	internal static int __PropertyOffset_texture;

	internal static int __PropertyOffset_ThDict;

	internal static int __PropertyOffset_CachedThDict;

	internal static int __PropertyOffset_bMMapMode;

	internal static int __PropertyOffset_renderTextArray;

	private TArray<TWeakObjectPtr<UUIText>>? _renderTextArray;

	internal static int __PropertyOffset_fontBinaryArray;

	private TArray<byte>? _fontBinaryArray;

	internal static int __PropertyOffset_tempFontBinaryArray;

	private TArray<byte>? _tempFontBinaryArray;

	public unsafe Culture CurrentMainCulture
	{
		get
		{
			return *(Culture*)(NativePtr + __PropertyOffset_CurrentMainCulture);
		}
		set
		{
			*(Culture*)(NativePtr + __PropertyOffset_CurrentMainCulture) = value;
		}
	}

	public unsafe string fontFilePath
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_fontFilePath));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_fontFilePath), value);
		}
	}

	public unsafe bool useRelativeFilePath
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_useRelativeFilePath);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_useRelativeFilePath) = value;
		}
	}

	public unsafe bool useExternalFileOrEmbedInToUAsset
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_useExternalFileOrEmbedInToUAsset);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_useExternalFileOrEmbedInToUAsset) = value;
		}
	}

	public unsafe int fontFace
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_fontFace);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_fontFace) = value;
		}
	}

	public unsafe float fixedVerticalOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_fixedVerticalOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_fixedVerticalOffset) = value;
		}
	}

	public unsafe float italicAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_italicAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_italicAngle) = value;
		}
	}

	public unsafe float boldRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_boldRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_boldRatio) = value;
		}
	}

	public unsafe int boldDrawNum
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_boldDrawNum);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_boldDrawNum) = value;
		}
	}

	public unsafe FName packingTag
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_packingTag);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_packingTag) = value;
		}
	}

	public unsafe UTexture2D? texture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_texture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_texture), value);
		}
	}

	public unsafe UDataTable? ThDict
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(NativePtr + __PropertyOffset_ThDict));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ThDict), value);
		}
	}

	public unsafe UDataTable? CachedThDict
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(NativePtr + __PropertyOffset_CachedThDict));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CachedThDict), value);
		}
	}

	public unsafe bool bMMapMode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMMapMode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMMapMode) = value;
		}
	}

	public TArray<TWeakObjectPtr<UUIText>> renderTextArray
	{
		get
		{
			FastCheckIsValid();
			return _renderTextArray ?? (_renderTextArray = new TArray<TWeakObjectPtr<UUIText>>(NativePtr + __PropertyOffset_renderTextArray, this));
		}
		set
		{
			renderTextArray.CopyAssign(value);
		}
	}

	public TArray<byte> fontBinaryArray
	{
		get
		{
			FastCheckIsValid();
			return _fontBinaryArray ?? (_fontBinaryArray = new TArray<byte>(NativePtr + __PropertyOffset_fontBinaryArray, this));
		}
		set
		{
			fontBinaryArray.CopyAssign(value);
		}
	}

	public TArray<byte> tempFontBinaryArray
	{
		get
		{
			FastCheckIsValid();
			return _tempFontBinaryArray ?? (_tempFontBinaryArray = new TArray<byte>(NativePtr + __PropertyOffset_tempFontBinaryArray, this));
		}
		set
		{
			tempFontBinaryArray.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUIFontData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUIFontData(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetAllFontCurrentCulture(Culture newCulture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RebuildAllFontText();

	public int GetUsedRectNum()
	{
		return __GetUsedRectNum_Internal(NativePtr);
	}

	public int GetTobeClearNum()
	{
		return __GetTobeClearNum_Internal(NativePtr);
	}

	public int GetFreeRectNum()
	{
		return __GetFreeRectNum_Internal(NativePtr);
	}

	public UTexture2D? GetFontTexture()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture2D>(__GetFontTexture_Internal(NativePtr));
	}

	public static TArray<ULGUIFontData> GetFonts()
	{
		return new TArray<ULGUIFontData>(__GetFonts_Internal(), null);
	}

	public unsafe string GetFontPath()
	{
		return FString.ToStringAndDeleteNativePtr(__GetFontPath_Internal(NativePtr));
	}

	public static ULGUIFontData? GetDefaultFont()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIFontData>(__GetDefaultFont_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern EUILanguageType GetCurrentLanguageType();

	public int GetCharMapSize()
	{
		return __GetCharMapSize_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetUsedRectNum_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetTobeClearNum_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetFreeRectNum_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetFontTexture_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetFonts_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetFontPath_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDefaultFont_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetCharMapSize_Internal(nint @this);

	static ULGUIFontData()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIFontData");
	}

	protected ULGUIFontData(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
