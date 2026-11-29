using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroLevelPlayCircularPackingAlongSplinePrimaryDataAsset")]
[UnrealStructLayout(320, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 320)]
public class UKuroLevelPlayCircularPackingAlongSplinePrimaryDataAsset : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroLevelPlayCircularPackingAlongSplinePrimaryDataAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bEnableAutoFade;

	internal static int __PropertyOffset_AutoFadeDurating;

	internal static int __PropertyOffset_SoftEdgeWidthWorldRatio;

	internal static int __PropertyOffset_RenderTarget;

	internal static int __PropertyOffset_RenderTargetWorldRadius;

	internal static int __PropertyOffset_RenderTargetSizeX;

	internal static int __PropertyOffset_RenderTargetSizeY;

	public unsafe bool bEnableAutoFade
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableAutoFade);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableAutoFade) = value;
		}
	}

	public unsafe float AutoFadeDurating
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AutoFadeDurating);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AutoFadeDurating) = value;
		}
	}

	public unsafe float SoftEdgeWidthWorldRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SoftEdgeWidthWorldRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SoftEdgeWidthWorldRatio) = value;
		}
	}

	public unsafe UTextureRenderTarget2D? RenderTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_RenderTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RenderTarget), value);
		}
	}

	public unsafe float RenderTargetWorldRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RenderTargetWorldRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RenderTargetWorldRadius) = value;
		}
	}

	public unsafe float RenderTargetSizeX
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RenderTargetSizeX);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RenderTargetSizeX) = value;
		}
	}

	public unsafe float RenderTargetSizeY
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RenderTargetSizeY);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RenderTargetSizeY) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroLevelPlayCircularPackingAlongSplinePrimaryDataAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroLevelPlayCircularPackingAlongSplinePrimaryDataAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public TArray<string> GetInstancedFoliageTypeOptions()
	{
		return new TArray<string>(__GetInstancedFoliageTypeOptions_Internal(NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetInstancedFoliageTypeOptions_Internal(nint @this);

	static UKuroLevelPlayCircularPackingAlongSplinePrimaryDataAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroLevelPlayCircularPackingAlongSplinePrimaryDataAsset");
	}

	protected UKuroLevelPlayCircularPackingAlongSplinePrimaryDataAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
