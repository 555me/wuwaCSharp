using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Camera.CameraDebugTool;

[UnrealObjectPath("/Game/Aki/Data/Camera/CameraDebugTool/SCameraDebugTool_SubCameraModification.SCameraDebugTool_SubCameraModification")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCameraDebugTool_SubCameraModification : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Camera/CameraDebugTool/SCameraDebugTool_SubCameraModification.SCameraDebugTool_SubCameraModification";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_CameraTag;

	internal static int __PropertyOffset_CameraType;

	internal static int __PropertyOffset_CameraPriority;

	internal static int __PropertyOffset_ModifiedProperties;

	private TArray<SCameraDebugTool_CameraProperty>? _ModifiedProperties;

	public unsafe string CameraTag
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraTag));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraTag), value);
		}
	}

	public unsafe string CameraType
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraType));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraType), value);
		}
	}

	public unsafe int CameraPriority
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraPriority);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraPriority) = value;
		}
	}

	public TArray<SCameraDebugTool_CameraProperty> ModifiedProperties
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ModifiedProperties ?? (_ModifiedProperties = new TArray<SCameraDebugTool_CameraProperty>(((UnrealObject)this).NativePtr + __PropertyOffset_ModifiedProperties, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SCameraDebugTool_CameraProperty>(ModifiedProperties, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Camera/CameraDebugTool/SCameraDebugTool_SubCameraModification.SCameraDebugTool_SubCameraModification", ref _ScriptStructPtr));
	}

	public SCameraDebugTool_SubCameraModification()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCameraDebugTool_SubCameraModification(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCameraDebugTool_SubCameraModification(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraDebugTool_SubCameraModification(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraDebugTool_SubCameraModification(Pointer, MemoryOwner);
	}
}
