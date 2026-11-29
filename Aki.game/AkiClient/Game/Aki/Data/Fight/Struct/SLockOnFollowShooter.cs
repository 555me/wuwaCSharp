using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Fight.Struct;

[UnrealObjectPath("/Game/Aki/Data/Fight/Struct/SLockOnFollowShooter.SLockOnFollowShooter")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SLockOnFollowShooter : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/Struct/SLockOnFollowShooter.SLockOnFollowShooter";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Enable;

	internal static int __PropertyOffset_GapTime;

	internal static int __PropertyOffset_Distance;

	internal static int __PropertyOffset_Radius;

	internal static int __PropertyOffset_WorldDistanceWeight;

	internal static int __PropertyOffset_ScreenDistanceWeight;

	internal static int __PropertyOffset_CharacterExtraWeight;

	internal static int __PropertyOffset_SceneItemExtraWeight;

	internal static int __PropertyOffset_ArrayAutoAimConfig;

	private TArray<SLockOnFollowShooterAutoAim>? _ArrayAutoAimConfig;

	internal static int __PropertyOffset_LockOnGameplayTagContainer;

	private FGameplayTagContainer? _LockOnGameplayTagContainer;

	internal static int __PropertyOffset_AutoDetectEnableTagContainer;

	private FGameplayTagContainer? _AutoDetectEnableTagContainer;

	internal static int __PropertyOffset_IgnoreLockOnGameplayTagContainer;

	private FGameplayTagContainer? _IgnoreLockOnGameplayTagContainer;

	internal static int __PropertyOffset_AutoShootGameplayTagContainer;

	private FGameplayTagContainer? _AutoShootGameplayTagContainer;

	internal static int __PropertyOffset_CameraForwardDistance;

	internal static int __PropertyOffset_CustomEntityKey;

	internal static int __PropertyOffset_CustomBulletTargetKey;

	internal static int __PropertyOffset_CustomBulletTargetRowNameSet;

	private TSet<string>? _CustomBulletTargetRowNameSet;

	public unsafe bool Enable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enable) = value;
		}
	}

	public unsafe float GapTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GapTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GapTime) = value;
		}
	}

	public unsafe int Distance
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance) = value;
		}
	}

	public unsafe int Radius
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Radius);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Radius) = value;
		}
	}

	public unsafe float WorldDistanceWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WorldDistanceWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WorldDistanceWeight) = value;
		}
	}

	public unsafe float ScreenDistanceWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenDistanceWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenDistanceWeight) = value;
		}
	}

	public unsafe float CharacterExtraWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterExtraWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterExtraWeight) = value;
		}
	}

	public unsafe float SceneItemExtraWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SceneItemExtraWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SceneItemExtraWeight) = value;
		}
	}

	public TArray<SLockOnFollowShooterAutoAim> ArrayAutoAimConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ArrayAutoAimConfig ?? (_ArrayAutoAimConfig = new TArray<SLockOnFollowShooterAutoAim>(((UnrealObject)this).NativePtr + __PropertyOffset_ArrayAutoAimConfig, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SLockOnFollowShooterAutoAim>(ArrayAutoAimConfig, value);
		}
	}

	public FGameplayTagContainer LockOnGameplayTagContainer
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _LockOnGameplayTagContainer;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_LockOnGameplayTagContainer, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_LockOnGameplayTagContainer = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_LockOnGameplayTagContainer, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer AutoDetectEnableTagContainer
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _AutoDetectEnableTagContainer;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_AutoDetectEnableTagContainer, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_AutoDetectEnableTagContainer = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_AutoDetectEnableTagContainer, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer IgnoreLockOnGameplayTagContainer
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _IgnoreLockOnGameplayTagContainer;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreLockOnGameplayTagContainer, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_IgnoreLockOnGameplayTagContainer = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreLockOnGameplayTagContainer, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FGameplayTagContainer AutoShootGameplayTagContainer
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _AutoShootGameplayTagContainer;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_AutoShootGameplayTagContainer, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_AutoShootGameplayTagContainer = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_AutoShootGameplayTagContainer, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float CameraForwardDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraForwardDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraForwardDistance) = value;
		}
	}

	public unsafe string CustomEntityKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomEntityKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomEntityKey), value);
		}
	}

	public unsafe string CustomBulletTargetKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomBulletTargetKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomBulletTargetKey), value);
		}
	}

	public TSet<string> CustomBulletTargetRowNameSet
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomBulletTargetRowNameSet ?? (_CustomBulletTargetRowNameSet = new TSet<string>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomBulletTargetRowNameSet, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TSetExtensions.CopyAssign<string>(CustomBulletTargetRowNameSet, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/Struct/SLockOnFollowShooter.SLockOnFollowShooter", ref _ScriptStructPtr));
	}

	public SLockOnFollowShooter()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SLockOnFollowShooter(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SLockOnFollowShooter(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SLockOnFollowShooter(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SLockOnFollowShooter(Pointer, MemoryOwner);
	}
}
