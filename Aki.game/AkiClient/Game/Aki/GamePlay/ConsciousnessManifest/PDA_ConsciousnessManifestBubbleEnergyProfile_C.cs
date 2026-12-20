using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;

[UnrealObjectPath("/Game/Aki/GamePlay/ConsciousnessManifest/PDA_ConsciousnessManifestBubbleEnergyProfile.PDA_ConsciousnessManifestBubbleEnergyProfile_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PDA_ConsciousnessManifestBubbleEnergyProfile_C : PDA_ConsciousnessManifestBubbleProfile_C, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/GamePlay/ConsciousnessManifest/PDA_ConsciousnessManifestBubbleEnergyProfile.PDA_ConsciousnessManifestBubbleEnergyProfile_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_UniversalBubbleMinEliminateCount;

	internal static int __PropertyOffset_UniversalBubbleDurationSeconds;

	internal static int __PropertyOffset_RequiredConsecutiveSuccesses;

	internal static int __PropertyOffset_ComboStageGameplayCues;

	private TArray<ST_ConsciousnessManifestBubbleComboStage>? _ComboStageGameplayCues;

	internal static int __PropertyOffset_UniversalBubbleGameplayCueIds;

	private TArray<long>? _UniversalBubbleGameplayCueIds;

	internal static int __PropertyOffset_DefaultAimPreviewBlinkSpeed;

	internal static int __PropertyOffset_SuccessAimPreviewBlinkSpeed;

	public unsafe int UniversalBubbleMinEliminateCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_UniversalBubbleMinEliminateCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_UniversalBubbleMinEliminateCount) = value;
		}
	}

	public unsafe float UniversalBubbleDurationSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UniversalBubbleDurationSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UniversalBubbleDurationSeconds) = value;
		}
	}

	public unsafe int RequiredConsecutiveSuccesses
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RequiredConsecutiveSuccesses);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RequiredConsecutiveSuccesses) = value;
		}
	}

	public TArray<ST_ConsciousnessManifestBubbleComboStage> ComboStageGameplayCues
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ComboStageGameplayCues ?? (_ComboStageGameplayCues = new TArray<ST_ConsciousnessManifestBubbleComboStage>(((UnrealObject)this).NativePtr + __PropertyOffset_ComboStageGameplayCues, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<ST_ConsciousnessManifestBubbleComboStage>(ComboStageGameplayCues, value);
		}
	}

	public TArray<long> UniversalBubbleGameplayCueIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _UniversalBubbleGameplayCueIds ?? (_UniversalBubbleGameplayCueIds = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_UniversalBubbleGameplayCueIds, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(UniversalBubbleGameplayCueIds, value);
		}
	}

	public unsafe float DefaultAimPreviewBlinkSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultAimPreviewBlinkSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultAimPreviewBlinkSpeed) = value;
		}
	}

	public unsafe float SuccessAimPreviewBlinkSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SuccessAimPreviewBlinkSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SuccessAimPreviewBlinkSpeed) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/GamePlay/ConsciousnessManifest/PDA_ConsciousnessManifestBubbleEnergyProfile.PDA_ConsciousnessManifestBubbleEnergyProfile_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PDA_ConsciousnessManifestBubbleEnergyProfile_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PDA_ConsciousnessManifestBubbleEnergyProfile_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PDA_ConsciousnessManifestBubbleEnergyProfile_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
