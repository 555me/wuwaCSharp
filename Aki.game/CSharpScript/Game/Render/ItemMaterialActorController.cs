using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class ItemMaterialActorController : ItemMaterialControllerBase
{
	private const string DENG_LONG_MATERIAL_DATA_PATH = "/Game/Aki/Effect/MaterialController/ItemMaterial/3_7_MSTL/DA_Fx_3_7_MSTL_DengLong.DA_Fx_3_7_MSTL_DengLong";

	protected EffectLifeTimeController? LifeTimeController;

	protected AActor Actor;

	protected ItemMaterialControllerActorData Data;

	protected EffectMaterialParameters? ModelParameters;

	protected List<Tuple<UPrimitiveComponent, List<UMaterialInterface>, List<UMaterialInstanceDynamic?>>> CachedMaterials = new List<Tuple<UPrimitiveComponent, List<UMaterialInterface>, List<UMaterialInstanceDynamic>>>();

	protected List<Tuple<UDecalComponent, UMaterialInterface?, UMaterialInstanceDynamic?>> CachedDecalMaterials = new List<Tuple<UDecalComponent, UMaterialInterface, UMaterialInstanceDynamic>>();

	protected List<Tuple<UMaterialInstanceDynamic, FName, UTexture?>> CachedOriginTexPar = new List<Tuple<UMaterialInstanceDynamic, FName, UTexture>>();

	public bool IsValid()
	{
		if (LifeTimeController != null && ((UnrealObject)Actor).IsValid())
		{
			return ((UnrealObject)Data).IsValid();
		}
		return false;
	}

	public ItemMaterialActorController(AActor actor, ItemMaterialControllerActorData data, UPrimitiveComponent? targetComponent = null)
	{
		LifeTimeController = new EffectLifeTimeController(data.StartTime, data.LoopTime, data.EndTime, EEffectLifeTimeType.Auto, Destroy);
		Actor = actor;
		Data = data;
		if (targetComponent != null)
		{
			if (CheckMaterial(targetComponent))
			{
				CachedComponentMaterials(targetComponent);
			}
		}
		else
		{
			ForEachComponent(Actor, (UPrimitiveComponent component) =>
			{
				if (CheckMaterial(component))
				{
					CachedComponentMaterials(component);
				}
			});
			ForEachDecalComponent(Actor, (UDecalComponent decalcomponent) =>
			{
				if (CheckDecalMaterial(decalcomponent))
				{
					CachedDecalComponentMaterials(decalcomponent);
				}
			});
		}
		CollectParameter();
		Play();
	}

	public AActor? GetActor()
	{
		if (!((UnrealObject)Actor).IsValid())
		{
			return null;
		}
		return Actor;
	}

	public ItemMaterialControllerActorData? GetData()
	{
		if (!((UnrealObject)Data).IsValid())
		{
			return null;
		}
		return Data;
	}

	public EffectLifeTimeController? GetLifeTimeController()
	{
		return LifeTimeController;
	}

	public void CollectParameter()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Expected I4, but got Unknown
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		RenderStats.Init();
		ModelParameters = new EffectMaterialParameters();
		ItemMaterialControllerActorData data = Data;
		if (data != null && data.EnableBaseColorScale)
		{
			ModelParameters.CollectFloatConst(RenderConfig.E_Action_UseBaseColorScale, 1f);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_BaseColorScale, Data.BaseColorScale);
		}
		ItemMaterialControllerActorData data2 = Data;
		if (data2 != null && data2.EnableAddEmissionColor)
		{
			ModelParameters.CollectFloatConst(RenderConfig.E_Action_UseEmissionColor, 1f);
			ModelParameters.CollectLinearColorCurve(RenderConfig.E_Action_EmissionColor, Data.AddEmissionColor);
		}
		ItemMaterialControllerActorData data3 = Data;
		if (data3 != null && data3.EnableRimLight)
		{
			ModelParameters.CollectFloatConst(RenderConfig.E_Action_UseRimLight, 1f);
			ModelParameters.CollectLinearColorCurve(RenderConfig.E_Action_RimLightColor, Data.RimLightColor);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_RimPower, Data.RimPower);
		}
		ItemMaterialControllerActorData data4 = Data;
		if (data4 != null && data4.EnableEmissionChange)
		{
			ModelParameters.CollectFloatConst(RenderConfig.E_Action_UseEmissionChange, 1f);
			ModelParameters.CollectLinearColorCurve(RenderConfig.E_Action_EmissionLightColorChangeColor, Data.EmissionLightColorChangeColor);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_EmissionLightColorChangeStrength, Data.EmissionLightColorChangeStrength);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_EmissionLightColorChangeProgress, Data.EmissionLightColorChangeProgress);
		}
		ItemMaterialControllerActorData data5 = Data;
		if (data5 != null && data5.EnableDissolve)
		{
			ModelParameters.CollectFloatConst(RenderConfig.E_Action_UseDissolve, 1f);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_DissolveProgress, Data.DissolveProgress);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_DissolveAdjustment, Data.DissolveAdjustment);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_DissolveEdageWidth, Data.DissolveEdageWidth);
			ModelParameters.CollectLinearColorCurve(RenderConfig.E_Action_DissolveEdageColor, Data.DissolveEdageColor);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_DissolveEdageStrength, Data.DissolveEdageStrength);
			ModelParameters.CollectLinearColorCurve(RenderConfig.E_Action_DissolveTex_S_O, Data.DissolveTexScaleOffset);
			ModelParameters.CollectLinearColorCurve(RenderConfig.E_Action_DissolveTexSpeed, Data.DissolveTexSpeed);
			ECharacterControllerUVSwitch dissolveUv = Data.DissolveUv;
			switch ((int)dissolveUv)
			{
			case 0:
				ModelParameters.CollectLinearColorConst(RenderConfig.E_Tex_DissolveTexUVSwitch, new FLinearColor(1f, 0f, 0f, 0f));
				break;
			case 1:
				ModelParameters.CollectLinearColorConst(RenderConfig.E_Tex_DissolveTexUVSwitch, new FLinearColor(0f, 1f, 0f, 0f));
				break;
			case 2:
				ModelParameters.CollectLinearColorConst(RenderConfig.E_Tex_DissolveTexUVSwitch, new FLinearColor(0f, 0f, 1f, 0f));
				break;
			case 3:
				ModelParameters.CollectLinearColorConst(RenderConfig.E_Tex_DissolveTexUVSwitch, new FLinearColor(0f, 0f, 0f, 1f));
				break;
			}
		}
		ItemMaterialControllerActorData data6 = Data;
		if (data6 != null && data6.EnableScanning)
		{
			ModelParameters.CollectFloatConst(RenderConfig.E_Action_UseScanning, 1f);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_ScanningOutlineMixNoiseStrength, Data.ScanningOutlineMixNoiseStrength);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_ScanningOutlineStrength, Data.ScanningOutlineStrength);
			ModelParameters.CollectLinearColorCurve(RenderConfig.E_Action_ScanningOutlineColor, Data.ScanningOutlineColor);
			ModelParameters.CollectLinearColorCurve(RenderConfig.E_Action_ScanningTex_S_O, Data.ScanningOutlineTexScaleOffset);
		}
		ItemMaterialControllerActorData data7 = Data;
		if (data7 != null && data7.EnablePivotPainterWorldPositionOffset)
		{
			ModelParameters.CollectFloatConst(RenderConfig.E_Action_UsePivotPainterWorldPositionOffset, 1f);
			ModelParameters.CollectLinearColorCurve(RenderConfig.E_Action_PivotPainterTransform, Data.PivotPainterTransform);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_PivotPainter_FloatingThreshold, Data.FloatingThreshold);
		}
		ItemMaterialControllerActorData data8 = Data;
		if (data8 != null && data8.EnableWorldPositionOffset)
		{
			ModelParameters.CollectFloatConst(RenderConfig.E_Action_UseWPO, 1f);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_VertexAnim_TimeDebug, Data.VertexAnimTimeDebug);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_VertexAnim_Frame, Data.VertexAnimFrame);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_SimpleWPO_Normal, Data.WorldPositionOffsetNormal);
			ModelParameters.CollectLinearColorCurve(RenderConfig.E_Action_SimpleWPO_Offset, Data.WorldPositionOffsetOffset);
		}
		ItemMaterialControllerActorData data9 = Data;
		if (data9 != null && data9.DisableFoliageEffect)
		{
			ModelParameters.CollectFloatConst(RenderConfig.E_Action_DisableFoliageEffect, 0f);
		}
		ItemMaterialControllerActorData data10 = Data;
		if (data10 != null && data10.EnableFoliageEffect)
		{
			ModelParameters.CollectFloatConst(RenderConfig.E_Action_DisableFoliageEffect, 1f);
		}
		ItemMaterialControllerActorData data11 = Data;
		if (data11 != null && data11.UseRimlightColorSpecil)
		{
			ModelParameters.CollectFloatConst(RenderConfig.E_Action_UseRimlightColorSpecil, 1f);
			ModelParameters.CollectLinearColorCurve(RenderConfig.E_Action_RimLightColorSpecil, Data.RimLightColorSpecil);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_RimlightColorStrength, Data.RimlightColorStrength);
		}
		ItemMaterialControllerActorData data12 = Data;
		if (data12 != null && data12.UseEmissionTex)
		{
			ModelParameters.CollectFloatConst(RenderConfig.E_Action_UseEmissionTex, 1f);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_EmissionTexStrength, Data.EmissionTexStrength);
		}
		if ((UnrealScriptStructProxy)(object)Data?.SimpleUseFlow != (UnrealScriptStructProxy)null)
		{
			ModelParameters.CollectFloatConst(RenderConfig.E_Action_Simple_UseFlow, 1f);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_Simple_Uspeed, Data.SimpleUspeed);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_Simple_Vspeed, Data.SimpleVspeed);
		}
		ItemMaterialControllerActorData data13 = Data;
		if (data13 != null && data13.EnableQuanXiPinTu)
		{
			ModelParameters.CollectFloatConst(RenderConfig.E_Action_UseQuanXiPinTu, 1f);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_TransparencyQuanXiPinTu, Data.TransparencyQuanXiPinTu);
			ModelParameters.CollectLinearColorCurve(RenderConfig.E_Action_TransparentColorQuanXiPinTu, Data.TransparentColorQuanXiPinTu);
			ModelParameters.CollectLinearColorCurve(RenderConfig.E_Action_OpaqueColorQuanXiPinTu, Data.OpaqueColorQuanXiPinTu);
		}
		ItemMaterialControllerActorData data14 = Data;
		if (data14 != null && data14.EnableQuanXiFengSuo)
		{
			ModelParameters.CollectFloatConst(RenderConfig.E_Action_UseQuanXiFengSuo, 1f);
			ModelParameters.CollectFloatCurve(RenderConfig.E_Action_TransparencyQuanXiFengSuo, Data.TransparencyQuanXiFengSuo);
			ModelParameters.CollectLinearColorCurve(RenderConfig.E_Action_TransparentColorQuanXiFengSuo, Data.TransparentColorQuanXiFengSuo);
		}
		UpdateCustomCurvePar();
	}

	public void UpdateCustomCurvePar()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (Data?.CustomScalarParMap != null)
		{
			TMap<FName, FKuroCurveFloat> customScalarParMap = Data.CustomScalarParMap;
			for (int num = customScalarParMap.Num() - 1; num >= 0; num--)
			{
				FName key = customScalarParMap.GetKey(num);
				FKuroCurveFloat val = customScalarParMap.Get(key);
				if ((UnrealScriptStructProxy)(object)val != (UnrealScriptStructProxy)null)
				{
					ModelParameters?.CollectFloatCurve(key, val);
				}
			}
		}
		if (Data?.CustomColorParMap == null)
		{
			return;
		}
		TMap<FName, FKuroCurveLinearColor> customColorParMap = Data.CustomColorParMap;
		for (int num2 = customColorParMap.Num() - 1; num2 >= 0; num2--)
		{
			FName key2 = customColorParMap.GetKey(num2);
			FKuroCurveLinearColor val2 = customColorParMap.Get(key2);
			if ((UnrealScriptStructProxy)(object)val2 != (UnrealScriptStructProxy)null)
			{
				ModelParameters?.CollectLinearColorCurve(key2, val2);
			}
		}
	}

	public void ApplyCustomTexPar()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		if (Data?.CustomTexParMap == null)
		{
			return;
		}
		bool revertCustomTexParOnDestroy = Data.RevertCustomTexParOnDestroy;
		Enumerator<FName, UTexture> enumerator = Data.CustomTexParMap.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<FName, UTexture> current = enumerator.Current;
				FName key = current.Key;
				UTexture value = current.Value;
				if (value == null || !((UnrealObject)value).IsValid())
				{
					continue;
				}
				foreach (Tuple<UPrimitiveComponent, List<UMaterialInterface>, List<UMaterialInstanceDynamic>> cachedMaterial in CachedMaterials)
				{
					foreach (UMaterialInstanceDynamic item2 in cachedMaterial.Item3)
					{
						if (item2 != null && ((UnrealObject)item2).IsValid())
						{
							if (revertCustomTexParOnDestroy)
							{
								CachedOriginTexPar.Add(Tuple.Create<UMaterialInstanceDynamic, FName, UTexture>(item2, key, item2.K2_GetTextureParameterValue(key)));
							}
							item2.SetTextureParameterValue(key, value);
						}
					}
				}
				foreach (Tuple<UDecalComponent, UMaterialInterface, UMaterialInstanceDynamic> cachedDecalMaterial in CachedDecalMaterials)
				{
					UMaterialInstanceDynamic item = cachedDecalMaterial.Item3;
					if (item != null && ((UnrealObject)item).IsValid())
					{
						if (revertCustomTexParOnDestroy)
						{
							CachedOriginTexPar.Add(Tuple.Create<UMaterialInstanceDynamic, FName, UTexture>(item, key, item.K2_GetTextureParameterValue(key)));
						}
						item.SetTextureParameterValue(key, value);
					}
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public void RevertCustomTexPar()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		for (int num = CachedOriginTexPar.Count - 1; num >= 0; num--)
		{
			Tuple<UMaterialInstanceDynamic, FName, UTexture> tuple = CachedOriginTexPar[num];
			if (((UnrealObject)tuple.Item1).IsValid() && tuple.Item3 != null && ((UnrealObject)tuple.Item3).IsValid())
			{
				tuple.Item1.SetTextureParameterValue(tuple.Item2, tuple.Item3);
			}
		}
		CachedOriginTexPar.Clear();
	}

	public void UpdateParameters(bool forceUpdate)
	{
		if (LifeTimeController == null)
		{
			return;
		}
		foreach (Tuple<UPrimitiveComponent, List<UMaterialInterface>, List<UMaterialInstanceDynamic>> cachedMaterial in CachedMaterials)
		{
			if (cachedMaterial.Item3 == null)
			{
				continue;
			}
			foreach (UMaterialInstanceDynamic item in cachedMaterial.Item3)
			{
				if (item != null && ((UnrealObject)item).IsValid() && ModelParameters != null)
				{
					ModelParameters.Apply((UObject?)(object)item, LifeTimeController.PassTime, forceUpdate);
				}
			}
		}
		foreach (Tuple<UDecalComponent, UMaterialInterface, UMaterialInstanceDynamic> cachedDecalMaterial in CachedDecalMaterials)
		{
			if (cachedDecalMaterial.Item3 != null && ModelParameters != null)
			{
				ModelParameters.Apply((UObject?)(object)cachedDecalMaterial.Item3, LifeTimeController.PassTime, forceUpdate);
			}
		}
	}

	public void Play()
	{
		LifeTimeController?.Play();
		ApplyCustomTexPar();
		UpdateParameters(forceUpdate: true);
	}

	public void Update(float deltaSecond)
	{
		if (IsValid())
		{
			LifeTimeController?.Update(deltaSecond);
			UpdateParameters(forceUpdate: false);
		}
	}

	public void Destroy()
	{
		try
		{
			EffectLifeTimeController? lifeTimeController = LifeTimeController;
			if (lifeTimeController != null && lifeTimeController.IsFinish && IsValid() && UKismetSystemLibrary.GetPathName((UObject)(object)Data) == "/Game/Aki/Effect/MaterialController/ItemMaterial/3_7_MSTL/DA_Fx_3_7_MSTL_DengLong.DA_Fx_3_7_MSTL_DengLong")
			{
				LifeTimeController.JumpToEnd();
				UpdateParameters(forceUpdate: false);
			}
		}
		finally
		{
			RevertCustomTexPar();
			LifeTimeController = null;
		}
	}

	public void Stop(bool immediately = false)
	{
		LifeTimeController?.Stop(immediately);
	}

	public void ForEachComponent(AActor? actor, Action<UPrimitiveComponent> exec)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return;
		}
		TArray<UActorComponent> val = actor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UPrimitiveComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			UPrimitiveComponent val3 = (UPrimitiveComponent)(object)((val2 is UPrimitiveComponent) ? val2 : null);
			if (val3 != null)
			{
				exec(val3);
			}
		}
	}

	public void ForEachDecalComponent(AActor? actor, Action<UDecalComponent> exec)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return;
		}
		TArray<UActorComponent> val = actor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UDecalComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			UDecalComponent val3 = (UDecalComponent)(object)((val2 is UDecalComponent) ? val2 : null);
			if (val3 != null)
			{
				exec(val3);
			}
		}
	}

	public bool CheckMaterial(UPrimitiveComponent? component)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		if (component == null || !((UnrealObject)component).IsValid())
		{
			return false;
		}
		BP_EWorldType worldType = UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldType((UObject)(object)component);
		if ((int)worldType == 2 || (int)worldType == 4)
		{
			int numMaterials = component.GetNumMaterials();
			for (int i = 0; i < numMaterials; i++)
			{
				UMaterialInterface material = component.GetMaterial(i);
				if (material != null && !UKuroRenderingRuntimeBPPluginBPLibrary.MaterialHasParameter_EditorOnly(material, ((object)RenderConfig.E_Action_UseScanning/*cast due to constrained. prefix*/).ToString()))
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool CheckDecalMaterial(UDecalComponent? component)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		if (component == null || !((UnrealObject)component).IsValid())
		{
			return false;
		}
		BP_EWorldType worldType = UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldType((UObject)(object)component);
		if ((int)worldType == 2 || (int)worldType == 4)
		{
			UMaterialInterface decalMaterial = component.GetDecalMaterial();
			if (decalMaterial != null && !UKuroRenderingRuntimeBPPluginBPLibrary.MaterialHasParameter_EditorOnly(decalMaterial, ((object)RenderConfig.E_Action_UseScanning/*cast due to constrained. prefix*/).ToString()))
			{
				return false;
			}
		}
		return true;
	}

	public void CachedComponentMaterials(UPrimitiveComponent? component)
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		if (component == null || !((UnrealObject)component).IsValid())
		{
			return;
		}
		int num = CachedMaterials.FindIndex((Tuple<UPrimitiveComponent, List<UMaterialInterface>, List<UMaterialInstanceDynamic?>> cached) => cached.Item1 == component);
		if (num >= 0)
		{
			return;
		}
		Tuple<UPrimitiveComponent, List<UMaterialInterface>, List<UMaterialInstanceDynamic>> item = Tuple.Create<UPrimitiveComponent, List<UMaterialInterface>, List<UMaterialInstanceDynamic>>(component, new List<UMaterialInterface>(), new List<UMaterialInstanceDynamic>());
		CachedMaterials.Add(item);
		num = CachedMaterials.Count - 1;
		int numMaterials = component.GetNumMaterials();
		for (int num2 = 0; num2 < numMaterials; num2++)
		{
			UMaterialInterface material = component.GetMaterial(num2);
			UMaterialInstanceDynamic val = null;
			CachedMaterials[num].Item2.Add(material);
			if (material == null)
			{
				CachedMaterials[num].Item3.Add(null);
			}
			else
			{
				UMaterialInstanceDynamic val2 = (UMaterialInstanceDynamic)(object)((material is UMaterialInstanceDynamic) ? material : null);
				if (val2 != null)
				{
					val = val2;
					CachedMaterials[num].Item3.Add(val);
				}
				else
				{
					val = component.CreateDynamicMaterialInstance(num2, material, default(FName));
					CachedMaterials[num].Item3.Add(val);
				}
			}
			if (val == null)
			{
				Log.Instance.Error((ELogModule)24, (ELogAuthor)33, "材质控制器 - 使用了空材质", new ReadOnlySpan<(string, object)>(("Actor", (object)((UActorComponent)component).GetOwner())));
			}
		}
	}

	public void CachedDecalComponentMaterials(UDecalComponent? component)
	{
		if (component != null && ((UnrealObject)component).IsValid() && CachedDecalMaterials.FindIndex((Tuple<UDecalComponent, UMaterialInterface?, UMaterialInstanceDynamic?> cached) => cached.Item1 == component) < 0)
		{
			UMaterialInterface decalMaterial = component.GetDecalMaterial();
			UMaterialInstanceDynamic val = null;
			if (decalMaterial == null)
			{
				val = null;
			}
			else
			{
				UMaterialInstanceDynamic val2 = (UMaterialInstanceDynamic)(object)((decalMaterial is UMaterialInstanceDynamic) ? decalMaterial : null);
				val = ((val2 == null) ? component.CreateDynamicMaterialInstance() : val2);
			}
			CachedDecalMaterials.Add(Tuple.Create<UDecalComponent, UMaterialInterface, UMaterialInstanceDynamic>(component, decalMaterial, val));
			if (val == null)
			{
				Log.Instance.Error((ELogModule)24, (ELogAuthor)33, "材质控制器 - 使用了空材质", new ReadOnlySpan<(string, object)>(("Actor", (object)((UActorComponent)component).GetOwner())));
			}
		}
	}

	public void ResetComponentMaterials(UPrimitiveComponent? component)
	{
		if (component == null)
		{
			return;
		}
		int num = CachedMaterials.FindIndex((Tuple<UPrimitiveComponent, List<UMaterialInterface>, List<UMaterialInstanceDynamic?>> cached) => cached.Item1 == component);
		if (num >= 0)
		{
			int numMaterials = component.GetNumMaterials();
			for (int num2 = 0; num2 < numMaterials; num2++)
			{
				component.SetMaterial(num2, CachedMaterials[num].Item2[num2]);
			}
		}
	}
}
