using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;

[UnrealObjectPath("/Game/Aki/GamePlay/ConsciousnessManifest/PDA_ConsciousnessManifestProfile.PDA_ConsciousnessManifestProfile_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PDA_ConsciousnessManifestProfile_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/GamePlay/ConsciousnessManifest/PDA_ConsciousnessManifestProfile.PDA_ConsciousnessManifestProfile_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SpecificScanType;

	internal static int __PropertyOffset_InRangeStateTag;

	internal static int __PropertyOffset_OutOfRangeStateTag;

	internal static int __PropertyOffset_ScanStartRadius;

	internal static int __PropertyOffset_ScanMaxRadius;

	internal static int __PropertyOffset_ScanExpandDuration;

	internal static int __PropertyOffset_ScanRadiusCurve;

	internal static int __PropertyOffset_NiagaraRadiusParameter;

	internal static int __PropertyOffset_ExitEventTag;

	internal static int __PropertyOffset_ScanEffectGroup;

	internal static int __PropertyOffset_ScanPostProcessModel;

	internal static int __PropertyOffset_PostProcessRadiusParameter;

	internal static int __PropertyOffset_PostProcessMaxRadius;

	internal static int __PropertyOffset_PostProcessPercentParameter;

	public unsafe int SpecificScanType
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecificScanType);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpecificScanType) = value;
		}
	}

	public unsafe FGameplayTag InRangeStateTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InRangeStateTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InRangeStateTag), value);
		}
	}

	public unsafe FGameplayTag OutOfRangeStateTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutOfRangeStateTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutOfRangeStateTag), value);
		}
	}

	public unsafe float ScanStartRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanStartRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanStartRadius) = value;
		}
	}

	public unsafe float ScanMaxRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanMaxRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanMaxRadius) = value;
		}
	}

	public unsafe float ScanExpandDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanExpandDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanExpandDuration) = value;
		}
	}

	public unsafe UCurveFloat? ScanRadiusCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanRadiusCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanRadiusCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FName NiagaraRadiusParameter
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_NiagaraRadiusParameter));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_NiagaraRadiusParameter), value);
		}
	}

	public unsafe FGameplayTag ExitEventTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExitEventTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExitEventTag), value);
		}
	}

	public unsafe EffectModelGroup? ScanEffectGroup
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<EffectModelGroup>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanEffectGroup));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanEffectGroup), (IUnrealUObject)(object)value);
		}
	}

	public unsafe EffectModelPostProcess? ScanPostProcessModel
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<EffectModelPostProcess>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanPostProcessModel));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScanPostProcessModel), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FName PostProcessRadiusParameter
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PostProcessRadiusParameter));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PostProcessRadiusParameter), value);
		}
	}

	public unsafe float PostProcessMaxRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PostProcessMaxRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PostProcessMaxRadius) = value;
		}
	}

	public unsafe FName PostProcessPercentParameter
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PostProcessPercentParameter));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PostProcessPercentParameter), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/GamePlay/ConsciousnessManifest/PDA_ConsciousnessManifestProfile.PDA_ConsciousnessManifestProfile_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PDA_ConsciousnessManifestProfile_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PDA_ConsciousnessManifestProfile_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PDA_ConsciousnessManifestProfile_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
