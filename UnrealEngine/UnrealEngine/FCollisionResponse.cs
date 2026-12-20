#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CollisionResponse")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 48)]
public class FCollisionResponse : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.CollisionResponse";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ResponseToChannels;

	private FCollisionResponseContainer? _ResponseToChannels;

	public FCollisionResponseContainer ResponseToChannels
	{
		get
		{
			FastCheckIsValid();
			return _ResponseToChannels ?? (_ResponseToChannels = new FCollisionResponseContainer(NativePtr + __PropertyOffset_ResponseToChannels, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FCollisionResponseContainer.StaticStruct(), NativePtr + __PropertyOffset_ResponseToChannels, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.CollisionResponse", ref _ScriptStructPtr);
	}

	public FCollisionResponse()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FCollisionResponse(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FCollisionResponse(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FCollisionResponse(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FCollisionResponse(Pointer, MemoryOwner);
	}
}
