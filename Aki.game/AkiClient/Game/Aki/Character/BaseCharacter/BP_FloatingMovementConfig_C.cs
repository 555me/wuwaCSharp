using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/BP_FloatingMovementConfig.BP_FloatingMovementConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_FloatingMovementConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/BP_FloatingMovementConfig.BP_FloatingMovementConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MoveSpeed;

	internal static int __PropertyOffset_SprintSpeed;

	internal static int __PropertyOffset_TurnSpeedDeg;

	internal static int __PropertyOffset_AirEnergyConsumption;

	internal static int __PropertyOffset_RiseEnergyConsumption;

	internal static int __PropertyOffset_DropEnergyConsumption;

	internal static int __PropertyOffset_DodgeEnergyConsumption;

	internal static int __PropertyOffset_MoveEnergyConsumption;

	internal static int __PropertyOffset_FastMoveEnergyConsumption;

	internal static int __PropertyOffset_SprintEnergyConsumption;

	internal static int __PropertyOffset_EnergyRecoverSpeed;

	internal static int __PropertyOffset_EnergyRecoverCoolDownTime;

	internal static int __PropertyOffset_AirCriticalHeight;

	internal static int __PropertyOffset_CloseToGroundHeight;

	internal static int __PropertyOffset_RiseSpeed;

	internal static int __PropertyOffset_DropSpeed;

	internal static int __PropertyOffset_AnimLerpAlpha;

	internal static int __PropertyOffset_SpeedAcceleration;

	internal static int __PropertyOffset_DirectionLerpAlpha;

	internal static int __PropertyOffset_ForbidRotationTagList;

	private FGameplayTagContainer? _ForbidRotationTagList;

	internal static int __PropertyOffset_DefaultMode;

	private SFloatingMovementState? _DefaultMode;

	internal static int __PropertyOffset_FloatingMode;

	private SFloatingMovementState? _FloatingMode;

	internal static int __PropertyOffset_RiseMode;

	private SFloatingMovementState? _RiseMode;

	internal static int __PropertyOffset_DropMode;

	private SFloatingMovementState? _DropMode;

	internal static int __PropertyOffset_WalkMode;

	private SFloatingMovementState? _WalkMode;

	internal static int __PropertyOffset_ForbidCloseToGrounTagList;

	private FGameplayTagContainer? _ForbidCloseToGrounTagList;

	public unsafe int MoveSpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveSpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveSpeed) = value;
		}
	}

	public unsafe int SprintSpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintSpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintSpeed) = value;
		}
	}

	public unsafe int TurnSpeedDeg
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnSpeedDeg);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnSpeedDeg) = value;
		}
	}

	public unsafe int AirEnergyConsumption
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AirEnergyConsumption);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AirEnergyConsumption) = value;
		}
	}

	public unsafe int RiseEnergyConsumption
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RiseEnergyConsumption);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RiseEnergyConsumption) = value;
		}
	}

	public unsafe int DropEnergyConsumption
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DropEnergyConsumption);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DropEnergyConsumption) = value;
		}
	}

	public unsafe int DodgeEnergyConsumption
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DodgeEnergyConsumption);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DodgeEnergyConsumption) = value;
		}
	}

	public unsafe int MoveEnergyConsumption
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveEnergyConsumption);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveEnergyConsumption) = value;
		}
	}

	public unsafe int FastMoveEnergyConsumption
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FastMoveEnergyConsumption);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FastMoveEnergyConsumption) = value;
		}
	}

	public unsafe int SprintEnergyConsumption
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintEnergyConsumption);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintEnergyConsumption) = value;
		}
	}

	public unsafe int EnergyRecoverSpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnergyRecoverSpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnergyRecoverSpeed) = value;
		}
	}

	public unsafe int EnergyRecoverCoolDownTime
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnergyRecoverCoolDownTime);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnergyRecoverCoolDownTime) = value;
		}
	}

	public unsafe int AirCriticalHeight
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AirCriticalHeight);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AirCriticalHeight) = value;
		}
	}

	public unsafe int CloseToGroundHeight
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CloseToGroundHeight);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CloseToGroundHeight) = value;
		}
	}

	public unsafe int RiseSpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RiseSpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RiseSpeed) = value;
		}
	}

	public unsafe int DropSpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DropSpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DropSpeed) = value;
		}
	}

	public unsafe float AnimLerpAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimLerpAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimLerpAlpha) = value;
		}
	}

	public unsafe float SpeedAcceleration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpeedAcceleration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpeedAcceleration) = value;
		}
	}

	public unsafe float DirectionLerpAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DirectionLerpAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DirectionLerpAlpha) = value;
		}
	}

	public FGameplayTagContainer ForbidRotationTagList
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _ForbidRotationTagList;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_ForbidRotationTagList, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_ForbidRotationTagList = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ForbidRotationTagList, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SFloatingMovementState DefaultMode
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DefaultMode ?? (_DefaultMode = new SFloatingMovementState(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultMode, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFloatingMovementState.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DefaultMode, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SFloatingMovementState FloatingMode
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FloatingMode ?? (_FloatingMode = new SFloatingMovementState(((UnrealObject)this).NativePtr + __PropertyOffset_FloatingMode, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFloatingMovementState.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_FloatingMode, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SFloatingMovementState RiseMode
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RiseMode ?? (_RiseMode = new SFloatingMovementState(((UnrealObject)this).NativePtr + __PropertyOffset_RiseMode, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFloatingMovementState.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_RiseMode, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SFloatingMovementState DropMode
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DropMode ?? (_DropMode = new SFloatingMovementState(((UnrealObject)this).NativePtr + __PropertyOffset_DropMode, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFloatingMovementState.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DropMode, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SFloatingMovementState WalkMode
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _WalkMode ?? (_WalkMode = new SFloatingMovementState(((UnrealObject)this).NativePtr + __PropertyOffset_WalkMode, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFloatingMovementState.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_WalkMode, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer ForbidCloseToGrounTagList
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _ForbidCloseToGrounTagList;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_ForbidCloseToGrounTagList, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_ForbidCloseToGrounTagList = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ForbidCloseToGrounTagList, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/BP_FloatingMovementConfig.BP_FloatingMovementConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_FloatingMovementConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_FloatingMovementConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_FloatingMovementConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
