#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUISpriteInfo")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 144)]
public class FLGUISpriteInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/LGUI.LGUISpriteInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_width;

	internal static int __PropertyOffset_height;

	internal static int __PropertyOffset_borderLeft;

	internal static int __PropertyOffset_borderRight;

	internal static int __PropertyOffset_borderTop;

	internal static int __PropertyOffset_borderBottom;

	internal static int __PropertyOffset_startLeft;

	internal static int __PropertyOffset_endRight;

	internal static int __PropertyOffset_endTop;

	internal static int __PropertyOffset_startBottom;

	internal static int __PropertyOffset_borderHorizontalArray;

	private TArray<ushort>? _borderHorizontalArray;

	internal static int __PropertyOffset_borderVerticalArray;

	private TArray<ushort>? _borderVerticalArray;

	internal static int __PropertyOffset_paddingLeft;

	internal static int __PropertyOffset_paddingRight;

	internal static int __PropertyOffset_paddingTop;

	internal static int __PropertyOffset_paddingBottom;

	internal static int __PropertyOffset_uv0X;

	internal static int __PropertyOffset_uv0Y;

	internal static int __PropertyOffset_uv3X;

	internal static int __PropertyOffset_uv3Y;

	internal static int __PropertyOffset_uvse0X;

	internal static int __PropertyOffset_uvse0Y;

	internal static int __PropertyOffset_uvse3X;

	internal static int __PropertyOffset_uvse3Y;

	internal static int __PropertyOffset_buv0X;

	internal static int __PropertyOffset_buv0Y;

	internal static int __PropertyOffset_buv3X;

	internal static int __PropertyOffset_buv3Y;

	internal static int __PropertyOffset_borderUVArrayX;

	private TArray<float>? _borderUVArrayX;

	internal static int __PropertyOffset_borderUVArrayY;

	private TArray<float>? _borderUVArrayY;

	public unsafe ushort width
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_width);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_width) = value;
		}
	}

	public unsafe ushort height
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_height);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_height) = value;
		}
	}

	public unsafe ushort borderLeft
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_borderLeft);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_borderLeft) = value;
		}
	}

	public unsafe ushort borderRight
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_borderRight);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_borderRight) = value;
		}
	}

	public unsafe ushort borderTop
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_borderTop);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_borderTop) = value;
		}
	}

	public unsafe ushort borderBottom
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_borderBottom);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_borderBottom) = value;
		}
	}

	public unsafe ushort startLeft
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_startLeft);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_startLeft) = value;
		}
	}

	public unsafe ushort endRight
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_endRight);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_endRight) = value;
		}
	}

	public unsafe ushort endTop
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_endTop);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_endTop) = value;
		}
	}

	public unsafe ushort startBottom
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_startBottom);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_startBottom) = value;
		}
	}

	public TArray<ushort> borderHorizontalArray
	{
		get
		{
			FastCheckIsValid();
			return _borderHorizontalArray ?? (_borderHorizontalArray = new TArray<ushort>(NativePtr + __PropertyOffset_borderHorizontalArray, MemoryOwner ?? this));
		}
		set
		{
			borderHorizontalArray.CopyAssign(value);
		}
	}

	public TArray<ushort> borderVerticalArray
	{
		get
		{
			FastCheckIsValid();
			return _borderVerticalArray ?? (_borderVerticalArray = new TArray<ushort>(NativePtr + __PropertyOffset_borderVerticalArray, MemoryOwner ?? this));
		}
		set
		{
			borderVerticalArray.CopyAssign(value);
		}
	}

	public unsafe short paddingLeft
	{
		get
		{
			return *(short*)(NativePtr + __PropertyOffset_paddingLeft);
		}
		set
		{
			*(short*)(NativePtr + __PropertyOffset_paddingLeft) = value;
		}
	}

	public unsafe short paddingRight
	{
		get
		{
			return *(short*)(NativePtr + __PropertyOffset_paddingRight);
		}
		set
		{
			*(short*)(NativePtr + __PropertyOffset_paddingRight) = value;
		}
	}

	public unsafe short paddingTop
	{
		get
		{
			return *(short*)(NativePtr + __PropertyOffset_paddingTop);
		}
		set
		{
			*(short*)(NativePtr + __PropertyOffset_paddingTop) = value;
		}
	}

	public unsafe short paddingBottom
	{
		get
		{
			return *(short*)(NativePtr + __PropertyOffset_paddingBottom);
		}
		set
		{
			*(short*)(NativePtr + __PropertyOffset_paddingBottom) = value;
		}
	}

	public unsafe float uv0X
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_uv0X);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_uv0X) = value;
		}
	}

	public unsafe float uv0Y
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_uv0Y);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_uv0Y) = value;
		}
	}

	public unsafe float uv3X
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_uv3X);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_uv3X) = value;
		}
	}

	public unsafe float uv3Y
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_uv3Y);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_uv3Y) = value;
		}
	}

	public unsafe float uvse0X
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_uvse0X);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_uvse0X) = value;
		}
	}

	public unsafe float uvse0Y
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_uvse0Y);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_uvse0Y) = value;
		}
	}

	public unsafe float uvse3X
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_uvse3X);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_uvse3X) = value;
		}
	}

	public unsafe float uvse3Y
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_uvse3Y);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_uvse3Y) = value;
		}
	}

	public unsafe float buv0X
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_buv0X);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_buv0X) = value;
		}
	}

	public unsafe float buv0Y
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_buv0Y);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_buv0Y) = value;
		}
	}

	public unsafe float buv3X
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_buv3X);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_buv3X) = value;
		}
	}

	public unsafe float buv3Y
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_buv3Y);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_buv3Y) = value;
		}
	}

	public TArray<float> borderUVArrayX
	{
		get
		{
			FastCheckIsValid();
			return _borderUVArrayX ?? (_borderUVArrayX = new TArray<float>(NativePtr + __PropertyOffset_borderUVArrayX, MemoryOwner ?? this));
		}
		set
		{
			borderUVArrayX.CopyAssign(value);
		}
	}

	public TArray<float> borderUVArrayY
	{
		get
		{
			FastCheckIsValid();
			return _borderUVArrayY ?? (_borderUVArrayY = new TArray<float>(NativePtr + __PropertyOffset_borderUVArrayY, MemoryOwner ?? this));
		}
		set
		{
			borderUVArrayY.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/LGUI.LGUISpriteInfo", ref _ScriptStructPtr);
	}

	public FLGUISpriteInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FLGUISpriteInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUISpriteInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FLGUISpriteInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FLGUISpriteInfo(Pointer, MemoryOwner);
	}
}
