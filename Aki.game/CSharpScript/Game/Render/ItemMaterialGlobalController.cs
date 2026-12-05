using UnrealEngine;

namespace CSharpScript.Game.Render;

public class ItemMaterialGlobalController : ItemMaterialControllerBase
{
	protected EffectLifeTimeController? LifeTimeController;

	protected UObject WorldContentObject;

	protected ItemMaterialControllerGlobalData Data;

	protected UMaterialParameterCollection? ParameterCollection;

	public bool IsValid()
	{
		if (ParameterCollection != null && ((UnrealObject)ParameterCollection).IsValid())
		{
			if (WorldContentObject != null)
			{
				return ((UnrealObject)WorldContentObject).IsValid();
			}
			return false;
		}
		return false;
	}

	public ItemMaterialGlobalController(UObject worldContentObject, ItemMaterialControllerGlobalData data)
	{
		LifeTimeController = new EffectLifeTimeController(data.StartTime, data.LoopTime, data.EndTime, EEffectLifeTimeType.Auto, Destroy);
		WorldContentObject = worldContentObject;
		Data = data;
		Play();
	}

	public void UpdateParameters(bool forceUpdate)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		if (!IsValid())
		{
			return;
		}
		if (Data.EnableBaseColorScale && (forceUpdate || Data.BaseColorScale.bUseCurve))
		{
			FKuroCurveFloat baseColorScale = Data.BaseColorScale;
			float value_Float = UKuroCurveLibrary.GetValue_Float(ref baseColorScale, LifeTimeController.PassTime);
			UKismetMaterialLibrary.SetScalarParameterValue(WorldContentObject, ParameterCollection, RenderConfig.E_Action_GlobalBaseColorScale, value_Float);
		}
		if (Data.EnableAddEmissionColor && (forceUpdate || Data.AddEmissionColor.bUseCurve))
		{
			FKuroCurveLinearColor addEmissionColor = Data.AddEmissionColor;
			FLinearColor value_LinearColor = UKuroCurveLibrary.GetValue_LinearColor(ref addEmissionColor, LifeTimeController.PassTime);
			UKismetMaterialLibrary.SetVectorParameterValue(WorldContentObject, ParameterCollection, RenderConfig.E_Action_GlobalAddEmissionColor, ref value_LinearColor);
		}
		if (Data.EnableScanningOutline)
		{
			if (forceUpdate || Data.ScanningOutlineColor.bUseCurve)
			{
				FKuroCurveLinearColor addEmissionColor = Data.ScanningOutlineColor;
				FLinearColor value_LinearColor2 = UKuroCurveLibrary.GetValue_LinearColor(ref addEmissionColor, LifeTimeController.PassTime);
				UKismetMaterialLibrary.SetVectorParameterValue(WorldContentObject, ParameterCollection, RenderConfig.E_Action_ScanningOutline, ref value_LinearColor2);
			}
			if (forceUpdate || Data.ScanningOutlineWidth.bUseCurve)
			{
				FKuroCurveFloat baseColorScale = Data.ScanningOutlineWidth;
				float value_Float2 = UKuroCurveLibrary.GetValue_Float(ref baseColorScale, LifeTimeController.PassTime);
				UKismetMaterialLibrary.SetScalarParameterValue(WorldContentObject, ParameterCollection, RenderConfig.OutlineWidth, value_Float2);
			}
			if (forceUpdate || Data.ScanningBrokenTexScaleOffset.bUseCurve)
			{
				FKuroCurveLinearColor addEmissionColor = Data.ScanningBrokenTexScaleOffset;
				FLinearColor value_LinearColor3 = UKuroCurveLibrary.GetValue_LinearColor(ref addEmissionColor, LifeTimeController.PassTime);
				UKismetMaterialLibrary.SetVectorParameterValue(WorldContentObject, ParameterCollection, RenderConfig.BrokenTex_S_O, ref value_LinearColor3);
			}
			if (forceUpdate || Data.ScanningOutlineTexScaleOffset.bUseCurve)
			{
				FKuroCurveLinearColor addEmissionColor = Data.ScanningOutlineTexScaleOffset;
				FLinearColor value_LinearColor4 = UKuroCurveLibrary.GetValue_LinearColor(ref addEmissionColor, LifeTimeController.PassTime);
				UKismetMaterialLibrary.SetVectorParameterValue(WorldContentObject, ParameterCollection, RenderConfig.OutlineTex_S_O, ref value_LinearColor4);
			}
		}
		UpdateGlobalRim(forceUpdate);
	}

	public void UpdateGlobalRim(bool forceUpdate)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		if (IsValid() && Data.EnableRimLight)
		{
			if (forceUpdate || Data.AddRimLightColor.bUseCurve)
			{
				FKuroCurveLinearColor addRimLightColor = Data.AddRimLightColor;
				FLinearColor value_LinearColor = UKuroCurveLibrary.GetValue_LinearColor(ref addRimLightColor, LifeTimeController.PassTime);
				UKismetMaterialLibrary.SetVectorParameterValue(WorldContentObject, ParameterCollection, RenderConfig.E_Action_GlobalRimLight, ref value_LinearColor);
			}
			if (forceUpdate || Data.RimPower.bUseCurve)
			{
				FKuroCurveFloat rimPower = Data.RimPower;
				float value_Float = UKuroCurveLibrary.GetValue_Float(ref rimPower, LifeTimeController.PassTime);
				UKismetMaterialLibrary.SetScalarParameterValue(WorldContentObject, ParameterCollection, RenderConfig.E_Action_RimPower, value_Float);
			}
			if (forceUpdate || Data.RimMix.bUseCurve)
			{
				FKuroCurveFloat rimPower = Data.RimMix;
				float value_Float2 = UKuroCurveLibrary.GetValue_Float(ref rimPower, LifeTimeController.PassTime);
				UKismetMaterialLibrary.SetScalarParameterValue(WorldContentObject, ParameterCollection, RenderConfig.E_Action_RimMix, value_Float2);
			}
			if (forceUpdate || Data.RimWidth.bUseCurve)
			{
				FKuroCurveFloat rimPower = Data.RimWidth;
				float value_Float3 = UKuroCurveLibrary.GetValue_Float(ref rimPower, LifeTimeController.PassTime);
				UKismetMaterialLibrary.SetScalarParameterValue(WorldContentObject, ParameterCollection, RenderConfig.E_Action_RimWidth, value_Float3);
			}
		}
	}

	public void ResetParameters()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		if (IsValid())
		{
			if (Data.EnableBaseColorScale)
			{
				UKismetMaterialLibrary.SetScalarParameterValue(WorldContentObject, ParameterCollection, RenderConfig.E_Action_GlobalBaseColorScale, 1f);
			}
			if (Data.EnableAddEmissionColor)
			{
				UObject worldContentObject = WorldContentObject;
				UMaterialParameterCollection? parameterCollection = ParameterCollection;
				FName e_Action_GlobalAddEmissionColor = RenderConfig.E_Action_GlobalAddEmissionColor;
				FLinearColor val = new FLinearColor(0f, 0f, 0f, 1f);
				UKismetMaterialLibrary.SetVectorParameterValue(worldContentObject, parameterCollection, e_Action_GlobalAddEmissionColor, ref val);
			}
			if (Data.EnableRimLight)
			{
				UObject worldContentObject2 = WorldContentObject;
				UMaterialParameterCollection? parameterCollection2 = ParameterCollection;
				FName e_Action_GlobalRimLight = RenderConfig.E_Action_GlobalRimLight;
				FLinearColor val = new FLinearColor(0f, 0f, 0f, 1f);
				UKismetMaterialLibrary.SetVectorParameterValue(worldContentObject2, parameterCollection2, e_Action_GlobalRimLight, ref val);
			}
			if (Data.EnableScanningOutline)
			{
				UObject worldContentObject3 = WorldContentObject;
				UMaterialParameterCollection? parameterCollection3 = ParameterCollection;
				FName e_Action_ScanningOutline = RenderConfig.E_Action_ScanningOutline;
				FLinearColor val = new FLinearColor(0f, 0f, 0f, 1f);
				UKismetMaterialLibrary.SetVectorParameterValue(worldContentObject3, parameterCollection3, e_Action_ScanningOutline, ref val);
			}
		}
	}

	public void Play()
	{
		LifeTimeController?.Play();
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
		ResetParameters();
		LifeTimeController = null;
	}
}
