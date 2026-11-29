using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.NPC.GPUNPC.BP.CrowdAi;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Gameplay.SunSpirit;

[UnrealObjectPath("/Game/Aki/Data/Gameplay/SunSpirit/BP_SunSpiritConfig.BP_SunSpiritConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SunSpiritConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/SunSpirit/BP_SunSpiritConfig.BP_SunSpiritConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CrowdAiConfig;

	internal static int __PropertyOffset_CrowdAiSystemIndex;

	internal static int __PropertyOffset_AroundPlayerPosQueryRadius;

	internal static int __PropertyOffset_AroundPlayerPosQueryBoidRadius;

	internal static int __PropertyOffset_AroundPlayerPosQueryMaxTryCount;

	internal static int __PropertyOffset_FlyingEffectMaxDist;

	internal static int __PropertyOffset_FlyingEffectMinDist;

	internal static int __PropertyOffset_FlyingEffectUpdateFailMaxTimeSec;

	internal static int __PropertyOffset_FlyingEffectUpdateFailMaxCount;

	internal static int __PropertyOffset_FlyingEffectMaxFlyingDuration;

	internal static int __PropertyOffset_FlyingEffectDa;

	internal static int __PropertyOffset_FlyFromPlayerToGearInOrderFromMinToMax;

	internal static int __PropertyOffset_FlyFromPlayerToGearDelayInterval;

	internal static int __PropertyOffset_FlyFromPlayerToGearWaitTimeBeforeFly;

	internal static int __PropertyOffset_FlyFromPlayerToGearSpeedForCalc;

	internal static int __PropertyOffset_FlyFromPlayerToGearDefaultDuration;

	internal static int __PropertyOffset_FlyFromGearToPlayerInOrderFromMinToMax;

	internal static int __PropertyOffset_FlyFromGearToPlayerDelayInterval;

	internal static int __PropertyOffset_FlyFromGearToPlayerWaitTimeBeforeFly;

	internal static int __PropertyOffset_FlyFromGearToPlayerSpeedForCalc;

	internal static int __PropertyOffset_FlyFromGearToPlayerDefaultDuration;

	internal static int __PropertyOffset_FlyFromGearToPlayerMaxOffsetForReQueryTargetLoc;

	internal static int __PropertyOffset_LauncherHintUiAnchorOffset;

	internal static int __PropertyOffset_LauncherHintUiPosLerpSpeed;

	internal static int __PropertyOffset_CharacterHintUiAnchorOffset;

	internal static int __PropertyOffset_CharacterHintUiPosLerpSpeed;

	internal static int __PropertyOffset_CharacterHintUiShowDurationWhenUpdate;

	public unsafe BP_CrowdAiConfig_C? CrowdAiConfig
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_CrowdAiConfig_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CrowdAiConfig));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CrowdAiConfig), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int CrowdAiSystemIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CrowdAiSystemIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CrowdAiSystemIndex) = value;
		}
	}

	public unsafe float AroundPlayerPosQueryRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AroundPlayerPosQueryRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AroundPlayerPosQueryRadius) = value;
		}
	}

	public unsafe float AroundPlayerPosQueryBoidRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AroundPlayerPosQueryBoidRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AroundPlayerPosQueryBoidRadius) = value;
		}
	}

	public unsafe int AroundPlayerPosQueryMaxTryCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AroundPlayerPosQueryMaxTryCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AroundPlayerPosQueryMaxTryCount) = value;
		}
	}

	public unsafe float FlyingEffectMaxDist
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyingEffectMaxDist);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyingEffectMaxDist) = value;
		}
	}

	public unsafe float FlyingEffectMinDist
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyingEffectMinDist);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyingEffectMinDist) = value;
		}
	}

	public unsafe float FlyingEffectUpdateFailMaxTimeSec
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyingEffectUpdateFailMaxTimeSec);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyingEffectUpdateFailMaxTimeSec) = value;
		}
	}

	public unsafe int FlyingEffectUpdateFailMaxCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyingEffectUpdateFailMaxCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyingEffectUpdateFailMaxCount) = value;
		}
	}

	public unsafe float FlyingEffectMaxFlyingDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyingEffectMaxFlyingDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyingEffectMaxFlyingDuration) = value;
		}
	}

	public TSoftObjectPtr<UEffectModelBase> FlyingEffectDa
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_FlyingEffectDa, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_FlyingEffectDa, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe bool FlyFromPlayerToGearInOrderFromMinToMax
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromPlayerToGearInOrderFromMinToMax);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromPlayerToGearInOrderFromMinToMax) = value;
		}
	}

	public unsafe float FlyFromPlayerToGearDelayInterval
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromPlayerToGearDelayInterval);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromPlayerToGearDelayInterval) = value;
		}
	}

	public unsafe float FlyFromPlayerToGearWaitTimeBeforeFly
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromPlayerToGearWaitTimeBeforeFly);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromPlayerToGearWaitTimeBeforeFly) = value;
		}
	}

	public unsafe float FlyFromPlayerToGearSpeedForCalc
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromPlayerToGearSpeedForCalc);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromPlayerToGearSpeedForCalc) = value;
		}
	}

	public unsafe float FlyFromPlayerToGearDefaultDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromPlayerToGearDefaultDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromPlayerToGearDefaultDuration) = value;
		}
	}

	public unsafe bool FlyFromGearToPlayerInOrderFromMinToMax
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromGearToPlayerInOrderFromMinToMax);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromGearToPlayerInOrderFromMinToMax) = value;
		}
	}

	public unsafe float FlyFromGearToPlayerDelayInterval
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromGearToPlayerDelayInterval);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromGearToPlayerDelayInterval) = value;
		}
	}

	public unsafe float FlyFromGearToPlayerWaitTimeBeforeFly
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromGearToPlayerWaitTimeBeforeFly);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromGearToPlayerWaitTimeBeforeFly) = value;
		}
	}

	public unsafe float FlyFromGearToPlayerSpeedForCalc
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromGearToPlayerSpeedForCalc);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromGearToPlayerSpeedForCalc) = value;
		}
	}

	public unsafe float FlyFromGearToPlayerDefaultDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromGearToPlayerDefaultDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromGearToPlayerDefaultDuration) = value;
		}
	}

	public unsafe float FlyFromGearToPlayerMaxOffsetForReQueryTargetLoc
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromGearToPlayerMaxOffsetForReQueryTargetLoc);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyFromGearToPlayerMaxOffsetForReQueryTargetLoc) = value;
		}
	}

	public unsafe FVector2D LauncherHintUiAnchorOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LauncherHintUiAnchorOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LauncherHintUiAnchorOffset), value);
		}
	}

	public unsafe FVector2D LauncherHintUiPosLerpSpeed
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LauncherHintUiPosLerpSpeed));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LauncherHintUiPosLerpSpeed), value);
		}
	}

	public unsafe FVector2D CharacterHintUiAnchorOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterHintUiAnchorOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterHintUiAnchorOffset), value);
		}
	}

	public unsafe FVector2D CharacterHintUiPosLerpSpeed
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterHintUiPosLerpSpeed));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterHintUiPosLerpSpeed), value);
		}
	}

	public unsafe float CharacterHintUiShowDurationWhenUpdate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterHintUiShowDurationWhenUpdate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterHintUiShowDurationWhenUpdate) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Gameplay/SunSpirit/BP_SunSpiritConfig.BP_SunSpiritConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SunSpiritConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SunSpiritConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SunSpiritConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
