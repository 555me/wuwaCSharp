using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;

[UnrealObjectPath("/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMove_CommonConfig.SMotorRailMove_CommonConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMotorRailMove_CommonConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMove_CommonConfig.SMotorRailMove_CommonConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ModifyVehicleTagsOnEnter;

	private TMap<FGameplayTag, bool>? _ModifyVehicleTagsOnEnter;

	internal static int __PropertyOffset_ModifyVehicleTagsOnExit;

	private TMap<FGameplayTag, bool>? _ModifyVehicleTagsOnExit;

	internal static int __PropertyOffset_EnableBlockingCheck;

	internal static int __PropertyOffset_MaxBlockingTimeOut;

	public TMap<FGameplayTag, bool> ModifyVehicleTagsOnEnter
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ModifyVehicleTagsOnEnter ?? (_ModifyVehicleTagsOnEnter = new TMap<FGameplayTag, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_ModifyVehicleTagsOnEnter, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, bool>(ModifyVehicleTagsOnEnter, value);
		}
	}

	public TMap<FGameplayTag, bool> ModifyVehicleTagsOnExit
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ModifyVehicleTagsOnExit ?? (_ModifyVehicleTagsOnExit = new TMap<FGameplayTag, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_ModifyVehicleTagsOnExit, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, bool>(ModifyVehicleTagsOnExit, value);
		}
	}

	public unsafe bool EnableBlockingCheck
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableBlockingCheck);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableBlockingCheck) = value;
		}
	}

	public unsafe float MaxBlockingTimeOut
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxBlockingTimeOut);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxBlockingTimeOut) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMove_CommonConfig.SMotorRailMove_CommonConfig", ref _ScriptStructPtr));
	}

	public SMotorRailMove_CommonConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMotorRailMove_CommonConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMotorRailMove_CommonConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMotorRailMove_CommonConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMotorRailMove_CommonConfig(Pointer, MemoryOwner);
	}
}
