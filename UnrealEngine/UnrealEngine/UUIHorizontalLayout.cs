using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIHorizontalLayout")]
[UnrealStructLayout(480, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 480)]
public class UUIHorizontalLayout : UUILayoutWithAnimation, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIHorizontalLayout";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Padding;

	internal static int __PropertyOffset_Spacing;

	internal static int __PropertyOffset_bAutoSpacing;

	internal static int __PropertyOffset_Align;

	internal static int __PropertyOffset_ExpendChildrenWidth;

	internal static int __PropertyOffset_bControlWidthCalculatedScale;

	internal static int __PropertyOffset_bExcludeWidthZeroSpace;

	internal static int __PropertyOffset_ExpendChildrenHeight;

	internal static int __PropertyOffset_bControlHeightCalculatedScale;

	internal static int __PropertyOffset_WidthFitToChildren;

	internal static int __PropertyOffset_HeightFitToChildren;

	public unsafe FMargin Padding
	{
		get
		{
			return *(FMargin*)(NativePtr + __PropertyOffset_Padding);
		}
		set
		{
			*(FMargin*)(NativePtr + __PropertyOffset_Padding) = value;
		}
	}

	public unsafe float Spacing
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Spacing);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Spacing) = value;
		}
	}

	public unsafe bool bAutoSpacing
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoSpacing);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoSpacing) = value;
		}
	}

	public unsafe ELGUILayoutAlignmentType Align
	{
		get
		{
			return *(ELGUILayoutAlignmentType*)(NativePtr + __PropertyOffset_Align);
		}
		set
		{
			*(ELGUILayoutAlignmentType*)(NativePtr + __PropertyOffset_Align) = value;
		}
	}

	public unsafe bool ExpendChildrenWidth
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ExpendChildrenWidth);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ExpendChildrenWidth) = value;
		}
	}

	public unsafe bool bControlWidthCalculatedScale
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bControlWidthCalculatedScale);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bControlWidthCalculatedScale) = value;
		}
	}

	public unsafe bool bExcludeWidthZeroSpace
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bExcludeWidthZeroSpace);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bExcludeWidthZeroSpace) = value;
		}
	}

	public unsafe bool ExpendChildrenHeight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ExpendChildrenHeight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ExpendChildrenHeight) = value;
		}
	}

	public unsafe bool bControlHeightCalculatedScale
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bControlHeightCalculatedScale);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bControlHeightCalculatedScale) = value;
		}
	}

	public unsafe bool WidthFitToChildren
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_WidthFitToChildren);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_WidthFitToChildren) = value;
		}
	}

	public unsafe bool HeightFitToChildren
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_HeightFitToChildren);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_HeightFitToChildren) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIHorizontalLayout()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIHorizontalLayout(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetWidthFitToChildren(bool value)
	{
		__SetWidthFitToChildren_Internal(NativePtr, value);
	}

	public void SetSpacing(float value)
	{
		__SetSpacing_Internal(NativePtr, value);
	}

	public void SetPadding(FMargin value)
	{
		__SetPadding_Internal(NativePtr, value);
	}

	public void SetHeightFitToChildren(bool value)
	{
		__SetHeightFitToChildren_Internal(NativePtr, value);
	}

	public void SetExpendChildrenWidth(bool value)
	{
		__SetExpendChildrenWidth_Internal(NativePtr, value);
	}

	public void SetExpendChildrenHeight(bool value)
	{
		__SetExpendChildrenHeight_Internal(NativePtr, value);
	}

	public void SetAlign(ELGUILayoutAlignmentType value)
	{
		__SetAlign_Internal(NativePtr, value);
	}

	public bool GetWidthFitToChildren()
	{
		return __GetWidthFitToChildren_Internal(NativePtr);
	}

	public float GetSpacing()
	{
		return __GetSpacing_Internal(NativePtr);
	}

	public FMargin GetPadding()
	{
		return __GetPadding_Internal(NativePtr);
	}

	public bool GetHeightFitToChildren()
	{
		return __GetHeightFitToChildren_Internal(NativePtr);
	}

	public bool GetExpendChildrenWidth()
	{
		return __GetExpendChildrenWidth_Internal(NativePtr);
	}

	public bool GetExpendChildrenHeight()
	{
		return __GetExpendChildrenHeight_Internal(NativePtr);
	}

	public ELGUILayoutAlignmentType GetAlign()
	{
		return __GetAlign_Internal(NativePtr);
	}

	public float GetActuralRange()
	{
		return __GetActuralRange_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWidthFitToChildren_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSpacing_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPadding_Internal(nint @this, FMargin value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHeightFitToChildren_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetExpendChildrenWidth_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetExpendChildrenHeight_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAlign_Internal(nint @this, ELGUILayoutAlignmentType value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetWidthFitToChildren_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSpacing_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMargin __GetPadding_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetHeightFitToChildren_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetExpendChildrenWidth_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetExpendChildrenHeight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern ELGUILayoutAlignmentType __GetAlign_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetActuralRange_Internal(nint @this);

	static UUIHorizontalLayout()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIHorizontalLayout");
	}

	protected UUIHorizontalLayout(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
