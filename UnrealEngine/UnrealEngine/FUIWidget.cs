using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIWidget")]
[UnrealStructLayout(84, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 84)]
public class FUIWidget : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/LGUI.UIWidget";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_depth;

	internal static int __PropertyOffset_color;

	internal static int __PropertyOffset_pivot;

	internal static int __PropertyOffset_anchorHAlign;

	internal static int __PropertyOffset_anchorVAlign;

	internal static int __PropertyOffset_anchorOffsetX;

	internal static int __PropertyOffset_anchorOffsetY;

	internal static int __PropertyOffset_width;

	internal static int __PropertyOffset_height;

	internal static int __PropertyOffset_stretchLeft;

	internal static int __PropertyOffset_stretchRight;

	internal static int __PropertyOffset_stretchTop;

	internal static int __PropertyOffset_stretchBottom;

	internal static int __PropertyOffset_MinAnchor;

	internal static int __PropertyOffset_MaxAnchor;

	internal static int __PropertyOffset_bCustomMinMaxAnchor;

	internal static int __PropertyOffset_AnchorXPercent;

	internal static int __PropertyOffset_AnchorYPercent;

	internal static int __PropertyOffset_ShowXPercent;

	internal static int __PropertyOffset_ShowYPercent;

	public unsafe int depth
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_depth);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_depth) = value;
		}
	}

	public unsafe FColor color
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_color);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_color) = value;
		}
	}

	public unsafe FVector2D pivot
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_pivot);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_pivot) = value;
		}
	}

	public unsafe UIAnchorHorizontalAlign anchorHAlign
	{
		get
		{
			return *(UIAnchorHorizontalAlign*)(NativePtr + __PropertyOffset_anchorHAlign);
		}
		set
		{
			*(UIAnchorHorizontalAlign*)(NativePtr + __PropertyOffset_anchorHAlign) = value;
		}
	}

	public unsafe UIAnchorVerticalAlign anchorVAlign
	{
		get
		{
			return *(UIAnchorVerticalAlign*)(NativePtr + __PropertyOffset_anchorVAlign);
		}
		set
		{
			*(UIAnchorVerticalAlign*)(NativePtr + __PropertyOffset_anchorVAlign) = value;
		}
	}

	public unsafe float anchorOffsetX
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_anchorOffsetX);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_anchorOffsetX) = value;
		}
	}

	public unsafe float anchorOffsetY
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_anchorOffsetY);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_anchorOffsetY) = value;
		}
	}

	public unsafe float width
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_width);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_width) = value;
		}
	}

	public unsafe float height
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_height);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_height) = value;
		}
	}

	public unsafe float stretchLeft
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_stretchLeft);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_stretchLeft) = value;
		}
	}

	public unsafe float stretchRight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_stretchRight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_stretchRight) = value;
		}
	}

	public unsafe float stretchTop
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_stretchTop);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_stretchTop) = value;
		}
	}

	public unsafe float stretchBottom
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_stretchBottom);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_stretchBottom) = value;
		}
	}

	public unsafe FVector2D MinAnchor
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_MinAnchor);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_MinAnchor) = value;
		}
	}

	public unsafe FVector2D MaxAnchor
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_MaxAnchor);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_MaxAnchor) = value;
		}
	}

	public unsafe bool bCustomMinMaxAnchor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCustomMinMaxAnchor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCustomMinMaxAnchor) = value;
		}
	}

	public unsafe float AnchorXPercent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnchorXPercent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnchorXPercent) = value;
		}
	}

	public unsafe float AnchorYPercent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnchorYPercent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnchorYPercent) = value;
		}
	}

	public unsafe bool ShowXPercent
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ShowXPercent);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ShowXPercent) = value;
		}
	}

	public unsafe bool ShowYPercent
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ShowYPercent);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ShowYPercent) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/LGUI.UIWidget", ref _ScriptStructPtr);
	}

	public FUIWidget()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FUIWidget(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FUIWidget(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FUIWidget(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FUIWidget(Pointer, MemoryOwner);
	}
}
