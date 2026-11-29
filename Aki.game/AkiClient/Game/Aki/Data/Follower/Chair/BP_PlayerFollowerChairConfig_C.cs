using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Follower.Chair;

[UnrealObjectPath("/Game/Aki/Data/Follower/Chair/BP_PlayerFollowerChairConfig.BP_PlayerFollowerChairConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_PlayerFollowerChairConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Follower/Chair/BP_PlayerFollowerChairConfig.BP_PlayerFollowerChairConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AutoHideDistance;

	internal static int __PropertyOffset_AutoHideDelayMs;

	internal static int __PropertyOffset_MaxSummonHeightUp;

	internal static int __PropertyOffset_MaxSummonHeightDown;

	internal static int __PropertyOffset_GroundProbeDepth;

	internal static int __PropertyOffset_SummonHeightOffset;

	internal static int __PropertyOffset_GroundFlatTolerance;

	internal static int __PropertyOffset_FrontDirection;

	internal static int __PropertyOffset_ReSummonBlockDistance;

	internal static int __PropertyOffset_MinDistanceToOtherChair;

	internal static int __PropertyOffset_MaxWaterDepth;

	internal static int __PropertyOffset_EnableBlockTraceCheck;

	internal static int __PropertyOffset_BlockCheckTraceType;

	internal static int __PropertyOffset_EnableBlockObjectCheck;

	internal static int __PropertyOffset_BlockCheckObjectTypes;

	private TArray<TEnumAsByte<EObjectTypeQuery>>? _BlockCheckObjectTypes;

	internal static int __PropertyOffset_EnableBlockProfileCheck;

	internal static int __PropertyOffset_BlockCheckProfileName;

	private FCollisionProfileName? _BlockCheckProfileName;

	internal static int __PropertyOffset_EnableOverlapCheck;

	internal static int __PropertyOffset_OverlapProfileName;

	private FCollisionProfileName? _OverlapProfileName;

	internal static int __PropertyOffset_EnableTickGroundCheck;

	internal static int __PropertyOffset_TickGroundCheckIntervalMs;

	internal static int __PropertyOffset_OverlapDuration;

	internal static int __PropertyOffset_CheckGroundMobility;

	internal static int __PropertyOffset_EnableTickCheckPlayerMovement;

	internal static int __PropertyOffset_TickCheckPlayerMovementLength;

	internal static int __PropertyOffset_TickPlayerMoveCheckIntervalMs;

	public unsafe float AutoHideDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoHideDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoHideDistance) = value;
		}
	}

	public unsafe float AutoHideDelayMs
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoHideDelayMs);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoHideDelayMs) = value;
		}
	}

	public unsafe float MaxSummonHeightUp
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSummonHeightUp);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSummonHeightUp) = value;
		}
	}

	public unsafe float MaxSummonHeightDown
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSummonHeightDown);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSummonHeightDown) = value;
		}
	}

	public unsafe float GroundProbeDepth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundProbeDepth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundProbeDepth) = value;
		}
	}

	public unsafe float SummonHeightOffset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SummonHeightOffset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SummonHeightOffset) = value;
		}
	}

	public unsafe float GroundFlatTolerance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundFlatTolerance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundFlatTolerance) = value;
		}
	}

	public unsafe FVector FrontDirection
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrontDirection));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrontDirection), value);
		}
	}

	public unsafe float ReSummonBlockDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReSummonBlockDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReSummonBlockDistance) = value;
		}
	}

	public unsafe float MinDistanceToOtherChair
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinDistanceToOtherChair);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinDistanceToOtherChair) = value;
		}
	}

	public unsafe float MaxWaterDepth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxWaterDepth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxWaterDepth) = value;
		}
	}

	public unsafe bool EnableBlockTraceCheck
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableBlockTraceCheck);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableBlockTraceCheck) = value;
		}
	}

	public unsafe TEnumAsByte<ETraceTypeQuery> BlockCheckTraceType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ETraceTypeQuery>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlockCheckTraceType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlockCheckTraceType), value);
		}
	}

	public unsafe bool EnableBlockObjectCheck
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableBlockObjectCheck);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableBlockObjectCheck) = value;
		}
	}

	public TArray<TEnumAsByte<EObjectTypeQuery>> BlockCheckObjectTypes
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BlockCheckObjectTypes ?? (_BlockCheckObjectTypes = new TArray<TEnumAsByte<EObjectTypeQuery>>(((UnrealObject)this).NativePtr + __PropertyOffset_BlockCheckObjectTypes, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EObjectTypeQuery>>(BlockCheckObjectTypes, value);
		}
	}

	public unsafe bool EnableBlockProfileCheck
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableBlockProfileCheck);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableBlockProfileCheck) = value;
		}
	}

	public FCollisionProfileName BlockCheckProfileName
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FCollisionProfileName obj = _BlockCheckProfileName;
			if (obj == null)
			{
				FCollisionProfileName val = new FCollisionProfileName(((UnrealObject)this).NativePtr + __PropertyOffset_BlockCheckProfileName, (UnrealObject)(object)this);
				FCollisionProfileName val2 = val;
				_BlockCheckProfileName = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FCollisionProfileName.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BlockCheckProfileName, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool EnableOverlapCheck
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableOverlapCheck);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableOverlapCheck) = value;
		}
	}

	public FCollisionProfileName OverlapProfileName
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FCollisionProfileName obj = _OverlapProfileName;
			if (obj == null)
			{
				FCollisionProfileName val = new FCollisionProfileName(((UnrealObject)this).NativePtr + __PropertyOffset_OverlapProfileName, (UnrealObject)(object)this);
				FCollisionProfileName val2 = val;
				_OverlapProfileName = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FCollisionProfileName.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_OverlapProfileName, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool EnableTickGroundCheck
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableTickGroundCheck);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableTickGroundCheck) = value;
		}
	}

	public unsafe float TickGroundCheckIntervalMs
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TickGroundCheckIntervalMs);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TickGroundCheckIntervalMs) = value;
		}
	}

	public unsafe float OverlapDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverlapDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverlapDuration) = value;
		}
	}

	public unsafe bool CheckGroundMobility
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckGroundMobility);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckGroundMobility) = value;
		}
	}

	public unsafe bool EnableTickCheckPlayerMovement
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableTickCheckPlayerMovement);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableTickCheckPlayerMovement) = value;
		}
	}

	public unsafe float TickCheckPlayerMovementLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TickCheckPlayerMovementLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TickCheckPlayerMovementLength) = value;
		}
	}

	public unsafe float TickPlayerMoveCheckIntervalMs
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TickPlayerMoveCheckIntervalMs);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TickPlayerMoveCheckIntervalMs) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Follower/Chair/BP_PlayerFollowerChairConfig.BP_PlayerFollowerChairConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_PlayerFollowerChairConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_PlayerFollowerChairConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_PlayerFollowerChairConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
