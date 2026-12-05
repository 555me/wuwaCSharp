using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Camera.CameraDebugTool;

[UnrealObjectPath("/Game/Aki/Data/Camera/CameraDebugTool/SCameraDebugTool_CameraFrameInfo.SCameraDebugTool_CameraFrameInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCameraDebugTool_CameraFrameInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Camera/CameraDebugTool/SCameraDebugTool_CameraFrameInfo.SCameraDebugTool_CameraFrameInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FrameNumber;

	internal static int __PropertyOffset_DesiredCameraProps;

	private TMap<string, string>? _DesiredCameraProps;

	internal static int __PropertyOffset_ControllerModifications;

	private TArray<SCameraDebugTool_ControllerModification>? _ControllerModifications;

	internal static int __PropertyOffset_SubCameraModifications;

	private TArray<SCameraDebugTool_SubCameraModification>? _SubCameraModifications;

	internal static int __PropertyOffset_CamerModeInfo;

	private SCameraDebugTool_CameraModeInfo? _CamerModeInfo;

	public unsafe long FrameNumber
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameNumber);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameNumber) = value;
		}
	}

	public TMap<string, string> DesiredCameraProps
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DesiredCameraProps ?? (_DesiredCameraProps = new TMap<string, string>(((UnrealObject)this).NativePtr + __PropertyOffset_DesiredCameraProps, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<string, string>(DesiredCameraProps, value);
		}
	}

	public TArray<SCameraDebugTool_ControllerModification> ControllerModifications
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ControllerModifications ?? (_ControllerModifications = new TArray<SCameraDebugTool_ControllerModification>(((UnrealObject)this).NativePtr + __PropertyOffset_ControllerModifications, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SCameraDebugTool_ControllerModification>(ControllerModifications, value);
		}
	}

	public TArray<SCameraDebugTool_SubCameraModification> SubCameraModifications
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SubCameraModifications ?? (_SubCameraModifications = new TArray<SCameraDebugTool_SubCameraModification>(((UnrealObject)this).NativePtr + __PropertyOffset_SubCameraModifications, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SCameraDebugTool_SubCameraModification>(SubCameraModifications, value);
		}
	}

	public SCameraDebugTool_CameraModeInfo CamerModeInfo
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CamerModeInfo ?? (_CamerModeInfo = new SCameraDebugTool_CameraModeInfo(((UnrealObject)this).NativePtr + __PropertyOffset_CamerModeInfo, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraDebugTool_CameraModeInfo.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CamerModeInfo, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Camera/CameraDebugTool/SCameraDebugTool_CameraFrameInfo.SCameraDebugTool_CameraFrameInfo", ref _ScriptStructPtr));
	}

	public SCameraDebugTool_CameraFrameInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCameraDebugTool_CameraFrameInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCameraDebugTool_CameraFrameInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraDebugTool_CameraFrameInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraDebugTool_CameraFrameInfo(Pointer, MemoryOwner);
	}
}
