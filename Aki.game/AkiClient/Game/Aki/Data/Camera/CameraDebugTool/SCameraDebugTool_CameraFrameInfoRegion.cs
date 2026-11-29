using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Camera.CameraDebugTool;

[UnrealObjectPath("/Game/Aki/Data/Camera/CameraDebugTool/SCameraDebugTool_CameraFrameInfoRegion.SCameraDebugTool_CameraFrameInfoRegion")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCameraDebugTool_CameraFrameInfoRegion : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Camera/CameraDebugTool/SCameraDebugTool_CameraFrameInfoRegion.SCameraDebugTool_CameraFrameInfoRegion";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_StartFrame;

	internal static int __PropertyOffset_EndFrame;

	internal static int __PropertyOffset_CameraFrameInfoArray;

	private TArray<SCameraDebugTool_CameraFrameInfo>? _CameraFrameInfoArray;

	public unsafe long StartFrame
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartFrame);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartFrame) = value;
		}
	}

	public unsafe long EndFrame
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndFrame);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndFrame) = value;
		}
	}

	public TArray<SCameraDebugTool_CameraFrameInfo> CameraFrameInfoArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CameraFrameInfoArray ?? (_CameraFrameInfoArray = new TArray<SCameraDebugTool_CameraFrameInfo>(((UnrealObject)this).NativePtr + __PropertyOffset_CameraFrameInfoArray, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SCameraDebugTool_CameraFrameInfo>(CameraFrameInfoArray, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Camera/CameraDebugTool/SCameraDebugTool_CameraFrameInfoRegion.SCameraDebugTool_CameraFrameInfoRegion", ref _ScriptStructPtr));
	}

	public SCameraDebugTool_CameraFrameInfoRegion()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCameraDebugTool_CameraFrameInfoRegion(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCameraDebugTool_CameraFrameInfoRegion(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraDebugTool_CameraFrameInfoRegion(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraDebugTool_CameraFrameInfoRegion(Pointer, MemoryOwner);
	}
}
