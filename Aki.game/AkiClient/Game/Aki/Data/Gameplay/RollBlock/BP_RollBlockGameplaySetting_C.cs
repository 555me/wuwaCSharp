using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Gameplay.RollBlock;

[UnrealObjectPath("/Game/Aki/Data/Gameplay/RollBlock/BP_RollBlockGameplaySetting.BP_RollBlockGameplaySetting_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_RollBlockGameplaySetting_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/RollBlock/BP_RollBlockGameplaySetting.BP_RollBlockGameplaySetting_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BlockRollTime;

	internal static int __PropertyOffset_BreakableObstacleLinkEffect;

	internal static int __PropertyOffset_BreakableObstacleDestroyLinkEffect;

	internal static int __PropertyOffset_ShowBlockInterval;

	internal static int __PropertyOffset_ShowMistakeTipsCount;

	internal static int __PropertyOffset_RollBlockErrorTipKey;

	internal static int __PropertyOffset_DestroyTime;

	internal static int __PropertyOffset_RollBlockMainTipKey;

	internal static int __PropertyOffset_RollBlockSecondTipKey;

	internal static int __PropertyOffset_RollBlockPhantomTipKey;

	internal static int __PropertyOffset_LightBeamEffect;

	internal static int __PropertyOffset_LightBeamHitEffect;

	internal static int __PropertyOffset_LightBeamHitWallEffect;

	internal static int __PropertyOffset_LightBeamStartEffect;

	internal static int __PropertyOffset_VisionBlockRollTime;

	internal static int __PropertyOffset_BlockDestroyDelayResetTime;

	public unsafe float BlockRollTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlockRollTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlockRollTime) = value;
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> BreakableObstacleLinkEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_BreakableObstacleLinkEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_BreakableObstacleLinkEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> BreakableObstacleDestroyLinkEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_BreakableObstacleDestroyLinkEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_BreakableObstacleDestroyLinkEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe int ShowBlockInterval
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowBlockInterval);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowBlockInterval) = value;
		}
	}

	public unsafe int ShowMistakeTipsCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowMistakeTipsCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowMistakeTipsCount) = value;
		}
	}

	public unsafe string RollBlockErrorTipKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollBlockErrorTipKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollBlockErrorTipKey), value);
		}
	}

	public unsafe float DestroyTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyTime) = value;
		}
	}

	public unsafe string RollBlockMainTipKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollBlockMainTipKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollBlockMainTipKey), value);
		}
	}

	public unsafe string RollBlockSecondTipKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollBlockSecondTipKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollBlockSecondTipKey), value);
		}
	}

	public unsafe string RollBlockPhantomTipKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollBlockPhantomTipKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollBlockPhantomTipKey), value);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> LightBeamEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_LightBeamEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_LightBeamEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> LightBeamHitEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_LightBeamHitEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_LightBeamHitEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> LightBeamHitWallEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_LightBeamHitWallEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_LightBeamHitWallEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> LightBeamStartEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_LightBeamStartEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_LightBeamStartEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe float VisionBlockRollTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VisionBlockRollTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VisionBlockRollTime) = value;
		}
	}

	public unsafe int BlockDestroyDelayResetTime
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlockDestroyDelayResetTime);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlockDestroyDelayResetTime) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Gameplay/RollBlock/BP_RollBlockGameplaySetting.BP_RollBlockGameplaySetting_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_RollBlockGameplaySetting_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_RollBlockGameplaySetting_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_RollBlockGameplaySetting_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
