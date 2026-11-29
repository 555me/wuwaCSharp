using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.DecalShadow;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/DecalShadow/PDA_DecalShadowConfig.PDA_DecalShadowConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PDA_DecalShadowConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/DecalShadow/PDA_DecalShadowConfig.PDA_DecalShadowConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DecalShadowMaterial;

	internal static int __PropertyOffset_DecalBoxScaleHori;

	internal static int __PropertyOffset_DecalBoxScaleVerti;

	internal static int __PropertyOffset_ZDistanceFadeFactor;

	internal static int __PropertyOffset_ZDistanceFadePower;

	public unsafe UMaterialInterface? DecalShadowMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DecalShadowMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DecalShadowMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float DecalBoxScaleHori
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DecalBoxScaleHori);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DecalBoxScaleHori) = value;
		}
	}

	public unsafe float DecalBoxScaleVerti
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DecalBoxScaleVerti);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DecalBoxScaleVerti) = value;
		}
	}

	public unsafe float ZDistanceFadeFactor
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ZDistanceFadeFactor);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ZDistanceFadeFactor) = value;
		}
	}

	public unsafe float ZDistanceFadePower
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ZDistanceFadePower);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ZDistanceFadePower) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/DecalShadow/PDA_DecalShadowConfig.PDA_DecalShadowConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PDA_DecalShadowConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PDA_DecalShadowConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PDA_DecalShadowConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
