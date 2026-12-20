using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.ClusteredStuff;
using CSharpScript.Game.Render.DebugDraw;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class FoliageClusteredEffectManager : Singleton
{
	protected PDA_FoliageClusteredEffectConfig_C? Config;

	protected string ConfigPath = "/Game/Aki/Effect/Setting/DA_FoliageClusteredEffectConfig.DA_FoliageClusteredEffectConfig";

	protected List<UFoliageType>? FoliageTypes;

	protected List<EffectClusteredStuffSettings>? ClusteredEffects;

	protected List<int>? NumMin;

	protected List<int>? NumMax;

	protected Vector? BoxExtend;

	protected bool Ready;

	protected List<double>? Densities;

	protected int UpdateInterval = 5;

	protected int UpdateCounter;

	protected int UpdateIndex;

	protected FBox DetectBox;

	protected Vector? TempVector;

	public int DebugDrawHandle = -1;

	private static FoliageClusteredEffectManager? _instance;

	public static FoliageClusteredEffectManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new FoliageClusteredEffectManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	protected override bool OnInit()
	{
		Ready = false;
		UpdateCounter = 0;
		UpdateIndex = 0;
		ResourceSystem.Instance.LoadAsync<PDA_FoliageClusteredEffectConfig_C>(ConfigPath, (Action<PDA_FoliageClusteredEffectConfig_C, string>)((PDA_FoliageClusteredEffectConfig_C? result, string _) =>
		{
			if (result == null)
			{
				Log.Instance.Error((ELogModule)79, (ELogAuthor)26, "植被特效找不到配置", new ReadOnlySpan<(string, object)>(("配置路径", (object)ConfigPath)));
			}
			else
			{
				Config = result;
				CacheFromConfig();
				Ready = true;
			}
		}), 100, "js_undefined");
		return true;
	}

	public void CacheFromConfig()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		FoliageTypes = new List<UFoliageType>();
		ClusteredEffects = new List<EffectClusteredStuffSettings>();
		NumMin = new List<int>();
		NumMax = new List<int>();
		Densities = new List<double>();
		BoxExtend = Vector.Create((IVector)(object)Config.BoxExtend);
		for (int i = 0; i < Config.SettingsData.Num(); i++)
		{
			SFoliageClusteredEffectEntry sFoliageClusteredEffectEntry = Config.SettingsData.Get(i);
			FoliageTypes.Add(sFoliageClusteredEffectEntry.FoliageType);
			ClusteredEffects.Add(sFoliageClusteredEffectEntry.EffectSetting);
			NumMin.Add(sFoliageClusteredEffectEntry.NumMin);
			NumMax.Add(sFoliageClusteredEffectEntry.NumMax);
			Densities.Add(0.0);
		}
		DetectBox = new FBox();
		TempVector = Vector.Create();
	}

	public void Tick(double deltaSeconds)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (Ready && FoliageTypes.Count != 0)
		{
			UpdateCounter--;
			if (UpdateCounter <= 0)
			{
				UpdateCounter = UpdateInterval;
				RenderDataManager.Instance.GetCurrentCharacterPosition().Subtraction(BoxExtend, TempVector);
				DetectBox.Min = TempVector.ToUeVectorOld();
				RenderDataManager.Instance.GetCurrentCharacterPosition().Addition(BoxExtend, TempVector);
				DetectBox.Max = TempVector.ToUeVectorOld();
				int overlappingBoxCountForAllFoliageActors = UKuroRenderingRuntimeBPPluginBPLibrary.GetOverlappingBoxCountForAllFoliageActors((UObject)(object)GlobalData.World, FoliageTypes[UpdateIndex], ref DetectBox, NumMax[UpdateIndex]);
				Densities[UpdateIndex] = MathUtils.Instance.Clamp((overlappingBoxCountForAllFoliageActors - NumMin[UpdateIndex]) / (NumMax[UpdateIndex] - NumMin[UpdateIndex]), 0, 1);
				UpdateIndex = (UpdateIndex + 1) % FoliageTypes.Count;
			}
		}
	}

	public void BeginDebugDraw(FLinearColor color, float width)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		DebugDrawHandle = DebugDrawManager.AddDebugBox(DetectBox, color, width);
	}

	public void EndDebugDraw()
	{
		DebugDrawManager.RemoveDebugDraw(DebugDrawHandle);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		FoliageClusteredEffectManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static FoliageClusteredEffectManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
