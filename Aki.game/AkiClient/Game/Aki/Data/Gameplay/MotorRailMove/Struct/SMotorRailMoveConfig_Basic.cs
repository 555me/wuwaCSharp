using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;

[UnrealObjectPath("/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMoveConfig_Basic.SMotorRailMoveConfig_Basic")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMotorRailMoveConfig_Basic : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMoveConfig_Basic.SMotorRailMoveConfig_Basic";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MaxDeltaTimeForMoveUpdate;

	internal static int __PropertyOffset_DefaultMoveSpeed;

	internal static int __PropertyOffset_AllowUseSkillIds;

	private TSet<int>? _AllowUseSkillIds;

	internal static int __PropertyOffset_AutoEnterRailCdAfterLeaveRailMove;

	internal static int __PropertyOffset_AutoEnterRailCdAfterLeaveRail;

	internal static int __PropertyOffset_ClientEventHandlers;

	private TMap<FGameplayTag, SMotorRailMove_EventHandler>? _ClientEventHandlers;

	internal static int __PropertyOffset_ModifyVehicleTagsOnEnterRail;

	private TMap<FGameplayTag, bool>? _ModifyVehicleTagsOnEnterRail;

	internal static int __PropertyOffset_ModifyVehicleTagsOnLeaveRail;

	private TMap<FGameplayTag, bool>? _ModifyVehicleTagsOnLeaveRail;

	internal static int __PropertyOffset_ModifyVehicleBuffsOnEnterRail;

	private TMap<long, bool>? _ModifyVehicleBuffsOnEnterRail;

	internal static int __PropertyOffset_ModifyVehicleBuffsOnLeaveRail;

	private TMap<long, bool>? _ModifyVehicleBuffsOnLeaveRail;

	internal static int __PropertyOffset_ModifyDriverPlayerTagsOnEnterRail;

	private TMap<FGameplayTag, bool>? _ModifyDriverPlayerTagsOnEnterRail;

	internal static int __PropertyOffset_ModifyDriverPlayerTagsOnLeaveRail;

	private TMap<FGameplayTag, bool>? _ModifyDriverPlayerTagsOnLeaveRail;

	internal static int __PropertyOffset_ModifyDriverBuffsOnEnterRail;

	private TMap<long, bool>? _ModifyDriverBuffsOnEnterRail;

	internal static int __PropertyOffset_ModifyDriverBuffsOnLeaveRail;

	private TMap<long, bool>? _ModifyDriverBuffsOnLeaveRail;

	public unsafe float MaxDeltaTimeForMoveUpdate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxDeltaTimeForMoveUpdate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxDeltaTimeForMoveUpdate) = value;
		}
	}

	public unsafe float DefaultMoveSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultMoveSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultMoveSpeed) = value;
		}
	}

	public TSet<int> AllowUseSkillIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AllowUseSkillIds ?? (_AllowUseSkillIds = new TSet<int>(((UnrealObject)this).NativePtr + __PropertyOffset_AllowUseSkillIds, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TSetExtensions.CopyAssign<int>(AllowUseSkillIds, value);
		}
	}

	public unsafe float AutoEnterRailCdAfterLeaveRailMove
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoEnterRailCdAfterLeaveRailMove);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoEnterRailCdAfterLeaveRailMove) = value;
		}
	}

	public unsafe float AutoEnterRailCdAfterLeaveRail
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoEnterRailCdAfterLeaveRail);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoEnterRailCdAfterLeaveRail) = value;
		}
	}

	public TMap<FGameplayTag, SMotorRailMove_EventHandler> ClientEventHandlers
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ClientEventHandlers ?? (_ClientEventHandlers = new TMap<FGameplayTag, SMotorRailMove_EventHandler>(((UnrealObject)this).NativePtr + __PropertyOffset_ClientEventHandlers, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, SMotorRailMove_EventHandler>(ClientEventHandlers, value);
		}
	}

	public TMap<FGameplayTag, bool> ModifyVehicleTagsOnEnterRail
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ModifyVehicleTagsOnEnterRail ?? (_ModifyVehicleTagsOnEnterRail = new TMap<FGameplayTag, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_ModifyVehicleTagsOnEnterRail, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, bool>(ModifyVehicleTagsOnEnterRail, value);
		}
	}

	public TMap<FGameplayTag, bool> ModifyVehicleTagsOnLeaveRail
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ModifyVehicleTagsOnLeaveRail ?? (_ModifyVehicleTagsOnLeaveRail = new TMap<FGameplayTag, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_ModifyVehicleTagsOnLeaveRail, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, bool>(ModifyVehicleTagsOnLeaveRail, value);
		}
	}

	public TMap<long, bool> ModifyVehicleBuffsOnEnterRail
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ModifyVehicleBuffsOnEnterRail ?? (_ModifyVehicleBuffsOnEnterRail = new TMap<long, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_ModifyVehicleBuffsOnEnterRail, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<long, bool>(ModifyVehicleBuffsOnEnterRail, value);
		}
	}

	public TMap<long, bool> ModifyVehicleBuffsOnLeaveRail
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ModifyVehicleBuffsOnLeaveRail ?? (_ModifyVehicleBuffsOnLeaveRail = new TMap<long, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_ModifyVehicleBuffsOnLeaveRail, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<long, bool>(ModifyVehicleBuffsOnLeaveRail, value);
		}
	}

	public TMap<FGameplayTag, bool> ModifyDriverPlayerTagsOnEnterRail
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ModifyDriverPlayerTagsOnEnterRail ?? (_ModifyDriverPlayerTagsOnEnterRail = new TMap<FGameplayTag, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_ModifyDriverPlayerTagsOnEnterRail, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, bool>(ModifyDriverPlayerTagsOnEnterRail, value);
		}
	}

	public TMap<FGameplayTag, bool> ModifyDriverPlayerTagsOnLeaveRail
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ModifyDriverPlayerTagsOnLeaveRail ?? (_ModifyDriverPlayerTagsOnLeaveRail = new TMap<FGameplayTag, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_ModifyDriverPlayerTagsOnLeaveRail, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, bool>(ModifyDriverPlayerTagsOnLeaveRail, value);
		}
	}

	public TMap<long, bool> ModifyDriverBuffsOnEnterRail
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ModifyDriverBuffsOnEnterRail ?? (_ModifyDriverBuffsOnEnterRail = new TMap<long, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_ModifyDriverBuffsOnEnterRail, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<long, bool>(ModifyDriverBuffsOnEnterRail, value);
		}
	}

	public TMap<long, bool> ModifyDriverBuffsOnLeaveRail
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ModifyDriverBuffsOnLeaveRail ?? (_ModifyDriverBuffsOnLeaveRail = new TMap<long, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_ModifyDriverBuffsOnLeaveRail, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<long, bool>(ModifyDriverBuffsOnLeaveRail, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Gameplay/MotorRailMove/Struct/SMotorRailMoveConfig_Basic.SMotorRailMoveConfig_Basic", ref _ScriptStructPtr));
	}

	public SMotorRailMoveConfig_Basic()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMotorRailMoveConfig_Basic(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMotorRailMoveConfig_Basic(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMotorRailMoveConfig_Basic(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMotorRailMoveConfig_Basic(Pointer, MemoryOwner);
	}
}
