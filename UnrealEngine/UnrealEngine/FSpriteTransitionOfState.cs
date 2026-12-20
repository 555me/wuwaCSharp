using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.SpriteTransitionOfState")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 48)]
public class FSpriteTransitionOfState : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/LGUI.SpriteTransitionOfState";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Sprite;

	internal static int __PropertyOffset_Color;

	internal static int __PropertyOffset_bSnapSize;

	internal static byte __PropertyMask_bSnapSize;

	internal static int __PropertyOffset_bGradualChange;

	internal static byte __PropertyMask_bGradualChange;

	internal static int __PropertyOffset_GradualDuration;

	public unsafe ULGUISpriteData_BaseObject? Sprite
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUISpriteData_BaseObject>((void**)(NativePtr + __PropertyOffset_Sprite));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Sprite), value);
		}
	}

	public unsafe FColor Color
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_Color);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_Color) = value;
		}
	}

	public unsafe bool bSnapSize
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSnapSize) & __PropertyMask_bSnapSize) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSnapSize) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSnapSize) & ~__PropertyMask_bSnapSize) | (value ? __PropertyMask_bSnapSize : 0));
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

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/LGUI.SpriteTransitionOfState", ref _ScriptStructPtr);
	}

	public FSpriteTransitionOfState()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSpriteTransitionOfState(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSpriteTransitionOfState(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSpriteTransitionOfState(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSpriteTransitionOfState(Pointer, MemoryOwner);
	}
}
