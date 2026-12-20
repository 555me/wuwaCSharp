using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.TextTransitionInfoOfState")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FTextTransitionInfoOfState : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/LGUI.TextTransitionInfoOfState";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FontColor;

	internal static int __PropertyOffset_OutlineColor;

	internal static int __PropertyOffset_Size;

	internal static int __PropertyOffset_bGradualChange;

	internal static byte __PropertyMask_bGradualChange;

	internal static int __PropertyOffset_GradualDuration;

	internal static int __PropertyOffset_bSetFontColor;

	internal static int __PropertyOffset_bSetOutlineColor;

	internal static int __PropertyOffset_bSetFontSize;

	internal static int __PropertyOffset_bSetFontStyle;

	public unsafe FColor FontColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_FontColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_FontColor) = value;
		}
	}

	public unsafe FColor OutlineColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_OutlineColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_OutlineColor) = value;
		}
	}

	public unsafe float Size
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Size);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Size) = value;
		}
	}

	public unsafe bool bGradualChange
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGradualChange) & __PropertyMask_bGradualChange) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGradualChange) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGradualChange) & ~__PropertyMask_bGradualChange) | (value ? __PropertyMask_bGradualChange : 0));
		}
	}

	public unsafe float GradualDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GradualDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GradualDuration) = value;
		}
	}

	public unsafe bool bSetFontColor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSetFontColor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSetFontColor) = value;
		}
	}

	public unsafe bool bSetOutlineColor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSetOutlineColor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSetOutlineColor) = value;
		}
	}

	public unsafe bool bSetFontSize
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSetFontSize);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSetFontSize) = value;
		}
	}

	public unsafe bool bSetFontStyle
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSetFontStyle);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSetFontStyle) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/LGUI.TextTransitionInfoOfState", ref _ScriptStructPtr);
	}

	public FTextTransitionInfoOfState()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FTextTransitionInfoOfState(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FTextTransitionInfoOfState(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FTextTransitionInfoOfState(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FTextTransitionInfoOfState(Pointer, MemoryOwner);
	}
}
