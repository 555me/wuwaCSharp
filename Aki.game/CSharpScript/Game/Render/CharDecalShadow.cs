using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.DecalShadow;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharDecalShadow : CharRenderBase, IStaticVariableResetter
{
	private static bool GlobalEventRegistered;

	private static HashSet<CharDecalShadow> ComponentsSet;

	private bool ShouldCastShadow = true;

	private bool DecalShadowEnabled;

	private bool RealTimeShadowEnabled = true;

	private AActor? CachedOwner;

	private PDA_DecalShadowConfig_C? Config;

	private readonly Dictionary<string, UPrimitiveComponent> PrimitiveComponents = new Dictionary<string, UPrimitiveComponent>();

	private AActor? DecalShadowActor;

	private UDecalComponent? DecalShadowComponent;

	private UMaterialInstanceDynamic? DynamicDecalShadowMaterial;

	private float ShadowOpacity = 1f;

	private static readonly float OpacityThresholdToDisableShadow;

	public bool IsDecalShadowEnabled => DecalShadowEnabled;

	public bool IsRealTimeShadowEnabled => RealTimeShadowEnabled;

	public static void OnSetDecalShadowEnabled(int enable)
	{
		if (enable > 0)
		{
			foreach (CharDecalShadow item in ComponentsSet)
			{
				item.EnableDecalShadow();
			}
			return;
		}
		foreach (CharDecalShadow item2 in ComponentsSet)
		{
			item2.DisableDecalShadow();
		}
	}

	public override void Start()
	{
		CachedOwner = ((UActorComponent)GetRenderingComponent()).GetOwner();
		Config = GetRenderingComponent().DecalShadowConfig;
		if (Config == null)
		{
			Config = RenderDataManager.Instance.GetGlobalDecalShadowConfig();
		}
		if (Config != null)
		{
			CollectPrimitives();
			ComponentsSet.Add(this);
			if (!GlobalEventRegistered)
			{
				EventSystem.Instance.Add(EEventName.SetDecalShadowEnabled, (Delegate)new Action<int>(OnSetDecalShadowEnabled));
				GlobalEventRegistered = true;
			}
			OnInitSuccess();
		}
	}

	public override void Destroy()
	{
		AActor? decalShadowActor = DecalShadowActor;
		if (decalShadowActor != null)
		{
			decalShadowActor.K2_DestroyActor();
		}
		ComponentsSet.Remove(this);
		PrimitiveComponents.Clear();
		DecalShadowActor = null;
		DecalShadowComponent = null;
		DynamicDecalShadowMaterial = null;
	}

	private void CollectPrimitives()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		TArray<UActorComponent> val = CachedOwner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UPrimitiveComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			UPrimitiveComponent val3 = (UPrimitiveComponent)(object)((val2 is UPrimitiveComponent) ? val2 : null);
			if (val3 != null && val3.CastShadow)
			{
				PrimitiveComponents[((UnrealUObject)val3).GetName()] = val3;
			}
		}
	}

	public void AddPrimitiveComponent(string name, UPrimitiveComponent comp)
	{
		RemovePrimitiveComponent(name);
		if (((UnrealObject)comp).IsValid() && comp.CastShadow)
		{
			PrimitiveComponents[name] = comp;
			if (!RealTimeShadowEnabled)
			{
				comp.CastShadow = false;
			}
		}
	}

	public void RemovePrimitiveComponent(string name)
	{
		if (PrimitiveComponents.TryGetValue(name, out UPrimitiveComponent value))
		{
			PrimitiveComponents.Remove(name);
			if (((UnrealObject)value).IsValid())
			{
				value.CastShadow = true;
			}
		}
	}

	public void EnableDecalShadow()
	{
		if (!DecalShadowEnabled && Config != null)
		{
			DecalShadowEnabled = true;
			if (ShouldCastShadow)
			{
				UpdateDecalShadow(visible: true);
			}
		}
	}

	public void DisableDecalShadow()
	{
		if (DecalShadowEnabled)
		{
			DecalShadowEnabled = false;
			if (ShouldCastShadow)
			{
				UpdateDecalShadow(visible: false);
			}
		}
	}

	public void UpdateDecalShadow(bool visible)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		if (visible)
		{
			PDA_DecalShadowConfig_C config = Config;
			if (config == null)
			{
				return;
			}
			AActor cachedOwner = CachedOwner;
			UActorComponent componentByClass = cachedOwner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UCapsuleComponent.StaticClass()));
			UCapsuleComponent val = (UCapsuleComponent)(object)((componentByClass is UCapsuleComponent) ? componentByClass : null);
			if (val == null)
			{
				Log.Instance.Error((ELogModule)24, (ELogAuthor)26, "Decal Shadow找不到胶囊体", new ReadOnlySpan<(string, object)>(("Actor: ", (object)cachedOwner)));
				return;
			}
			if (DecalShadowActor == null)
			{
				DecalShadowActor = ActorSystem.Instance.Spawn(AActor.StaticClass(), new FTransformDouble(), CachedOwner);
				AActor? decalShadowActor = DecalShadowActor;
				TSubclassOf<UActorComponent> val2 = TSubclassOf<UActorComponent>.op_Implicit(UDecalComponent.StaticClass());
				FTransform val3 = new FTransform();
				UActorComponent val4 = decalShadowActor.AddComponentByClass(val2, false, ref val3, false, default(FName));
				DecalShadowComponent = (UDecalComponent?)(object)((val4 is UDecalComponent) ? val4 : null);
				AttachToActorController.Instance.AttachToActor(DecalShadowActor, CachedOwner, EDetachType.DestroyExternal, "CharDecalShadow.EnableDecalShadow", null, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
				AActor? decalShadowActor2 = DecalShadowActor;
				FVector val5 = new FVector(0f, -90f, 0f);
				decalShadowActor2.K2_SetActorRotation(FRotator.MakeFromEuler(ref val5), true);
				FHitResult val6 = new FHitResult();
				DecalShadowActor.D_K2_SetActorRelativeLocation(new FVectorDouble(0.0, 0.0, (double)(0f - val.CapsuleHalfHeight)), false, ref val6, true);
				SetDecalShadowConfig(config, val.CapsuleRadius, val.CapsuleHalfHeight);
			}
			else
			{
				((USceneComponent)DecalShadowComponent).SetVisibility(true, false);
				if (!Info.Instance.IsGameRunning())
				{
					SetDecalShadowConfig(config, val.CapsuleRadius, val.CapsuleHalfHeight);
				}
			}
		}
		else
		{
			UDecalComponent? decalShadowComponent = DecalShadowComponent;
			if (decalShadowComponent != null)
			{
				((USceneComponent)decalShadowComponent).SetVisibility(false, false);
			}
		}
		SetDecalShadowOpacity(ShadowOpacity);
	}

	public void EnableRealTimeShadow()
	{
		if (!RealTimeShadowEnabled)
		{
			RealTimeShadowEnabled = true;
			if (ShouldCastShadow)
			{
				UpdateRealTimeShadow(visible: true);
			}
		}
	}

	public void DisableRealTimeShadow()
	{
		if (RealTimeShadowEnabled)
		{
			RealTimeShadowEnabled = false;
			if (ShouldCastShadow)
			{
				UpdateRealTimeShadow(visible: false);
			}
		}
	}

	public void UpdateRealTimeShadow(bool visible)
	{
		if (visible)
		{
			foreach (UPrimitiveComponent value in PrimitiveComponents.Values)
			{
				value.SetCastShadow(true);
				value.ForceCastShadowInRayTracing = true;
			}
			if (GetRenderingComponent().GetComponent(9) is CharBodyEffect charBodyEffect)
			{
				charBodyEffect.SetCastShadow(castShadow: true);
			}
		}
		else
		{
			foreach (UPrimitiveComponent value2 in PrimitiveComponents.Values)
			{
				value2.SetCastShadow(false);
				value2.ForceCastShadowInRayTracing = false;
			}
			if (GetRenderingComponent().GetComponent(9) is CharBodyEffect charBodyEffect2)
			{
				charBodyEffect2.SetCastShadow(castShadow: false);
			}
		}
		SetRealTimeShadowOpacity(ShadowOpacity);
	}

	public void DisableAllShadow()
	{
		DisableDecalShadow();
		DisableRealTimeShadow();
	}

	public void SetShouldCastShadow(bool castShadow)
	{
		if (castShadow != ShouldCastShadow)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("castShadow", castShadow);
			buffer[1] = ("name", GetRenderingComponent()?.GetCachedOwnerName());
			instance.Info((ELogModule)77, (ELogAuthor)26, "CharDecalShadow SetShouldCastShadow", (ReadOnlySpan<(string, object)>)buffer);
			ShouldCastShadow = castShadow;
			if (castShadow)
			{
				UpdateDecalShadow(DecalShadowEnabled);
				UpdateRealTimeShadow(RealTimeShadowEnabled);
			}
			else
			{
				UpdateDecalShadow(visible: false);
				UpdateRealTimeShadow(visible: false);
			}
		}
	}

	public void SetDecalShadowOpacity(float opacity)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		ShadowOpacity = opacity;
		if (DecalShadowComponent != null && ((UnrealObject)DecalShadowComponent).IsValid() && DecalShadowEnabled && ShouldCastShadow)
		{
			if ((double)opacity < 0.0001)
			{
				((USceneComponent)DecalShadowComponent).SetVisibility(false, false);
				return;
			}
			((USceneComponent)DecalShadowComponent).SetVisibility(true, false);
			DynamicDecalShadowMaterial.SetScalarParameterValue(new FName("Opacity"), opacity);
		}
	}

	public void SetRealTimeShadowOpacity(float opacity)
	{
		ShadowOpacity = opacity;
		if (!RealTimeShadowEnabled || GetRenderingComponent().RenderType != ECharacterRenderingType.Npc || !ShouldCastShadow)
		{
			return;
		}
		bool flag = opacity > OpacityThresholdToDisableShadow;
		foreach (UPrimitiveComponent value in PrimitiveComponents.Values)
		{
			value.SetCastShadow(flag);
			value.ForceCastShadowInRayTracing = flag;
		}
	}

	private void SetDecalShadowConfig(PDA_DecalShadowConfig_C config, float capsuleRadius, float capsuleHalfHeight)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (DecalShadowComponent != null)
		{
			DecalShadowComponent.ZFadingFactor = config.ZDistanceFadeFactor;
			DecalShadowComponent.ZFadingPower = config.ZDistanceFadePower;
			DynamicDecalShadowMaterial = UKismetMaterialLibrary.CreateDynamicMaterialInstance((UObject)(object)DecalShadowComponent, config.DecalShadowMaterial, default(FName), (EMIDCreationFlags)0);
			DecalShadowComponent.SetDecalMaterial((UMaterialInterface)(object)DynamicDecalShadowMaterial);
			double num = 25.0 * (double)config.DecalBoxScaleHori;
			float num2 = capsuleHalfHeight * config.DecalBoxScaleVerti;
			((USceneComponent)DecalShadowComponent).D_SetWorldScale3D(new FVectorDouble((double)num2, num, num));
		}
	}

	public override string GetStatName()
	{
		return "CharDecalShadow";
	}

	public override int GetComponentId()
	{
		return 10;
	}

	static CharDecalShadow()
	{
		GlobalEventRegistered = false;
		OpacityThresholdToDisableShadow = 0.2f;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ComponentsSet = new HashSet<CharDecalShadow>();
		GlobalEventRegistered = false;
	}

	public static void ResetStaticDefaultValue()
	{
		ComponentsSet = null;
		GlobalEventRegistered = false;
	}
}
