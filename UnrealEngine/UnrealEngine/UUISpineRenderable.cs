#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UISpineRenderable")]
[UnrealStructLayout(2768, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2768)]
public class UUISpineRenderable : UUIBaseRenderable, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UISpineRenderable";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DepthOffset;

	internal static int __PropertyOffset_TextureParameterName;

	internal static int __PropertyOffset_bAdjustSizeWithAnimation;

	internal static int __PropertyOffset_bUseOptUpdateMeshSection;

	internal static int __PropertyOffset_bIgnoreUpdateViewportClipSpine;

	internal static int __PropertyOffset_bNeedParallelUpdate;

	internal static int __PropertyOffset_AtlasNormalBlendMaterialArray;

	private TArray<UMaterialInstanceDynamic>? _AtlasNormalBlendMaterialArray;

	internal static int __PropertyOffset_AtlasAdditiveBlendMaterialArray;

	private TArray<UMaterialInstanceDynamic>? _AtlasAdditiveBlendMaterialArray;

	internal static int __PropertyOffset_AtlasMultiplyBlendMaterialArray;

	private TArray<UMaterialInstanceDynamic>? _AtlasMultiplyBlendMaterialArray;

	internal static int __PropertyOffset_AtlasScreenBlendMaterialArray;

	private TArray<UMaterialInstanceDynamic>? _AtlasScreenBlendMaterialArray;

	internal static int __PropertyOffset_CurrSkeletonData;

	public unsafe float DepthOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DepthOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DepthOffset) = value;
		}
	}

	public unsafe FName TextureParameterName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_TextureParameterName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_TextureParameterName) = value;
		}
	}

	public unsafe bool bAdjustSizeWithAnimation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAdjustSizeWithAnimation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAdjustSizeWithAnimation) = value;
		}
	}

	public unsafe bool bUseOptUpdateMeshSection
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseOptUpdateMeshSection);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseOptUpdateMeshSection) = value;
		}
	}

	public unsafe bool bIgnoreUpdateViewportClipSpine
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreUpdateViewportClipSpine);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreUpdateViewportClipSpine) = value;
		}
	}

	public unsafe bool bNeedParallelUpdate
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bNeedParallelUpdate);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bNeedParallelUpdate) = value;
		}
	}

	public TArray<UMaterialInstanceDynamic> AtlasNormalBlendMaterialArray
	{
		get
		{
			FastCheckIsValid();
			return _AtlasNormalBlendMaterialArray ?? (_AtlasNormalBlendMaterialArray = new TArray<UMaterialInstanceDynamic>(NativePtr + __PropertyOffset_AtlasNormalBlendMaterialArray, this));
		}
		set
		{
			AtlasNormalBlendMaterialArray.CopyAssign(value);
		}
	}

	public TArray<UMaterialInstanceDynamic> AtlasAdditiveBlendMaterialArray
	{
		get
		{
			FastCheckIsValid();
			return _AtlasAdditiveBlendMaterialArray ?? (_AtlasAdditiveBlendMaterialArray = new TArray<UMaterialInstanceDynamic>(NativePtr + __PropertyOffset_AtlasAdditiveBlendMaterialArray, this));
		}
		set
		{
			AtlasAdditiveBlendMaterialArray.CopyAssign(value);
		}
	}

	public TArray<UMaterialInstanceDynamic> AtlasMultiplyBlendMaterialArray
	{
		get
		{
			FastCheckIsValid();
			return _AtlasMultiplyBlendMaterialArray ?? (_AtlasMultiplyBlendMaterialArray = new TArray<UMaterialInstanceDynamic>(NativePtr + __PropertyOffset_AtlasMultiplyBlendMaterialArray, this));
		}
		set
		{
			AtlasMultiplyBlendMaterialArray.CopyAssign(value);
		}
	}

	public TArray<UMaterialInstanceDynamic> AtlasScreenBlendMaterialArray
	{
		get
		{
			FastCheckIsValid();
			return _AtlasScreenBlendMaterialArray ?? (_AtlasScreenBlendMaterialArray = new TArray<UMaterialInstanceDynamic>(NativePtr + __PropertyOffset_AtlasScreenBlendMaterialArray, this));
		}
		set
		{
			AtlasScreenBlendMaterialArray.CopyAssign(value);
		}
	}

	public unsafe USpineSkeletonDataAsset? CurrSkeletonData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USpineSkeletonDataAsset>((void**)(NativePtr + __PropertyOffset_CurrSkeletonData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CurrSkeletonData), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUISpineRenderable()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUISpineRenderable(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void TestPlayPreviewAnimInRuntime()
	{
		__TestPlayPreviewAnimInRuntime_Internal(NativePtr);
	}

	public void OnSpineAnimationStart(UTrackEntry? entry)
	{
		__OnSpineAnimationStart_Internal(NativePtr, entry?.NativePtr ?? IntPtr.Zero);
	}

	public void OnSpineAnimationEnd(UTrackEntry? entry)
	{
		__OnSpineAnimationEnd_Internal(NativePtr, entry?.NativePtr ?? IntPtr.Zero);
	}

	public int GetTotalVerticeNum()
	{
		return __GetTotalVerticeNum_Internal(NativePtr);
	}

	public int GetMeshesNum()
	{
		return __GetMeshesNum_Internal(NativePtr);
	}

	public void AfterSkeletonUpdate(USpineSkeletonComponent? SkeletonComponent)
	{
		__AfterSkeletonUpdate_Internal(NativePtr, SkeletonComponent?.NativePtr ?? IntPtr.Zero);
	}

	public void AdjustSize()
	{
		__AdjustSize_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TestPlayPreviewAnimInRuntime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnSpineAnimationStart_Internal(nint @this, nint entry);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnSpineAnimationEnd_Internal(nint @this, nint entry);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetTotalVerticeNum_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMeshesNum_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AfterSkeletonUpdate_Internal(nint @this, nint SkeletonComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AdjustSize_Internal(nint @this);

	static UUISpineRenderable()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UISpineRenderable");
	}

	protected UUISpineRenderable(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
