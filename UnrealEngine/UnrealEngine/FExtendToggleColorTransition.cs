using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.ExtendToggleColorTransition")]
[UnrealStructLayout(40, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FExtendToggleColorTransition : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/LGUI.ExtendToggleColorTransition";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_UnCheckedUnHoverColor;

	internal static int __PropertyOffset_UnCheckedHoverColor;

	internal static int __PropertyOffset_UnCheckedPressedColor;

	internal static int __PropertyOffset_CheckedUnHoverColor;

	internal static int __PropertyOffset_CheckedHoverColor;

	internal static int __PropertyOffset_CheckedPressedColor;

	internal static int __PropertyOffset_UnDeterminedUnHoverColor;

	internal static int __PropertyOffset_UnDeterminedHoverColor;

	internal static int __PropertyOffset_UnDeterminedPressedColor;

	public unsafe FColor UnCheckedUnHoverColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_UnCheckedUnHoverColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_UnCheckedUnHoverColor) = value;
		}
	}

	public unsafe FColor UnCheckedHoverColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_UnCheckedHoverColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_UnCheckedHoverColor) = value;
		}
	}

	public unsafe FColor UnCheckedPressedColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_UnCheckedPressedColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_UnCheckedPressedColor) = value;
		}
	}

	public unsafe FColor CheckedUnHoverColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_CheckedUnHoverColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_CheckedUnHoverColor) = value;
		}
	}

	public unsafe FColor CheckedHoverColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_CheckedHoverColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_CheckedHoverColor) = value;
		}
	}

	public unsafe FColor CheckedPressedColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_CheckedPressedColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_CheckedPressedColor) = value;
		}
	}

	public unsafe FColor UnDeterminedUnHoverColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_UnDeterminedUnHoverColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_UnDeterminedUnHoverColor) = value;
		}
	}

	public unsafe FColor UnDeterminedHoverColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_UnDeterminedHoverColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_UnDeterminedHoverColor) = value;
		}
	}

	public unsafe FColor UnDeterminedPressedColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_UnDeterminedPressedColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_UnDeterminedPressedColor) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/LGUI.ExtendToggleColorTransition", ref _ScriptStructPtr);
	}

	public FExtendToggleColorTransition()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FExtendToggleColorTransition(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FExtendToggleColorTransition(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FExtendToggleColorTransition(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FExtendToggleColorTransition(Pointer, MemoryOwner);
	}
}
