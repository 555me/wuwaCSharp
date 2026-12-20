using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAudio.KuroAudioEnvironmentInfo")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FKuroAudioEnvironmentInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroAudio.KuroAudioEnvironmentInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_StateEvent;

	internal static int __PropertyOffset_bEnableDynamicReverb;

	public unsafe string StateEvent
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_StateEvent));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_StateEvent), value);
		}
	}

	public unsafe bool bEnableDynamicReverb
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableDynamicReverb);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableDynamicReverb) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroAudio.KuroAudioEnvironmentInfo", ref _ScriptStructPtr);
	}

	public FKuroAudioEnvironmentInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroAudioEnvironmentInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroAudioEnvironmentInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroAudioEnvironmentInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroAudioEnvironmentInfo(Pointer, MemoryOwner);
	}
}
