using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.KuroFrameStatsCaptureResult")]
[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FKuroFrameStatsCaptureResult : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.KuroFrameStatsCaptureResult";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FrameData;

	public unsafe string FrameData
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_FrameData));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_FrameData), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.KuroFrameStatsCaptureResult", ref _ScriptStructPtr);
	}

	public FKuroFrameStatsCaptureResult()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroFrameStatsCaptureResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroFrameStatsCaptureResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroFrameStatsCaptureResult(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroFrameStatsCaptureResult(Pointer, MemoryOwner);
	}
}
