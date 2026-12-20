using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SingleAnimationPlayData")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FSingleAnimationPlayData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.SingleAnimationPlayData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_AnimToPlay;

	internal static int __PropertyOffset_bSavedLooping;

	internal static byte __PropertyMask_bSavedLooping;

	internal static int __PropertyOffset_bSavedPlaying;

	internal static byte __PropertyMask_bSavedPlaying;

	internal static int __PropertyOffset_SavedPosition;

	internal static int __PropertyOffset_SavedPlayRate;

	public unsafe UAnimationAsset? AnimToPlay
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimationAsset>((void**)(NativePtr + __PropertyOffset_AnimToPlay));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AnimToPlay), value);
		}
	}

	public unsafe bool bSavedLooping
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSavedLooping) & __PropertyMask_bSavedLooping) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSavedLooping) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSavedLooping) & ~__PropertyMask_bSavedLooping) | (value ? __PropertyMask_bSavedLooping : 0));
		}
	}

	public unsafe bool bSavedPlaying
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSavedPlaying) & __PropertyMask_bSavedPlaying) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSavedPlaying) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSavedPlaying) & ~__PropertyMask_bSavedPlaying) | (value ? __PropertyMask_bSavedPlaying : 0));
		}
	}

	public unsafe float SavedPosition
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SavedPosition);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SavedPosition) = value;
		}
	}

	public unsafe float SavedPlayRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SavedPlayRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SavedPlayRate) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.SingleAnimationPlayData", ref _ScriptStructPtr);
	}

	public FSingleAnimationPlayData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSingleAnimationPlayData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSingleAnimationPlayData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSingleAnimationPlayData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSingleAnimationPlayData(Pointer, MemoryOwner);
	}
}
