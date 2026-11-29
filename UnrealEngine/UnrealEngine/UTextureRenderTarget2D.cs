using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.TextureRenderTarget2D")]
[UnrealStructLayout(4704, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 4704)]
public class UTextureRenderTarget2D : UTextureRenderTarget, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.TextureRenderTarget2D";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SizeX;

	internal static int __PropertyOffset_SizeY;

	internal static int __PropertyOffset_ClearColor;

	internal static int __PropertyOffset_bForceLinearGamma;

	internal static byte __PropertyMask_bForceLinearGamma;

	internal static int __PropertyOffset_bHDR_DEPRECATED;

	internal static byte __PropertyMask_bHDR_DEPRECATED;

	internal static int __PropertyOffset_bGPUSharedFlag;

	internal static byte __PropertyMask_bGPUSharedFlag;

	internal static int __PropertyOffset_RenderTargetFormat;

	internal static int __PropertyOffset_bAutoGenerateMips;

	internal static byte __PropertyMask_bAutoGenerateMips;

	internal static int __PropertyOffset_OverrideFormat;

	public unsafe int SizeX
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SizeX);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SizeX) = value;
		}
	}

	public unsafe int SizeY
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SizeY);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SizeY) = value;
		}
	}

	public unsafe FLinearColor ClearColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_ClearColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_ClearColor) = value;
		}
	}

	public unsafe bool bForceLinearGamma
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceLinearGamma) & __PropertyMask_bForceLinearGamma) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceLinearGamma) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceLinearGamma) & ~__PropertyMask_bForceLinearGamma) | (value ? __PropertyMask_bForceLinearGamma : 0));
		}
	}

	public unsafe bool bHDR_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHDR_DEPRECATED) & __PropertyMask_bHDR_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHDR_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHDR_DEPRECATED) & ~__PropertyMask_bHDR_DEPRECATED) | (value ? __PropertyMask_bHDR_DEPRECATED : 0));
		}
	}

	public unsafe bool bGPUSharedFlag
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGPUSharedFlag) & __PropertyMask_bGPUSharedFlag) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGPUSharedFlag) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGPUSharedFlag) & ~__PropertyMask_bGPUSharedFlag) | (value ? __PropertyMask_bGPUSharedFlag : 0));
		}
	}

	public unsafe TEnumAsByte<ETextureRenderTargetFormat> RenderTargetFormat
	{
		get
		{
			return *(TEnumAsByte<ETextureRenderTargetFormat>*)(NativePtr + __PropertyOffset_RenderTargetFormat);
		}
		set
		{
			*(TEnumAsByte<ETextureRenderTargetFormat>*)(NativePtr + __PropertyOffset_RenderTargetFormat) = value;
		}
	}

	public unsafe bool bAutoGenerateMips
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoGenerateMips) & __PropertyMask_bAutoGenerateMips) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoGenerateMips) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoGenerateMips) & ~__PropertyMask_bAutoGenerateMips) | (value ? __PropertyMask_bAutoGenerateMips : 0));
		}
	}

	public unsafe TEnumAsByte<EPixelFormat> OverrideFormat
	{
		get
		{
			return *(TEnumAsByte<EPixelFormat>*)(NativePtr + __PropertyOffset_OverrideFormat);
		}
		set
		{
			*(TEnumAsByte<EPixelFormat>*)(NativePtr + __PropertyOffset_OverrideFormat) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTextureRenderTarget2D()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTextureRenderTarget2D(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UTextureRenderTarget2D()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.TextureRenderTarget2D");
	}

	protected UTextureRenderTarget2D(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
