using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIBaseRenderable")]
[UnrealStructLayout(1696, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1696)]
public abstract class UUIBaseRenderable : UUIItem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIBaseRenderable";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BatchDepth;

	internal static int __PropertyOffset_LayerDepth;

	internal static int __PropertyOffset_ExtraBatchDepth;

	internal static int __PropertyOffset_bIsRenderAfterBlurPartial;

	internal static int __PropertyOffset_bIsAlphaZeroClip;

	internal static int __PropertyOffset_RenderableMask;

	public unsafe int BatchDepth
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_BatchDepth);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_BatchDepth) = value;
		}
	}

	public unsafe int LayerDepth
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LayerDepth);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LayerDepth) = value;
		}
	}

	public unsafe int ExtraBatchDepth
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ExtraBatchDepth);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ExtraBatchDepth) = value;
		}
	}

	public unsafe bool bIsRenderAfterBlurPartial
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsRenderAfterBlurPartial);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsRenderAfterBlurPartial) = value;
		}
	}

	public unsafe bool bIsAlphaZeroClip
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsAlphaZeroClip);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsAlphaZeroClip) = value;
		}
	}

	public unsafe UUIRenderableMask? RenderableMask
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UUIRenderableMask>((void**)(NativePtr + __PropertyOffset_RenderableMask));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RenderableMask), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void TestAdjustSingleNode()
	{
		__TestAdjustSingleNode_Internal(NativePtr);
	}

	public void SetUIRenderAfterBlurPartial(bool bAfterBlurPartial)
	{
		__SetUIRenderAfterBlurPartial_Internal(NativePtr, bAfterBlurPartial);
	}

	public void LogBatchDepthParents()
	{
		__LogBatchDepthParents_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TestAdjustSingleNode_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIRenderAfterBlurPartial_Internal(nint @this, bool bAfterBlurPartial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LogBatchDepthParents_Internal(nint @this);

	static UUIBaseRenderable()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIBaseRenderable");
	}

	protected UUIBaseRenderable()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UUIBaseRenderable(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
