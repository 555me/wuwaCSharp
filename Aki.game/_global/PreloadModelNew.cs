using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using UnrealEngine;

public class PreloadModelNew : ModelBase
{
	public bool EnablePreloadLog;

	public string? ProjectPath;

	public string? JsonExportRootPath;

	public string? ModelConfigJsonExportPath;

	public string? SkillJsonExportPath;

	public string? CommonSkillJsonExportPath;

	public string? BulletJsonExportPath;

	public string? StateMachineJsonExportPath;

	public readonly PreCreateEffect PreCreateEffect = new PreCreateEffect();

	public readonly CommonAssetElement CommonAssetElement = new CommonAssetElement(null);

	public readonly Dictionary<string, int> PreloadAssetMap = new Dictionary<string, int>();

	public readonly Dictionary<int, Dictionary<int, PbDataPreload>> PbDataPreloadDataMap = new Dictionary<int, Dictionary<int, PbDataPreload>>();

	public readonly Dictionary<long, EntityAssetElement> AllEntityAssetMap = new Dictionary<long, EntityAssetElement>();

	public bool IsClearingEntityAssets;

	public readonly Dictionary<int, PbEntityAssetElement> AllPbEntityAssetMap = new Dictionary<int, PbEntityAssetElement>();

	public readonly PlotAssetManager PlotAssetManager = new PlotAssetManager();

	public readonly PlotUiAssetManager PlotUiAssetManager = new PlotUiAssetManager();

	private readonly Dictionary<long, (bool hasMontage, AssetElement assetElement)> CommonSkillMap = new Dictionary<long, (bool, AssetElement)>();

	private UHoldPreloadObject? HoldPreloadObjectInternal;

	public readonly Dictionary<string, Dictionary<long, PreloadSaveData>> BulletPreloadDataMap = new Dictionary<string, Dictionary<long, PreloadSaveData>>();

	public CommonSkillPreload[] CommonSkillPreloadDataMap = Array.Empty<CommonSkillPreload>();

	public readonly Dictionary<int, PreloadModelConfigSaveData> ModelConfigPreloadDataMap = new Dictionary<int, PreloadModelConfigSaveData>();

	public readonly Dictionary<string, PreloadSaveData> StateMachinePreloadDataMap = new Dictionary<string, PreloadSaveData>();

	public readonly Dictionary<int, PreloadSaveData> TemplatePreloadDataMap = new Dictionary<int, PreloadSaveData>();

	public readonly Dictionary<string, List<PreloadSkillSaveData>> SkillPreloadDataMap = new Dictionary<string, List<PreloadSkillSaveData>>();

	public readonly HashSet<int> LoadingNeedWaitEntitySet = new HashSet<int>();

	public bool UseEntityProfilerInternal = true;

	public bool LoadAssetOneByOneState;

	public List<(string, int)> ResourcesLoadTime = new List<(string, int)>();

	private static PreloadModelNew? _Instance;

	public UHoldPreloadObject? HoldPreloadObject => HoldPreloadObjectInternal;

	public static PreloadModelNew Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		ProjectPath = UKismetSystemLibrary.ConvertToAbsolutePath(UBlueprintPathsLibrary.ProjectDir());
		JsonExportRootPath = UKismetSystemLibrary.ConvertToAbsolutePath(ProjectPath + "../Config/Client/Preload/");
		ModelConfigJsonExportPath = JsonExportRootPath + "ModelConfig/";
		SkillJsonExportPath = JsonExportRootPath + "SkillInfo/";
		CommonSkillJsonExportPath = JsonExportRootPath + "CommonSkillInfo/";
		BulletJsonExportPath = JsonExportRootPath + "BulletInfo/";
		StateMachineJsonExportPath = JsonExportRootPath + "EntityFsm/";
		HoldPreloadObjectInternal = new UHoldPreloadObject((UnrealUObject)(object)GlobalData.GameInstance, (string)null, (EObjectFlags)0);
		PreCreateEffect.RegisterTick();
		PreCreateEffect.Init();
		if (Info.Instance.IsPs5Platform() || CloudGameManager.Instance.IsCloudGame)
		{
			PreloadSetting.LoadAllPreloadData = true;
		}
		InitPbDataPreload();
		InitCommonSkillDataPreload();
		if (PreloadSetting.LoadAllPreloadData)
		{
			InitBulletDataPreload();
			InitModelConfigDataPreload();
			InitStateMachineDataPreload();
			InitTemplateDataPreload();
			InitSkillDataPreload();
		}
		PlotAssetManager.Init();
		PlotUiAssetManager.Init();
		return true;
	}

	private void InitPbDataPreload()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PbDataPreload> configList = ConfigPbDataPreloadAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		foreach (PbDataPreload item in configList)
		{
			PbDataPreload current = item;
			if (!PbDataPreloadDataMap.ContainsKey(current.MapId))
			{
				PbDataPreloadDataMap[current.MapId] = new Dictionary<int, PbDataPreload>();
			}
			PbDataPreloadDataMap[current.MapId][current.PbDataId] = current;
		}
	}

	private void InitBulletDataPreload()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		foreach (BulletPreload config in ConfigBulletPreloadByAll.GetConfigList(true))
		{
			BulletPreload current = config;
			if (!BulletPreloadDataMap.ContainsKey(current.ActorBlueprint))
			{
				BulletPreloadDataMap[current.ActorBlueprint] = new Dictionary<long, PreloadSaveData>();
			}
			BulletPreloadDataMap[current.ActorBlueprint][current.BulletId] = BuildPreloadSaveData(current);
		}
	}

	public Nullable GetBulletPreloadData(string bpPath, long bulletId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (PreloadSetting.LoadAllPreloadData)
		{
			if (BulletPreloadDataMap.TryGetValue(bpPath, out Dictionary<long, PreloadSaveData> value) && value.TryGetValue(bulletId, out var value2))
			{
				return OneOf<PreloadSaveData, BulletPreload>.op_Implicit(value2);
			}
			return null;
		}
		Nullable config = ConfigBulletPreloadByActorBlueprintAndBulletId.GetConfig(bpPath, bulletId, true);
		if (config.HasValue)
		{
			return OneOf<PreloadSaveData, BulletPreload>.op_Implicit(config.Value);
		}
		return null;
	}

	private void InitCommonSkillDataPreload()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<CommonSkillPreload> configList = ConfigCommonSkillPreloadAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		foreach (CommonSkillPreload item in configList)
		{
			List<CommonSkillPreload> list = new List<CommonSkillPreload>(CommonSkillPreloadDataMap);
			list.Add(item);
			CommonSkillPreloadDataMap = list.ToArray();
		}
	}

	public CommonSkillPreload[]? GetCommonSkillPreloadData()
	{
		return CommonSkillPreloadDataMap;
	}

	private void InitModelConfigDataPreload()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		foreach (ModelConfigPreload config in ConfigModelConfigPreloadByAll.GetConfigList(true))
		{
			ModelConfigPreload current = config;
			if (!ModelConfigPreloadDataMap.ContainsKey(current.Id))
			{
				PreloadModelConfigSaveData preloadModelConfigSaveData = BuildPreloadSaveData(current) as PreloadModelConfigSaveData;
				preloadModelConfigSaveData.ActorClassPath = current.ActorClassPath;
				ModelConfigPreloadDataMap[current.Id] = preloadModelConfigSaveData;
			}
		}
	}

	public Nullable GetModelConfigPreloadData(int modelConfigId)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (PreloadSetting.LoadAllPreloadData)
		{
			if (ModelConfigPreloadDataMap.TryGetValue(modelConfigId, out PreloadModelConfigSaveData value))
			{
				return OneOf<PreloadModelConfigSaveData, ModelConfigPreload>.op_Implicit(value);
			}
			return null;
		}
		Nullable config = ConfigModelConfigPreloadById.GetConfig(modelConfigId, true);
		if (config.HasValue)
		{
			return OneOf<PreloadModelConfigSaveData, ModelConfigPreload>.op_Implicit(config.Value);
		}
		return null;
	}

	private void InitStateMachineDataPreload()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		foreach (StateMachinePreload config in ConfigStateMachinePreloadByAll.GetConfigList(true))
		{
			StateMachinePreload current = config;
			if (!StateMachinePreloadDataMap.ContainsKey(current.FsmKey))
			{
				StateMachinePreloadDataMap[current.FsmKey] = BuildPreloadSaveData(current);
			}
		}
	}

	public Nullable GetStateMachinePreloadData(string fsmKey)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (PreloadSetting.LoadAllPreloadData)
		{
			if (StateMachinePreloadDataMap.TryGetValue(fsmKey, out PreloadSaveData value))
			{
				return OneOf<PreloadSaveData, StateMachinePreload>.op_Implicit(value);
			}
			return null;
		}
		Nullable config = ConfigStateMachinePreloadByFsmKey.GetConfig(fsmKey, true);
		if (config.HasValue)
		{
			return OneOf<PreloadSaveData, StateMachinePreload>.op_Implicit(config.Value);
		}
		return null;
	}

	private void InitTemplateDataPreload()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		foreach (TemplateDataPreload config in ConfigTemplateDataPreloadByAll.GetConfigList(true))
		{
			TemplateDataPreload current = config;
			if (!TemplatePreloadDataMap.ContainsKey(current.Id))
			{
				TemplatePreloadDataMap[current.Id] = BuildPreloadSaveData(current);
			}
		}
	}

	public Nullable GetTemplatePreloadData(int templateId)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (PreloadSetting.LoadAllPreloadData)
		{
			if (TemplatePreloadDataMap.TryGetValue(templateId, out PreloadSaveData value))
			{
				return OneOf<PreloadSaveData, TemplateDataPreload>.op_Implicit(value);
			}
			return null;
		}
		Nullable config = ConfigTemplateDataPreloadById.GetConfig(templateId, true);
		if (config.HasValue)
		{
			return OneOf<PreloadSaveData, TemplateDataPreload>.op_Implicit(config.Value);
		}
		return null;
	}

	private void InitSkillDataPreload()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		foreach (EntitySkillPreload config in ConfigEntitySkillPreloadByAll.GetConfigList(true))
		{
			EntitySkillPreload current = config;
			PreloadSkillSaveData preloadSkillSaveData = BuildPreloadSaveData(current) as PreloadSkillSaveData;
			preloadSkillSaveData.SkillId = current.SkillId;
			preloadSkillSaveData.ActorBlueprint = current.ActorBlueprint;
			preloadSkillSaveData.LoadType = current.LoadType;
			preloadSkillSaveData.IsCommon = current.IsCommon;
			preloadSkillSaveData.HasMontagePath = current.HasMontagePath;
			if (SkillPreloadDataMap.TryGetValue(current.ActorBlueprint, out List<PreloadSkillSaveData> value))
			{
				value.Add(preloadSkillSaveData);
				continue;
			}
			value = new List<PreloadSkillSaveData>();
			value.Add(preloadSkillSaveData);
			SkillPreloadDataMap[current.ActorBlueprint] = value;
		}
	}

	public Nullable GetSkillPreloadData(string bpPath)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (PreloadSetting.LoadAllPreloadData)
		{
			if (SkillPreloadDataMap.TryGetValue(bpPath, out List<PreloadSkillSaveData> value))
			{
				return OneOf<List<PreloadSkillSaveData>, IReadOnlyList<EntitySkillPreload>>.op_Implicit(value);
			}
			return null;
		}
		IReadOnlyList<EntitySkillPreload> configList = ConfigEntitySkillPreloadByActorBlueprint.GetConfigList(bpPath, true);
		if (configList != null)
		{
			return new OneOf<List<PreloadSkillSaveData>, IReadOnlyList<EntitySkillPreload>>(configList);
		}
		return null;
	}

	private PreloadSaveData BuildPreloadSaveData(BulletPreload src)
	{
		PreloadSaveData preloadSaveData = new PreloadSaveData();
		if (src.ActorClassLength > 0)
		{
			for (int i = 0; i < src.ActorClassLength; i++)
			{
				preloadSaveData.Others.Add(src.ActorClass(i));
			}
		}
		if (src.AnimationsLength > 0)
		{
			if (preloadSaveData.Animations == null)
			{
				preloadSaveData.Animations = new List<string>();
			}
			preloadSaveData.Animations.Clear();
			for (int j = 0; j < src.AnimationsLength; j++)
			{
				preloadSaveData.Animations.Add(src.Animations(j));
			}
		}
		if (src.EffectsLength > 0)
		{
			for (int k = 0; k < src.EffectsLength; k++)
			{
				preloadSaveData.Others.Add(src.Effects(k));
			}
		}
		if (src.AudiosLength > 0)
		{
			for (int l = 0; l < src.AudiosLength; l++)
			{
				preloadSaveData.Others.Add(src.Audios(l));
			}
		}
		if (src.MaterialsLength > 0)
		{
			for (int m = 0; m < src.MaterialsLength; m++)
			{
				preloadSaveData.Others.Add(src.Materials(m));
			}
		}
		if (src.MeshesLength > 0)
		{
			for (int n = 0; n < src.MeshesLength; n++)
			{
				preloadSaveData.Others.Add(src.Meshes(n));
			}
		}
		if (src.AnimationBlueprintsLength > 0)
		{
			for (int num = 0; num < src.AnimationBlueprintsLength; num++)
			{
				preloadSaveData.Others.Add(src.AnimationBlueprints(num));
			}
		}
		if (src.OthersLength > 0)
		{
			for (int num2 = 0; num2 < src.OthersLength; num2++)
			{
				preloadSaveData.Others.Add(src.Others(num2));
			}
		}
		return preloadSaveData;
	}

	private PreloadSaveData BuildPreloadSaveData(EntitySkillPreload src)
	{
		PreloadSkillSaveData preloadSkillSaveData = new PreloadSkillSaveData();
		if (src.ActorClassLength > 0)
		{
			for (int i = 0; i < src.ActorClassLength; i++)
			{
				preloadSkillSaveData.Others.Add(src.ActorClass(i));
			}
		}
		if (src.AnimationsLength > 0)
		{
			if (preloadSkillSaveData.Animations == null)
			{
				preloadSkillSaveData.Animations = new List<string>();
			}
			preloadSkillSaveData.Animations.Clear();
			for (int j = 0; j < src.AnimationsLength; j++)
			{
				preloadSkillSaveData.Animations.Add(src.Animations(j));
			}
		}
		if (src.EffectsLength > 0)
		{
			for (int k = 0; k < src.EffectsLength; k++)
			{
				preloadSkillSaveData.Others.Add(src.Effects(k));
			}
		}
		if (src.AudiosLength > 0)
		{
			for (int l = 0; l < src.AudiosLength; l++)
			{
				preloadSkillSaveData.Others.Add(src.Audios(l));
			}
		}
		if (src.MaterialsLength > 0)
		{
			for (int m = 0; m < src.MaterialsLength; m++)
			{
				preloadSkillSaveData.Others.Add(src.Materials(m));
			}
		}
		if (src.MeshesLength > 0)
		{
			for (int n = 0; n < src.MeshesLength; n++)
			{
				preloadSkillSaveData.Others.Add(src.Meshes(n));
			}
		}
		if (src.AnimationBlueprintsLength > 0)
		{
			for (int num = 0; num < src.AnimationBlueprintsLength; num++)
			{
				preloadSkillSaveData.Others.Add(src.AnimationBlueprints(num));
			}
		}
		if (src.OthersLength > 0)
		{
			for (int num2 = 0; num2 < src.OthersLength; num2++)
			{
				preloadSkillSaveData.Others.Add(src.Others(num2));
			}
		}
		return preloadSkillSaveData;
	}

	private PreloadSaveData BuildPreloadSaveData(TemplateDataPreload src)
	{
		PreloadSaveData preloadSaveData = new PreloadSaveData();
		if (src.ActorClassLength > 0)
		{
			for (int i = 0; i < src.ActorClassLength; i++)
			{
				preloadSaveData.Others.Add(src.ActorClass(i));
			}
		}
		if (src.AnimationsLength > 0)
		{
			if (preloadSaveData.Animations == null)
			{
				preloadSaveData.Animations = new List<string>();
			}
			preloadSaveData.Animations.Clear();
			for (int j = 0; j < src.AnimationsLength; j++)
			{
				preloadSaveData.Animations.Add(src.Animations(j));
			}
		}
		if (src.EffectsLength > 0)
		{
			for (int k = 0; k < src.EffectsLength; k++)
			{
				preloadSaveData.Others.Add(src.Effects(k));
			}
		}
		if (src.AudiosLength > 0)
		{
			for (int l = 0; l < src.AudiosLength; l++)
			{
				preloadSaveData.Others.Add(src.Audios(l));
			}
		}
		if (src.MaterialsLength > 0)
		{
			for (int m = 0; m < src.MaterialsLength; m++)
			{
				preloadSaveData.Others.Add(src.Materials(m));
			}
		}
		if (src.MeshesLength > 0)
		{
			for (int n = 0; n < src.MeshesLength; n++)
			{
				preloadSaveData.Others.Add(src.Meshes(n));
			}
		}
		if (src.AnimationBlueprintsLength > 0)
		{
			for (int num = 0; num < src.AnimationBlueprintsLength; num++)
			{
				preloadSaveData.Others.Add(src.AnimationBlueprints(num));
			}
		}
		if (src.OthersLength > 0)
		{
			for (int num2 = 0; num2 < src.OthersLength; num2++)
			{
				preloadSaveData.Others.Add(src.Others(num2));
			}
		}
		return preloadSaveData;
	}

	private PreloadSaveData BuildPreloadSaveData(StateMachinePreload src)
	{
		PreloadSaveData preloadSaveData = new PreloadSaveData();
		if (src.ActorClassLength > 0)
		{
			for (int i = 0; i < src.ActorClassLength; i++)
			{
				preloadSaveData.Others.Add(src.ActorClass(i));
			}
		}
		if (src.AnimationsLength > 0)
		{
			if (preloadSaveData.Animations == null)
			{
				preloadSaveData.Animations = new List<string>();
			}
			preloadSaveData.Animations.Clear();
			for (int j = 0; j < src.AnimationsLength; j++)
			{
				preloadSaveData.Animations.Add(src.Animations(j));
			}
		}
		if (src.EffectsLength > 0)
		{
			for (int k = 0; k < src.EffectsLength; k++)
			{
				preloadSaveData.Others.Add(src.Effects(k));
			}
		}
		if (src.AudiosLength > 0)
		{
			for (int l = 0; l < src.AudiosLength; l++)
			{
				preloadSaveData.Others.Add(src.Audios(l));
			}
		}
		if (src.MaterialsLength > 0)
		{
			for (int m = 0; m < src.MaterialsLength; m++)
			{
				preloadSaveData.Others.Add(src.Materials(m));
			}
		}
		if (src.MeshesLength > 0)
		{
			for (int n = 0; n < src.MeshesLength; n++)
			{
				preloadSaveData.Others.Add(src.Meshes(n));
			}
		}
		if (src.AnimationBlueprintsLength > 0)
		{
			for (int num = 0; num < src.AnimationBlueprintsLength; num++)
			{
				preloadSaveData.Others.Add(src.AnimationBlueprints(num));
			}
		}
		if (src.OthersLength > 0)
		{
			for (int num2 = 0; num2 < src.OthersLength; num2++)
			{
				preloadSaveData.Others.Add(src.Others(num2));
			}
		}
		return preloadSaveData;
	}

	private PreloadSaveData BuildPreloadSaveData(ModelConfigPreload src)
	{
		PreloadModelConfigSaveData preloadModelConfigSaveData = new PreloadModelConfigSaveData();
		if (src.ActorClassLength > 0)
		{
			for (int i = 0; i < src.ActorClassLength; i++)
			{
				preloadModelConfigSaveData.Others.Add(src.ActorClass(i));
			}
		}
		if (src.AnimationsLength > 0)
		{
			if (preloadModelConfigSaveData.Animations == null)
			{
				preloadModelConfigSaveData.Animations = new List<string>();
			}
			preloadModelConfigSaveData.Animations.Clear();
			for (int j = 0; j < src.AnimationsLength; j++)
			{
				preloadModelConfigSaveData.Animations.Add(src.Animations(j));
			}
		}
		if (src.EffectsLength > 0)
		{
			for (int k = 0; k < src.EffectsLength; k++)
			{
				preloadModelConfigSaveData.Others.Add(src.Effects(k));
			}
		}
		if (src.AudiosLength > 0)
		{
			for (int l = 0; l < src.AudiosLength; l++)
			{
				preloadModelConfigSaveData.Others.Add(src.Audios(l));
			}
		}
		if (src.MaterialsLength > 0)
		{
			for (int m = 0; m < src.MaterialsLength; m++)
			{
				preloadModelConfigSaveData.Others.Add(src.Materials(m));
			}
		}
		if (src.MeshesLength > 0)
		{
			for (int n = 0; n < src.MeshesLength; n++)
			{
				preloadModelConfigSaveData.Others.Add(src.Meshes(n));
			}
		}
		if (src.AnimationBlueprintsLength > 0)
		{
			for (int num = 0; num < src.AnimationBlueprintsLength; num++)
			{
				preloadModelConfigSaveData.Others.Add(src.AnimationBlueprints(num));
			}
		}
		if (src.OthersLength > 0)
		{
			for (int num2 = 0; num2 < src.OthersLength; num2++)
			{
				preloadModelConfigSaveData.Others.Add(src.Others(num2));
			}
		}
		return preloadModelConfigSaveData;
	}

	private PreloadSaveData BuildPreloadSaveData(IDbAssetElement src)
	{
		PreloadSaveData preloadSaveData = new PreloadSaveData();
		if (src.ActorClass.Count > 0)
		{
			preloadSaveData.Others.AddRange(src.ActorClass);
		}
		if (src.Animations.Count > 0)
		{
			preloadSaveData.Animations = new List<string>(src.Animations);
		}
		if (src.Effects.Count > 0)
		{
			preloadSaveData.Others.AddRange(src.Effects);
		}
		if (src.Audios.Count > 0)
		{
			preloadSaveData.Others.AddRange(src.Audios);
		}
		if (src.Materials.Count > 0)
		{
			preloadSaveData.Others.AddRange(src.Materials);
		}
		if (src.Meshes.Count > 0)
		{
			preloadSaveData.Others.AddRange(src.Meshes);
		}
		if (src.AnimationBlueprints.Count > 0)
		{
			preloadSaveData.Others.AddRange(src.AnimationBlueprints);
		}
		if (src.Others.Count > 0)
		{
			preloadSaveData.Others.AddRange(src.Others);
		}
		return preloadSaveData;
	}

	protected override bool OnClear()
	{
		UHoldPreloadObject? holdPreloadObjectInternal = HoldPreloadObjectInternal;
		if (holdPreloadObjectInternal != null)
		{
			holdPreloadObjectInternal.Clear();
		}
		UHoldPreloadObject? holdPreloadObjectInternal2 = HoldPreloadObjectInternal;
		if (holdPreloadObjectInternal2 != null && ((UnrealObject)holdPreloadObjectInternal2).IsValid())
		{
			HoldPreloadObjectInternal.Clear();
		}
		HoldPreloadObjectInternal = null;
		PreCreateEffect.UnregisterTick();
		PreCreateEffect.Clear();
		CommonSkillMap.Clear();
		PlotAssetManager.Clear();
		PlotUiAssetManager.Clear();
		return true;
	}

	public void AddPreloadResource(string path)
	{
		if (PreloadAssetMap.ContainsKey(path))
		{
			int num = PreloadAssetMap[path];
			PreloadAssetMap[path] = num + 1;
		}
		else
		{
			PreloadAssetMap[path] = 1;
		}
	}

	public bool RemovePreloadResource(string path)
	{
		if (!PreloadAssetMap.ContainsKey(path))
		{
			return false;
		}
		int num = PreloadAssetMap[path];
		if (num > 0)
		{
			num--;
			PreloadAssetMap[path] = num;
		}
		if (num == 0)
		{
			PreloadAssetMap.Remove(path);
		}
		return true;
	}

	public void ClearPreloadResource()
	{
		PreloadAssetMap.Clear();
		HoldPreloadObjectInternal.Clear();
		LoadingNeedWaitEntitySet.Clear();
	}

	public bool AddEntityAsset(long creatureDataId, EntityAssetElement entityAsset)
	{
		if (IsClearingEntityAssets)
		{
			Log.Instance.Error((ELogModule)25, (ELogAuthor)64, "[预加载] 清理期间新增实体预加载", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
			return false;
		}
		if (AllEntityAssetMap.ContainsKey(creatureDataId))
		{
			return false;
		}
		AllEntityAssetMap[creatureDataId] = entityAsset;
		return true;
	}

	public bool HasEntityAsset(long creatureDataId)
	{
		return AllEntityAssetMap.ContainsKey(creatureDataId);
	}

	public EntityAssetElement? GetEntityAssetElement(long creatureDataId)
	{
		return AllEntityAssetMap.GetValueOrDefault(creatureDataId);
	}

	public bool RemoveEntityAsset(long creatureDataId)
	{
		return AllEntityAssetMap.Remove(creatureDataId);
	}

	public void ClearEntityAsset()
	{
		AllEntityAssetMap.Clear();
	}

	public bool AddPbEntityAsset(int pbDataId, PbEntityAssetElement entityAsset)
	{
		if (AllPbEntityAssetMap.ContainsKey(pbDataId))
		{
			return false;
		}
		AllPbEntityAssetMap[pbDataId] = entityAsset;
		return true;
	}

	public bool HasPbEntityAsset(int pbDataId)
	{
		return AllPbEntityAssetMap.ContainsKey(pbDataId);
	}

	public PbEntityAssetElement? GetPbEntityAssetElement(int pbDataId)
	{
		return AllPbEntityAssetMap.GetValueOrDefault(pbDataId);
	}

	public bool RemovePbEntityAsset(int pbDataId)
	{
		return AllPbEntityAssetMap.Remove(pbDataId);
	}

	public void ClearPbEntityAsset()
	{
		foreach (KeyValuePair<int, PbEntityAssetElement> item in AllPbEntityAssetMap)
		{
			item.Value.Clear();
		}
		AllPbEntityAssetMap.Clear();
	}

	public void CleanPlotAsset()
	{
		PlotAssetManager.RemoveAllPreload();
	}

	public void AddNeedWaitEntity(int entityId)
	{
		LoadingNeedWaitEntitySet.Add(entityId);
	}

	public void RemoveNeedWaitEntity(int entityId)
	{
		LoadingNeedWaitEntitySet.Remove(entityId);
	}

	public bool AddCommonSkill(int skillId, bool hasMontage, AssetElement assetElement)
	{
		if (CommonSkillMap.ContainsKey(skillId))
		{
			Log.Instance.Error((ELogModule)25, (ELogAuthor)4, "[预加载] 重复添加技能", new ReadOnlySpan<(string, object)>(("SkillId", (object)skillId)));
			return false;
		}
		CommonSkillMap[skillId] = (hasMontage, assetElement);
		return true;
	}

	public bool IsCommonSkill(int skillId)
	{
		return CommonSkillMap.ContainsKey(skillId);
	}

	public (bool, AssetElement)? GetCommonSkill(int skillId)
	{
		if (CommonSkillMap.TryGetValue(skillId, out (bool, AssetElement) value))
		{
			return value;
		}
		return null;
	}

	public void AddResourcesLoadTime((string, int) loadTime)
	{
		ResourcesLoadTime.Add(loadTime);
	}

	public void ClearResourcesLoadTime()
	{
		ResourcesLoadTime.Clear();
	}

	public static PreloadModelNew GetOrCreateInstance()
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
		_Instance = new PreloadModelNew();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PreloadModelNew()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
