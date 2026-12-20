#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI_TexturePackerImporter.LGUITexturePackerSpriteData")]
[UnrealStructLayout(288, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 288)]
public class ULGUITexturePackerSpriteData : ULGUISpriteData_BaseObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI_TexturePackerImporter.LGUITexturePackerSpriteData";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BorderLeft;

	internal static int __PropertyOffset_BorderRight;

	internal static int __PropertyOffset_BorderTop;

	internal static int __PropertyOffset_BorderBottom;

	internal static int __PropertyOffset_StartLeft;

	internal static int __PropertyOffset_EndRight;

	internal static int __PropertyOffset_EndTop;

	internal static int __PropertyOffset_StartBottom;

	internal static int __PropertyOffset_BorderHorizontalArray;

	private TArray<ushort>? _BorderHorizontalArray;

	internal static int __PropertyOffset_BorderVerticalArray;

	private TArray<ushort>? _BorderVerticalArray;

	internal static int __PropertyOffset_CustomUVOffsetX;

	internal static int __PropertyOffset_CustomUVOffsetY;

	internal static int __PropertyOffset_AtlasTexture;

	internal static int __PropertyOffset_Texture2D;

	internal static int __PropertyOffset_CacheSpriteInfo;

	private FLGUISpriteInfo? _CacheSpriteInfo;

	internal static int __PropertyOffset_Version;

	public unsafe ushort BorderLeft
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_BorderLeft);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_BorderLeft) = value;
		}
	}

	public unsafe ushort BorderRight
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_BorderRight);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_BorderRight) = value;
		}
	}

	public unsafe ushort BorderTop
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_BorderTop);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_BorderTop) = value;
		}
	}

	public unsafe ushort BorderBottom
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_BorderBottom);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_BorderBottom) = value;
		}
	}

	public unsafe ushort StartLeft
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_StartLeft);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_StartLeft) = value;
		}
	}

	public unsafe ushort EndRight
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_EndRight);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_EndRight) = value;
		}
	}

	public unsafe ushort EndTop
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_EndTop);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_EndTop) = value;
		}
	}

	public unsafe ushort StartBottom
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_StartBottom);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_StartBottom) = value;
		}
	}

	public TArray<ushort> BorderHorizontalArray
	{
		get
		{
			FastCheckIsValid();
			return _BorderHorizontalArray ?? (_BorderHorizontalArray = new TArray<ushort>(NativePtr + __PropertyOffset_BorderHorizontalArray, this));
		}
		set
		{
			BorderHorizontalArray.CopyAssign(value);
		}
	}

	public TArray<ushort> BorderVerticalArray
	{
		get
		{
			FastCheckIsValid();
			return _BorderVerticalArray ?? (_BorderVerticalArray = new TArray<ushort>(NativePtr + __PropertyOffset_BorderVerticalArray, this));
		}
		set
		{
			BorderVerticalArray.CopyAssign(value);
		}
	}

	public unsafe float CustomUVOffsetX
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CustomUVOffsetX);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CustomUVOffsetX) = value;
		}
	}

	public unsafe float CustomUVOffsetY
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CustomUVOffsetY);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CustomUVOffsetY) = value;
		}
	}

	public unsafe UTexture2D? AtlasTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_AtlasTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AtlasTexture), value);
		}
	}

	public unsafe UTexture2D? Texture2D
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_Texture2D));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Texture2D), value);
		}
	}

	public FLGUISpriteInfo CacheSpriteInfo
	{
		get
		{
			FastCheckIsValid();
			return _CacheSpriteInfo ?? (_CacheSpriteInfo = new FLGUISpriteInfo(NativePtr + __PropertyOffset_CacheSpriteInfo, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FLGUISpriteInfo.StaticStruct(), NativePtr + __PropertyOffset_CacheSpriteInfo, value.NativePtr);
		}
	}

	public unsafe short Version
	{
		get
		{
			return *(short*)(NativePtr + __PropertyOffset_Version);
		}
		set
		{
			*(short*)(NativePtr + __PropertyOffset_Version) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUITexturePackerSpriteData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUITexturePackerSpriteData(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULGUITexturePackerSpriteData()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI_TexturePackerImporter.LGUITexturePackerSpriteData");
	}

	protected ULGUITexturePackerSpriteData(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
