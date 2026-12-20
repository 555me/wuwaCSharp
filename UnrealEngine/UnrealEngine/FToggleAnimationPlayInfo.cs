#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.ToggleAnimationPlayInfo")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 72)]
public class FToggleAnimationPlayInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/LGUI.ToggleAnimationPlayInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Animation;

	private FSequenceInfo? _Animation;

	internal static int __PropertyOffset_PlayRate;

	internal static int __PropertyOffset_bPlayReverse;

	internal static int __PropertyOffset_JumpToFrame;

	public FSequenceInfo Animation
	{
		get
		{
			FastCheckIsValid();
			return _Animation ?? (_Animation = new FSequenceInfo(NativePtr + __PropertyOffset_Animation, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSequenceInfo.StaticStruct(), NativePtr + __PropertyOffset_Animation, value.NativePtr);
		}
	}

	public unsafe float PlayRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PlayRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PlayRate) = value;
		}
	}

	public unsafe bool bPlayReverse
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPlayReverse);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPlayReverse) = value;
		}
	}

	public unsafe int JumpToFrame
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_JumpToFrame);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_JumpToFrame) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/LGUI.ToggleAnimationPlayInfo", ref _ScriptStructPtr);
	}

	public FToggleAnimationPlayInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FToggleAnimationPlayInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FToggleAnimationPlayInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FToggleAnimationPlayInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FToggleAnimationPlayInfo(Pointer, MemoryOwner);
	}
}
