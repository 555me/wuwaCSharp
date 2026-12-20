using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;

[UnrealObjectPath("/Game/Aki/GamePlay/ConsciousnessManifest/PDA_ConsciousnessManifestFishProfile.PDA_ConsciousnessManifestFishProfile_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PDA_ConsciousnessManifestFishProfile_C : PDA_ConsciousnessManifestProfile_C, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/GamePlay/ConsciousnessManifest/PDA_ConsciousnessManifestFishProfile.PDA_ConsciousnessManifestFishProfile_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MaxAimDistance;

	internal static int __PropertyOffset_WorldTraceChannel;

	internal static int __PropertyOffset_AimTargetTag;

	internal static int __PropertyOffset_AimHalfAngleDegrees;

	internal static int __PropertyOffset_FishUseDynamicScanBounds;

	internal static int __PropertyOffset_FishScanRadiusScale;

	internal static int __PropertyOffset_FishScanRadiusPadding;

	public unsafe float MaxAimDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxAimDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxAimDistance) = value;
		}
	}

	public unsafe TEnumAsByte<ETraceTypeQuery> WorldTraceChannel
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ETraceTypeQuery>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WorldTraceChannel));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WorldTraceChannel), value);
		}
	}

	public unsafe FGameplayTag AimTargetTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimTargetTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimTargetTag), value);
		}
	}

	public unsafe float AimHalfAngleDegrees
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimHalfAngleDegrees);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimHalfAngleDegrees) = value;
		}
	}

	public unsafe bool FishUseDynamicScanBounds
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishUseDynamicScanBounds);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishUseDynamicScanBounds) = value;
		}
	}

	public unsafe float FishScanRadiusScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishScanRadiusScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishScanRadiusScale) = value;
		}
	}

	public unsafe float FishScanRadiusPadding
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishScanRadiusPadding);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishScanRadiusPadding) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/GamePlay/ConsciousnessManifest/PDA_ConsciousnessManifestFishProfile.PDA_ConsciousnessManifestFishProfile_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PDA_ConsciousnessManifestFishProfile_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PDA_ConsciousnessManifestFishProfile_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PDA_ConsciousnessManifestFishProfile_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
