using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Texture")]
[UnrealStructLayout(4112, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 4112)]
public abstract class UTexture : UStreamableRenderAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.Texture";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LightingGuid;

	internal static int __PropertyOffset_LODBias;

	internal static int __PropertyOffset_IsCreateAsync;

	internal static int __PropertyOffset_IsForceKeepMipsData;

	internal static int __PropertyOffset_LODGroup;

	internal static int __PropertyOffset_bKuroScaleSizeFitForCompression;

	internal static int __PropertyOffset_SRGB;

	internal static byte __PropertyMask_SRGB;

	internal static int __PropertyOffset_bNoTiling;

	internal static byte __PropertyMask_bNoTiling;

	internal static int __PropertyOffset_VirtualTextureStreaming;

	internal static byte __PropertyMask_VirtualTextureStreaming;

	internal static int __PropertyOffset_CompressionYCoCg;

	internal static byte __PropertyMask_CompressionYCoCg;

	internal static int __PropertyOffset_bNotCreateResource;

	internal static byte __PropertyMask_bNotCreateResource;

	internal static int __PropertyOffset_bNotOfflineProcessed;

	internal static byte __PropertyMask_bNotOfflineProcessed;

	internal static int __PropertyOffset_bAsyncResourceReleaseHasBeenStarted;

	internal static byte __PropertyMask_bAsyncResourceReleaseHasBeenStarted;

	public unsafe FGuid LightingGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_LightingGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_LightingGuid) = value;
		}
	}

	public unsafe int LODBias
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LODBias);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LODBias) = value;
		}
	}

	public unsafe bool IsCreateAsync
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsCreateAsync);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsCreateAsync) = value;
		}
	}

	public unsafe bool IsForceKeepMipsData
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsForceKeepMipsData);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsForceKeepMipsData) = value;
		}
	}

	public unsafe TEnumAsByte<TextureGroup> LODGroup
	{
		get
		{
			return *(TEnumAsByte<TextureGroup>*)(NativePtr + __PropertyOffset_LODGroup);
		}
		set
		{
			*(TEnumAsByte<TextureGroup>*)(NativePtr + __PropertyOffset_LODGroup) = value;
		}
	}

	public unsafe bool bKuroScaleSizeFitForCompression
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bKuroScaleSizeFitForCompression);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bKuroScaleSizeFitForCompression) = value;
		}
	}

	public unsafe bool SRGB
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_SRGB) & __PropertyMask_SRGB) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_SRGB) = (byte)((*(byte*)(NativePtr + __PropertyOffset_SRGB) & ~__PropertyMask_SRGB) | (value ? __PropertyMask_SRGB : 0));
		}
	}

	public unsafe bool bNoTiling
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNoTiling) & __PropertyMask_bNoTiling) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNoTiling) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNoTiling) & ~__PropertyMask_bNoTiling) | (value ? __PropertyMask_bNoTiling : 0));
		}
	}

	public unsafe bool VirtualTextureStreaming
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_VirtualTextureStreaming) & __PropertyMask_VirtualTextureStreaming) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_VirtualTextureStreaming) = (byte)((*(byte*)(NativePtr + __PropertyOffset_VirtualTextureStreaming) & ~__PropertyMask_VirtualTextureStreaming) | (value ? __PropertyMask_VirtualTextureStreaming : 0));
		}
	}

	public unsafe bool CompressionYCoCg
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_CompressionYCoCg) & __PropertyMask_CompressionYCoCg) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_CompressionYCoCg) = (byte)((*(byte*)(NativePtr + __PropertyOffset_CompressionYCoCg) & ~__PropertyMask_CompressionYCoCg) | (value ? __PropertyMask_CompressionYCoCg : 0));
		}
	}

	public unsafe bool bNotCreateResource
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNotCreateResource) & __PropertyMask_bNotCreateResource) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNotCreateResource) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNotCreateResource) & ~__PropertyMask_bNotCreateResource) | (value ? __PropertyMask_bNotCreateResource : 0));
		}
	}

	public unsafe bool bNotOfflineProcessed
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNotOfflineProcessed) & __PropertyMask_bNotOfflineProcessed) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNotOfflineProcessed) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNotOfflineProcessed) & ~__PropertyMask_bNotOfflineProcessed) | (value ? __PropertyMask_bNotOfflineProcessed : 0));
		}
	}

	public unsafe bool bAsyncResourceReleaseHasBeenStarted
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAsyncResourceReleaseHasBeenStarted) & __PropertyMask_bAsyncResourceReleaseHasBeenStarted) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAsyncResourceReleaseHasBeenStarted) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAsyncResourceReleaseHasBeenStarted) & ~__PropertyMask_bAsyncResourceReleaseHasBeenStarted) | (value ? __PropertyMask_bAsyncResourceReleaseHasBeenStarted : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UTexture()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Texture");
	}

	protected UTexture()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UTexture(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
