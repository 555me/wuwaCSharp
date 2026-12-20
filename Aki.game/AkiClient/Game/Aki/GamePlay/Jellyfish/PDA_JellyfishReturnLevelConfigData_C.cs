using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.Jellyfish;

[UnrealObjectPath("/Game/Aki/GamePlay/Jellyfish/PDA_JellyfishReturnLevelConfigData.PDA_JellyfishReturnLevelConfigData_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PDA_JellyfishReturnLevelConfigData_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/GamePlay/Jellyfish/PDA_JellyfishReturnLevelConfigData.PDA_JellyfishReturnLevelConfigData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MaxPathLength;

	internal static int __PropertyOffset_RollbackDistance;

	internal static int __PropertyOffset_ResumeRadius;

	internal static int __PropertyOffset_RecordMinDist;

	internal static int __PropertyOffset_ChaseDuration;

	internal static int __PropertyOffset_BlockerEventTag;

	internal static int __PropertyOffset_ArriveRadius;

	internal static int __PropertyOffset_TrailEffect;

	internal static int __PropertyOffset_ResumeEffect;

	internal static int __PropertyOffset_FollowSocketName;

	internal static int __PropertyOffset_FollowSocketOffset;

	internal static int __PropertyOffset_DisconnectPromptId;

	internal static int __PropertyOffset_EnableDisconnectTrack;

	internal static int __PropertyOffset_DisconnectTrackMarkConfigId;

	internal static int __PropertyOffset_DisconnectTrackScreenEdgeMarginRatio;

	internal static int __PropertyOffset_ResumeLoopAkEvent;

	internal static int __PropertyOffset_BlockerBurstEffect;

	internal static int __PropertyOffset_PickupEffect;

	internal static int __PropertyOffset_BlockerMaterial;

	public unsafe float MaxPathLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxPathLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxPathLength) = value;
		}
	}

	public unsafe float RollbackDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollbackDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollbackDistance) = value;
		}
	}

	public unsafe float ResumeRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResumeRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResumeRadius) = value;
		}
	}

	public unsafe float RecordMinDist
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RecordMinDist);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RecordMinDist) = value;
		}
	}

	public unsafe float ChaseDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChaseDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChaseDuration) = value;
		}
	}

	public unsafe FGameplayTag BlockerEventTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlockerEventTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlockerEventTag), value);
		}
	}

	public unsafe float ArriveRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArriveRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArriveRadius) = value;
		}
	}

	public TSoftObjectPtr<UEffectModelNiagara> TrailEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelNiagara>(((UnrealObject)this).NativePtr + __PropertyOffset_TrailEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_TrailEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelNiagara> ResumeEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelNiagara>(((UnrealObject)this).NativePtr + __PropertyOffset_ResumeEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResumeEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe FName FollowSocketName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowSocketName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowSocketName), value);
		}
	}

	public unsafe FVector FollowSocketOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowSocketOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowSocketOffset), value);
		}
	}

	public unsafe string DisconnectPromptId
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisconnectPromptId));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisconnectPromptId), value);
		}
	}

	public unsafe bool EnableDisconnectTrack
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDisconnectTrack);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDisconnectTrack) = value;
		}
	}

	public unsafe int DisconnectTrackMarkConfigId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisconnectTrackMarkConfigId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisconnectTrackMarkConfigId) = value;
		}
	}

	public unsafe float DisconnectTrackScreenEdgeMarginRatio
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisconnectTrackScreenEdgeMarginRatio);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisconnectTrackScreenEdgeMarginRatio) = value;
		}
	}

	public TSoftObjectPtr<UAkAudioEvent> ResumeLoopAkEvent
	{
		get
		{
			return new TSoftObjectPtr<UAkAudioEvent>(((UnrealObject)this).NativePtr + __PropertyOffset_ResumeLoopAkEvent, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResumeLoopAkEvent, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> BlockerBurstEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_BlockerBurstEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_BlockerBurstEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> PickupEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_PickupEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_PickupEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<PD_CharacterControllerData_C> BlockerMaterial
	{
		get
		{
			return new TSoftObjectPtr<PD_CharacterControllerData_C>(((UnrealObject)this).NativePtr + __PropertyOffset_BlockerMaterial, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_BlockerMaterial, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/GamePlay/Jellyfish/PDA_JellyfishReturnLevelConfigData.PDA_JellyfishReturnLevelConfigData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PDA_JellyfishReturnLevelConfigData_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PDA_JellyfishReturnLevelConfigData_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PDA_JellyfishReturnLevelConfigData_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
