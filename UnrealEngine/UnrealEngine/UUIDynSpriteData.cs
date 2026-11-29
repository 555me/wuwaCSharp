#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIDynSpriteData")]
[UnrealStructLayout(240, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 240)]
public class UUIDynSpriteData : ULGUISpriteData_BaseObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIDynSpriteData";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DynAtlasTexture;

	internal static int __PropertyOffset_SpriteInfo;

	private FLGUISpriteInfo? _SpriteInfo;

	internal static int __PropertyOffset_OriginSpritePath;

	private FSoftObjectPath? _OriginSpritePath;

	internal static int __PropertyOffset_CustomUVOffsetX;

	internal static int __PropertyOffset_CustomUVOffsetY;

	public unsafe UTexture2D? DynAtlasTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_DynAtlasTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DynAtlasTexture), value);
		}
	}

	public FLGUISpriteInfo SpriteInfo
	{
		get
		{
			FastCheckIsValid();
			return _SpriteInfo ?? (_SpriteInfo = new FLGUISpriteInfo(NativePtr + __PropertyOffset_SpriteInfo, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FLGUISpriteInfo.StaticStruct(), NativePtr + __PropertyOffset_SpriteInfo, value.NativePtr);
		}
	}

	public FSoftObjectPath OriginSpritePath
	{
		get
		{
			FastCheckIsValid();
			return _OriginSpritePath ?? (_OriginSpritePath = new FSoftObjectPath(NativePtr + __PropertyOffset_OriginSpritePath, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), NativePtr + __PropertyOffset_OriginSpritePath, value.NativePtr);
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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIDynSpriteData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIDynSpriteData(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UUIDynSpriteData()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIDynSpriteData");
	}

	protected UUIDynSpriteData(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
