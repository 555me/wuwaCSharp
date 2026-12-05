#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UILoopScrollViewComponent")]
[UnrealStructLayout(1168, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1168)]
public class UUILoopScrollViewComponent : UUIScrollViewWithScrollbarComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UILoopScrollViewComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GridArray;

	private TArray<TWeakObjectPtr<AUIBaseActor>>? _GridArray;

	internal static int __PropertyOffset_TemplateGrid;

	internal static int __PropertyOffset_DisplayGridNum;

	internal static int __PropertyOffset_TotalGridNum;

	internal static int __PropertyOffset_GridDefaultUIActive;

	internal static int __PropertyOffset_IsGridShrinkStrech;

	internal static int __PropertyOffset_SpacingHorizontal;

	internal static int __PropertyOffset_SpacingVertical;

	internal static int __PropertyOffset_PaddingHorizontal;

	internal static int __PropertyOffset_PaddingVertical;

	internal static int __PropertyOffset_bForceSingleLine;

	internal static int __PropertyOffset_GridAnimationStartTime;

	internal static int __PropertyOffset_GridAnimationInterval;

	internal static int __PropertyOffset_IsInAnimation;

	internal static int __PropertyOffset_OnGridCreate;

	private FLGUILoopScrollViewGridCreateDelegate? _OnGridCreate;

	internal static int __PropertyOffset_OnGridsUpdate;

	private FLGUILoopScrollViewGridDelegate? _OnGridsUpdate;

	internal static int __PropertyOffset_OnDestroyCallBack;

	private FLGUILoopScrollViewDelegate? _OnDestroyCallBack;

	internal static int __PropertyOffset_NavigationIndex;

	public TArray<TWeakObjectPtr<AUIBaseActor>> GridArray
	{
		get
		{
			FastCheckIsValid();
			return _GridArray ?? (_GridArray = new TArray<TWeakObjectPtr<AUIBaseActor>>(NativePtr + __PropertyOffset_GridArray, this));
		}
		set
		{
			GridArray.CopyAssign(value);
		}
	}

	public unsafe TWeakObjectPtr<AUIBaseActor> TemplateGrid
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_TemplateGrid);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_TemplateGrid) = value;
		}
	}

	public unsafe int DisplayGridNum
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DisplayGridNum);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DisplayGridNum) = value;
		}
	}

	public unsafe int TotalGridNum
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TotalGridNum);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TotalGridNum) = value;
		}
	}

	public unsafe bool GridDefaultUIActive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_GridDefaultUIActive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_GridDefaultUIActive) = value;
		}
	}

	public unsafe bool IsGridShrinkStrech
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsGridShrinkStrech);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsGridShrinkStrech) = value;
		}
	}

	public unsafe float SpacingHorizontal
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpacingHorizontal);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpacingHorizontal) = value;
		}
	}

	public unsafe float SpacingVertical
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpacingVertical);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpacingVertical) = value;
		}
	}

	public unsafe float PaddingHorizontal
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PaddingHorizontal);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PaddingHorizontal) = value;
		}
	}

	public unsafe float PaddingVertical
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PaddingVertical);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PaddingVertical) = value;
		}
	}

	public unsafe bool bForceSingleLine
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForceSingleLine);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForceSingleLine) = value;
		}
	}

	public unsafe float GridAnimationStartTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GridAnimationStartTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GridAnimationStartTime) = value;
		}
	}

	public unsafe float GridAnimationInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GridAnimationInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GridAnimationInterval) = value;
		}
	}

	public unsafe bool IsInAnimation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsInAnimation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsInAnimation) = value;
		}
	}

	public FLGUILoopScrollViewGridCreateDelegate OnGridCreate
	{
		get
		{
			FastCheckIsValid();
			return _OnGridCreate ?? (_OnGridCreate = new FLGUILoopScrollViewGridCreateDelegate(NativePtr + __PropertyOffset_OnGridCreate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnGridCreate, value?.NativePtr ?? 0);
		}
	}

	public FLGUILoopScrollViewGridDelegate OnGridsUpdate
	{
		get
		{
			FastCheckIsValid();
			return _OnGridsUpdate ?? (_OnGridsUpdate = new FLGUILoopScrollViewGridDelegate(NativePtr + __PropertyOffset_OnGridsUpdate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnGridsUpdate, value?.NativePtr ?? 0);
		}
	}

	public FLGUILoopScrollViewDelegate OnDestroyCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnDestroyCallBack ?? (_OnDestroyCallBack = new FLGUILoopScrollViewDelegate(NativePtr + __PropertyOffset_OnDestroyCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnDestroyCallBack, value?.NativePtr ?? 0);
		}
	}

	public unsafe int NavigationIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NavigationIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NavigationIndex) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUILoopScrollViewComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUILoopScrollViewComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetNavigationIndex(int GridIndex)
	{
		__SetNavigationIndex_Internal(NativePtr, GridIndex);
	}

	public void SetInAnimation(bool state)
	{
		__SetInAnimation_Internal(NativePtr, state);
	}

	public void SetGridAnimationStartTime(float value)
	{
		__SetGridAnimationStartTime_Internal(NativePtr, value);
	}

	public void SetGridAnimationInterval(float value)
	{
		__SetGridAnimationInterval_Internal(NativePtr, value);
	}

	public void ScrollToNextLineLater(bool bReversed = false)
	{
		__ScrollToNextLineLater_Internal(NativePtr, bReversed);
	}

	public void ScrollToNextLine(bool bReversed = false)
	{
		__ScrollToNextLine_Internal(NativePtr, bReversed);
	}

	public void ScrollToGridIndexLater(int GridIndex, bool bTweenAnim = false)
	{
		__ScrollToGridIndexLater_Internal(NativePtr, GridIndex, bTweenAnim);
	}

	public void ScrollToGridIndex(int GridIndex, bool bTweenAnim = false)
	{
		__ScrollToGridIndex_Internal(NativePtr, GridIndex, bTweenAnim);
	}

	public void ResetPreview()
	{
		__ResetPreview_Internal(NativePtr);
	}

	public void RefreshByData(AUIBaseActor? UIItem, int GridNum, bool KeepContentPosition = false)
	{
		__RefreshByData_Internal(NativePtr, UIItem?.NativePtr ?? IntPtr.Zero, GridNum, KeepContentPosition);
	}

	public void Refresh()
	{
		__Refresh_Internal(NativePtr);
	}

	public bool GetInAnimation()
	{
		return __GetInAnimation_Internal(NativePtr);
	}

	public float GetGridAnimationStartTime()
	{
		return __GetGridAnimationStartTime_Internal(NativePtr);
	}

	public float GetGridAnimationInterval()
	{
		return __GetGridAnimationInterval_Internal(NativePtr);
	}

	public AUIBaseActor? GetGrid(int GridIndex)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIBaseActor>(__GetGrid_Internal(NativePtr, GridIndex));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNavigationIndex_Internal(nint @this, int GridIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInAnimation_Internal(nint @this, bool state);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGridAnimationStartTime_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGridAnimationInterval_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToNextLineLater_Internal(nint @this, bool bReversed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToNextLine_Internal(nint @this, bool bReversed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToGridIndexLater_Internal(nint @this, int GridIndex, bool bTweenAnim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ScrollToGridIndex_Internal(nint @this, int GridIndex, bool bTweenAnim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetPreview_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshByData_Internal(nint @this, nint UIItem, int GridNum, bool KeepContentPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Refresh_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetInAnimation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGridAnimationStartTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGridAnimationInterval_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGrid_Internal(nint @this, int GridIndex);

	static UUILoopScrollViewComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UILoopScrollViewComponent");
	}

	protected UUILoopScrollViewComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
