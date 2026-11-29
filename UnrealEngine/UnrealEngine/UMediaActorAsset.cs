#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.MediaActorAsset")]
[UnrealStructLayout(112, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 112)]
public class UMediaActorAsset : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.MediaActorAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MediaPlayerArray;

	private TArray<UMediaPlayer>? _MediaPlayerArray;

	internal static int __PropertyOffset_MediaTextureArray;

	private TArray<UMediaTexture>? _MediaTextureArray;

	public TArray<UMediaPlayer> MediaPlayerArray
	{
		get
		{
			FastCheckIsValid();
			return _MediaPlayerArray ?? (_MediaPlayerArray = new TArray<UMediaPlayer>(NativePtr + __PropertyOffset_MediaPlayerArray, this));
		}
		set
		{
			MediaPlayerArray.CopyAssign(value);
		}
	}

	public TArray<UMediaTexture> MediaTextureArray
	{
		get
		{
			FastCheckIsValid();
			return _MediaTextureArray ?? (_MediaTextureArray = new TArray<UMediaTexture>(NativePtr + __PropertyOffset_MediaTextureArray, this));
		}
		set
		{
			MediaTextureArray.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMediaActorAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMediaActorAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMediaActorAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.MediaActorAsset");
	}

	protected UMediaActorAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
