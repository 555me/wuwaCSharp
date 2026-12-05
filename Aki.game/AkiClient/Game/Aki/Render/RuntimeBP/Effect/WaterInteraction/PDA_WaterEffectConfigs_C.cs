using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Effect.WaterInteraction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Effect/WaterInteraction/PDA_WaterEffectConfigs.PDA_WaterEffectConfigs_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PDA_WaterEffectConfigs_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Effect/WaterInteraction/PDA_WaterEffectConfigs.PDA_WaterEffectConfigs_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TimeExistAfterDead;

	internal static int __PropertyOffset_FallJumpPositionFix;

	internal static int __PropertyOffset_WaterEffectConfig;

	private SWaterEffectSubConfig? _WaterEffectConfig;

	internal static int __PropertyOffset_SwimIdleEffectRef;

	internal static int __PropertyOffset_SwimNormalEffectRef;

	internal static int __PropertyOffset_SwimFastEffectRef;

	internal static int __PropertyOffset_MaterialEffectConfig;

	private TMap<UPhysicalMaterial, SWaterEffectSubConfig>? _MaterialEffectConfig;

	public unsafe float TimeExistAfterDead
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeExistAfterDead);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeExistAfterDead) = value;
		}
	}

	public unsafe float FallJumpPositionFix
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FallJumpPositionFix);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FallJumpPositionFix) = value;
		}
	}

	public SWaterEffectSubConfig WaterEffectConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _WaterEffectConfig ?? (_WaterEffectConfig = new SWaterEffectSubConfig(((UnrealObject)this).NativePtr + __PropertyOffset_WaterEffectConfig, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SWaterEffectSubConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_WaterEffectConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TSoftObjectPtr<UEffectModelBase> SwimIdleEffectRef
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_SwimIdleEffectRef, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SwimIdleEffectRef, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelBase> SwimNormalEffectRef
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_SwimNormalEffectRef, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SwimNormalEffectRef, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelBase> SwimFastEffectRef
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_SwimFastEffectRef, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SwimFastEffectRef, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TMap<UPhysicalMaterial, SWaterEffectSubConfig> MaterialEffectConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MaterialEffectConfig ?? (_MaterialEffectConfig = new TMap<UPhysicalMaterial, SWaterEffectSubConfig>(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialEffectConfig, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<UPhysicalMaterial, SWaterEffectSubConfig>(MaterialEffectConfig, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Effect/WaterInteraction/PDA_WaterEffectConfigs.PDA_WaterEffectConfigs_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PDA_WaterEffectConfigs_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PDA_WaterEffectConfigs_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PDA_WaterEffectConfigs_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
