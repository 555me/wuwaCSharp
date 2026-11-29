using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIGridLayout")]
[UnrealStructLayout(488, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 488)]
public class UUIGridLayout : UUILayoutWithAnimation, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIGridLayout";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Padding;

	internal static int __PropertyOffset_Spacing;

	internal static int __PropertyOffset_Align;

	internal static int __PropertyOffset_LastLineCanAlign;

	internal static int __PropertyOffset_HorizontalOrVertical;

	internal static int __PropertyOffset_DependOnSizeOrCount;

	internal static int __PropertyOffset_ExpendChildSize;

	internal static int __PropertyOffset_CellSize;

	internal static int __PropertyOffset_LineCount;

	internal static int __PropertyOffset_WidthFitToChildren;

	internal static int __PropertyOffset_HeightFitToChildren;

	internal static int __PropertyOffset_CellScale;

	internal static int __PropertyOffset_bForceSyncChildScale;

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

	public unsafe FVector2D Spacing
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_Spacing);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_Spacing) = value;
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

	public unsafe bool LastLineCanAlign
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_LastLineCanAlign);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_LastLineCanAlign) = value;
		}
	}

	public unsafe bool HorizontalOrVertical
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_HorizontalOrVertical);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_HorizontalOrVertical) = value;
		}
	}

	public unsafe bool DependOnSizeOrCount
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_DependOnSizeOrCount);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_DependOnSizeOrCount) = value;
		}
	}

	public unsafe bool ExpendChildSize
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ExpendChildSize);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ExpendChildSize) = value;
		}
	}

	public unsafe FVector2D CellSize
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_CellSize);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_CellSize) = value;
		}
	}

	public unsafe uint LineCount
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_LineCount);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_LineCount) = value;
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

	public unsafe FVector2D CellScale
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_CellScale);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_CellScale) = value;
		}
	}

	public unsafe bool bForceSyncChildScale
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForceSyncChildScale);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForceSyncChildScale) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIGridLayout()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIGridLayout(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetWidthFitToChildren(bool value)
	{
		__SetWidthFitToChildren_Internal(NativePtr, value);
	}

	public void SetSpacing(FVector2D value)
	{
		__SetSpacing_Internal(NativePtr, value);
	}

	public void SetPadding(FMargin value)
	{
		__SetPadding_Internal(NativePtr, value);
	}

	public void SetMaxItemCountInOneLine(int value)
	{
		__SetMaxItemCountInOneLine_Internal(NativePtr, value);
	}

	public void SetLineCount(int value)
	{
		__SetLineCount_Internal(NativePtr, value);
	}

	public void SetLastLineCanAlign(bool value)
	{
		__SetLastLineCanAlign_Internal(NativePtr, value);
	}

	public void SetHeightFitToChildren(bool value)
	{
		__SetHeightFitToChildren_Internal(NativePtr, value);
	}

	public void SetExpendChildSize(bool value)
	{
		__SetExpendChildSize_Internal(NativePtr, value);
	}

	public void SetDependOnSizeOrCount(bool value)
	{
		__SetDependOnSizeOrCount_Internal(NativePtr, value);
	}

	public void SetCellSize(FVector2D value)
	{
		__SetCellSize_Internal(NativePtr, value);
	}

	public void SetCellScale(FVector2D value)
	{
		__SetCellScale_Internal(NativePtr, value);
	}

	public void SetAlign(ELGUILayoutAlignmentType value)
	{
		__SetAlign_Internal(NativePtr, value);
	}

	public bool GetWidthFitToChildren()
	{
		return __GetWidthFitToChildren_Internal(NativePtr);
	}

	public FVector2D GetSpacing()
	{
		return __GetSpacing_Internal(NativePtr);
	}

	public FMargin GetPadding()
	{
		return __GetPadding_Internal(NativePtr);
	}

	public int GetMaxItemCountInOneLine()
	{
		return __GetMaxItemCountInOneLine_Internal(NativePtr);
	}

	public int GetLineCount()
	{
		return __GetLineCount_Internal(NativePtr);
	}

	public bool GetLastLineCanAlign()
	{
		return __GetLastLineCanAlign_Internal(NativePtr);
	}

	public bool GetHorizontalOrVertical()
	{
		return __GetHorizontalOrVertical_Internal(NativePtr);
	}

	public bool GetHeightFitToChildren()
	{
		return __GetHeightFitToChildren_Internal(NativePtr);
	}

	public bool GetExpendChildSize()
	{
		return __GetExpendChildSize_Internal(NativePtr);
	}

	public bool GetDependOnSizeOrCount()
	{
		return __GetDependOnSizeOrCount_Internal(NativePtr);
	}

	public FVector2D GetCellSize()
	{
		return __GetCellSize_Internal(NativePtr);
	}

	public ELGUILayoutAlignmentType GetAlign()
	{
		return __GetAlign_Internal(NativePtr);
	}

	public FVector2D GetActuralRange()
	{
		return __GetActuralRange_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWidthFitToChildren_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSpacing_Internal(nint @this, FVector2D value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPadding_Internal(nint @this, FMargin value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaxItemCountInOneLine_Internal(nint @this, int value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLineCount_Internal(nint @this, int value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLastLineCanAlign_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHeightFitToChildren_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetExpendChildSize_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDependOnSizeOrCount_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCellSize_Internal(nint @this, FVector2D value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCellScale_Internal(nint @this, FVector2D value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAlign_Internal(nint @this, ELGUILayoutAlignmentType value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetWidthFitToChildren_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetSpacing_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMargin __GetPadding_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMaxItemCountInOneLine_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetLineCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetLastLineCanAlign_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetHorizontalOrVertical_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetHeightFitToChildren_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetExpendChildSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetDependOnSizeOrCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetCellSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern ELGUILayoutAlignmentType __GetAlign_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetActuralRange_Internal(nint @this);

	static UUIGridLayout()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIGridLayout");
	}

	protected UUIGridLayout(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
