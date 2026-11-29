using System;
using AkiClient.Game.Aki.Render.RuntimeBP.DecalShadow;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.LensFlare;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.RenderData;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/RenderData/PDA_GlobalRenderDataReference.PDA_GlobalRenderDataReference_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PDA_GlobalRenderDataReference_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/RenderData/PDA_GlobalRenderDataReference.PDA_GlobalRenderDataReference_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GlobalShaderParameters;

	internal static int __PropertyOffset_SceneInteractionShaderParameters;

	internal static int __PropertyOffset_GlobalLensFlareConfig;

	internal static int __PropertyOffset_MPC_ShowBrightness;

	internal static int __PropertyOffset_DefaultDecalShadow;

	internal static int __PropertyOffset_EyesParameters;

	internal static int __PropertyOffset_EmptyMaterial;

	internal static int __PropertyOffset_MPC_ShowColorSetting;

	internal static int __PropertyOffset_MPC_GroundFogMask;

	internal static int __PropertyOffset_MPC_SceneCaptureParameter;

	internal static int __PropertyOffset_MPC_ForGameplayParameter;

	public unsafe UMaterialParameterCollection? GlobalShaderParameters
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalShaderParameters));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalShaderParameters), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialParameterCollection? SceneInteractionShaderParameters
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SceneInteractionShaderParameters));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SceneInteractionShaderParameters), (IUnrealUObject)(object)value);
		}
	}

	public unsafe PDA_ModelLensFlareConfig_C? GlobalLensFlareConfig
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PDA_ModelLensFlareConfig_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalLensFlareConfig));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalLensFlareConfig), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialParameterCollection? MPC_ShowBrightness
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPC_ShowBrightness));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPC_ShowBrightness), (IUnrealUObject)(object)value);
		}
	}

	public unsafe PDA_DecalShadowConfig_C? DefaultDecalShadow
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PDA_DecalShadowConfig_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultDecalShadow));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultDecalShadow), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialParameterCollection? EyesParameters
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EyesParameters));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EyesParameters), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInterface? EmptyMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EmptyMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EmptyMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialParameterCollection? MPC_ShowColorSetting
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPC_ShowColorSetting));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPC_ShowColorSetting), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialParameterCollection? MPC_GroundFogMask
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPC_GroundFogMask));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPC_GroundFogMask), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialParameterCollection? MPC_SceneCaptureParameter
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPC_SceneCaptureParameter));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPC_SceneCaptureParameter), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialParameterCollection? MPC_ForGameplayParameter
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPC_ForGameplayParameter));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPC_ForGameplayParameter), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/RenderData/PDA_GlobalRenderDataReference.PDA_GlobalRenderDataReference_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PDA_GlobalRenderDataReference_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PDA_GlobalRenderDataReference_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PDA_GlobalRenderDataReference_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
