#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CameraShakeInfo")]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FCameraShakeInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.CameraShakeInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Duration;

	private FCameraShakeDuration? _Duration;

	internal static int __PropertyOffset_BlendIn;

	internal static int __PropertyOffset_BlendOut;

	public FCameraShakeDuration Duration
	{
		get
		{
			FastCheckIsValid();
			return _Duration ?? (_Duration = new FCameraShakeDuration(NativePtr + __PropertyOffset_Duration, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FCameraShakeDuration.StaticStruct(), NativePtr + __PropertyOffset_Duration, value.NativePtr);
		}
	}

	public unsafe float BlendIn
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BlendIn);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BlendIn) = value;
		}
	}

	public unsafe float BlendOut
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BlendOut);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BlendOut) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.CameraShakeInfo", ref _ScriptStructPtr);
	}

	public FCameraShakeInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FCameraShakeInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FCameraShakeInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FCameraShakeInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FCameraShakeInfo(Pointer, MemoryOwner);
	}
}
