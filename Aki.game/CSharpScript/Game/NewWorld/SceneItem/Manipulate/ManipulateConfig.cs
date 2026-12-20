using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.Manipulate;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

[Config(0)]
public class ManipulateConfig : ConfigBase
{
	private const int SECOND_TO_MICROSECOND = 1000;

	private string[]? ManipulatePrecastLinesValue;

	private float DisconnectDistanceValue;

	private float SearchRangeValue;

	private string? PushEffectPathValue;

	private List<float> SearchAngleCosValue = new List<float>();

	private List<float> SearchAngleWeightValue = new List<float>();

	private float PrecastTimeValue;

	private float DontUseLineDistanceValue;

	private string CommonItemLineValue = "";

	private string LineFxNsPathValue = "";

	private string HandFxPathValue = "";

	private string MatControllerDaPathValue = "";

	private float ItemMassValue;

	private float ItemLinearDampingValue;

	private float ItemAngularDampingValue;

	private static ManipulateConfig? _Instance;

	public string[] ManipulatePrecastLines => ManipulatePrecastLinesValue;

	public float DisconnectDistance => DisconnectDistanceValue;

	public float SearchRange => SearchRangeValue;

	public string PushEffectPath => PushEffectPathValue;

	public List<float> SearchAnglesCos => SearchAngleCosValue;

	public List<float> SearchAnglesWeight => SearchAngleWeightValue;

	public float PrecastTime => PrecastTimeValue;

	public float DontUseLineDistance => DontUseLineDistanceValue;

	public string CommonItemLine => CommonItemLineValue;

	public string LineFxNsPath => LineFxNsPathValue;

	public string MatControllerDaPath => MatControllerDaPathValue;

	public string HandFxPath => HandFxPathValue;

	public float ItemMass => ItemMassValue;

	public float ItemLinearDamping => ItemLinearDampingValue;

	public float ItemAngularDampling => ItemAngularDampingValue;

	public static ManipulateConfig Instance => _Instance;

	protected override bool OnInit()
	{
		ManipulatePrecastLinesValue = new string[4] { "Manipulate_Precast_Line_L", "Manipulate_Precast_Line_R", "Manipulate_Precast_Line_F", "Manipulate_Precast_Line_B" };
		DisconnectDistanceValue = ConfigCommonParamById.GetIntConfig("ManipulatableItemDisconnectDistance").GetValueOrDefault();
		SearchRangeValue = ConfigCommonParamById.GetIntConfig("ManipulatableItemSearchRange").GetValueOrDefault();
		PushEffectPathValue = ConfigCommonParamById.GetStringConfig("ManipulatableItemPushFXAsset");
		SearchAngleCosValue = new List<float>();
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("ManipulatebleItemSearchAngle");
		if (intArrayConfig != null)
		{
			foreach (int item in intArrayConfig)
			{
				SearchAngleCosValue.Add(item);
			}
		}
		SearchAngleWeightValue = new List<float>();
		IReadOnlyList<int> intArrayConfig2 = ConfigCommonParamById.GetIntArrayConfig("ManipulatebleItemSearchAngleWeight");
		if (intArrayConfig2 != null)
		{
			foreach (int item2 in intArrayConfig2)
			{
				SearchAngleWeightValue.Add(item2);
			}
		}
		PrecastTimeValue = ConfigCommonParamById.GetFloatConfig("ManipulatePrecastTime").GetValueOrDefault() * 1000f;
		DontUseLineDistanceValue = ConfigCommonParamById.GetIntConfig("ManipulateDontUseLineDistance").GetValueOrDefault();
		CommonItemLineValue = ConfigCommonParamById.GetStringConfig("ManipulateItemLine_Common") ?? "";
		LineFxNsPathValue = ConfigCommonParamById.GetStringConfig("ManipulatableItemLineNiagaraSystemAssetPath") ?? "";
		HandFxPathValue = ConfigCommonParamById.GetStringConfig("ManipulatableItemHandFXAssetPath") ?? "";
		MatControllerDaPathValue = ConfigCommonParamById.GetStringConfig("MatControllerDAPath") ?? "";
		ItemMassValue = ConfigCommonParamById.GetFloatConfig("ManipulatableItemMass").GetValueOrDefault();
		ItemLinearDampingValue = ConfigCommonParamById.GetFloatConfig("ManipulatableItemLinearDamping").GetValueOrDefault();
		ItemAngularDampingValue = ConfigCommonParamById.GetFloatConfig("ManipulatableItemAngularDamping").GetValueOrDefault();
		return true;
	}

	public Nullable GetPrecastLineValue(string rowName, float time)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		SManipulateConfig dataTableRowFromName = DataTableUtil.GetDataTableRowFromName<SManipulateConfig>(EDataTable.ManipulatePrecast, rowName);
		if ((UnrealScriptStructProxy)(object)dataTableRowFromName == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Info((ELogModule)83, (ELogAuthor)32, "加载失败，Manipulate Precast表中没有该项", new ReadOnlySpan<(string, object)>(("Row Name", (object)rowName)));
			return null;
		}
		return GetLocationByTime(dataTableRowFromName.ManipulatePoints, dataTableRowFromName.Duration, time);
	}

	public Nullable GetItemLineValue(string rowName, float time)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		SManipulateConfig dataTableRowFromName = DataTableUtil.GetDataTableRowFromName<SManipulateConfig>(EDataTable.ManipulateItem, rowName);
		if ((UnrealScriptStructProxy)(object)dataTableRowFromName == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Info((ELogModule)83, (ELogAuthor)32, "加载失败，Manipulate Item表中没有该项", new ReadOnlySpan<(string, object)>(("Row Name", (object)rowName)));
			return null;
		}
		return GetLocationByTime(dataTableRowFromName.ManipulatePoints, dataTableRowFromName.Duration, time);
	}

	private FVector GetLocationByTime(TArray<SManipulatePointInfo> points, float duration, float time)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		int num = points.Num();
		float num2 = (float)(num - 1) / duration;
		if (time <= 0f)
		{
			return points[0].Location;
		}
		if (time >= 1f)
		{
			return points[num - 1].Location;
		}
		float num3 = time * num2;
		int num4 = (int)Math.Floor(num3);
		SManipulatePointInfo sManipulatePointInfo = points[num4];
		int num5 = num4 + 1;
		SManipulatePointInfo sManipulatePointInfo2 = points[num5];
		if (sManipulatePointInfo.PointType != TEnumAsByte<ESplinePointType>.op_Implicit((ESplinePointType)2))
		{
			float num6 = num3 - (float)num4;
			if (sManipulatePointInfo.PointType == TEnumAsByte<ESplinePointType>.op_Implicit((ESplinePointType)0))
			{
				FVector result = new FVector();
				MathUtils.Instance.LerpVectorOld(sManipulatePointInfo.Location, sManipulatePointInfo2.Location, num6, ref result);
				return result;
			}
			return CubicInterp(sManipulatePointInfo.Location, sManipulatePointInfo.LeaveTangent, sManipulatePointInfo2.Location, sManipulatePointInfo2.ArriveTangent, num6);
		}
		return sManipulatePointInfo.Location;
	}

	protected override bool OnClear()
	{
		ManipulatePrecastLinesValue = null;
		PushEffectPathValue = null;
		return true;
	}

	private FVector CubicInterp(FVector p0, FVector t0, FVector p1, FVector t1, float a)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		float num = a * a;
		float num2 = num * a;
		float num3 = 2f * num2 - 3f * num + 1f;
		float num4 = num2 - 2f * num + a;
		float num5 = num2 - num;
		float num6 = -2f * num2 + 3f * num;
		Vector val = Vector.Create((IVector)(object)p0).MultiplyEqual((double)num3);
		Vector val2 = Vector.Create((IVector)(object)t0).MultiplyEqual((double)num4);
		Vector val3 = Vector.Create((IVector)(object)t1).MultiplyEqual((double)num5);
		Vector val4 = Vector.Create((IVector)(object)p1).MultiplyEqual((double)num6);
		val.AdditionEqual(val2).AdditionEqual(val3).AdditionEqual(val4);
		return val.ToUeVectorOld();
	}

	public static ManipulateConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ManipulateConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ManipulateConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
