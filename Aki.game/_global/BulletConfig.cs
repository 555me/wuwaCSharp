using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletConfig : ConfigBase
{
	private readonly Stat PreloadStat = Stat.Create("BulletConfig.Preload", "", "");

	private readonly Stat TickPreloadStat = Stat.Create("BulletConfig.TickPreload", "", "");

	private readonly Stat GetBulletDataStat = Stat.Create("BulletConfig.GetBulletData", "", "");

	private readonly Stat ResolveBulletDataSourceStat = Stat.Create("BulletConfig.ResolveBulletDataSource", "", "");

	private readonly Dictionary<int, BulletDataCacheInfo> SelfBulletCacheMap = new Dictionary<int, BulletDataCacheInfo>();

	private readonly Dictionary<int, BulletDataCacheInfo> ExtraBulletCacheMap = new Dictionary<int, BulletDataCacheInfo>();

	private readonly BulletDataCacheInfo GameplayCommonBulletCache = new BulletDataCacheInfo();

	private readonly BulletDataCacheInfo GlobalCommonBulletCache = new BulletDataCacheInfo();

	private readonly Dictionary<int, int> EntityMap = new Dictionary<int, int>();

	private readonly List<PreloadBulletConfig> PreloadBulletConfigs = new List<PreloadBulletConfig>();

	private PreloadBulletConfig? CurPreloadBulletConfig;

	[StaticVariableRuleIgnore]
	private static readonly string[] CommonPreloadWhitelist;

	private static BulletConfig? _Instance;

	public static BulletConfig Instance => _Instance;

	public void RemoveCacheBulletDataByEntityId(int entityId)
	{
		ExtraBulletCacheMap.Remove(entityId);
		if (!EntityMap.TryGetValue(entityId, out var value))
		{
			return;
		}
		EntityMap.Remove(entityId);
		if (!SelfBulletCacheMap.TryGetValue(value, out BulletDataCacheInfo value2))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("entityId", entityId);
			buffer[1] = ("modelId", value);
			instance.Error((ELogModule)74, (ELogAuthor)17, "删除实体时，子弹缓存里没有对应的数据", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			value2.EntityCount--;
			if (value2.EntityCount == 0)
			{
				SelfBulletCacheMap.Remove(value);
			}
		}
	}

	public void RemoveEntityExtraBulletCacheByTable(int entityId, UDataTable? table)
	{
		if (table == null || !ExtraBulletCacheMap.TryGetValue(entityId, out BulletDataCacheInfo value))
		{
			return;
		}
		List<string> list = new List<string>();
		DataTableUtil.GetDataTableAllRowNamesFromTable(table, list);
		foreach (string item in list)
		{
			if (value.BulletDataSourceMap.GetValueOrDefault(item) == table)
			{
				value.BulletDataMap.Remove(item);
				value.BulletDataSourceMap.Remove(item);
			}
		}
		if (value.BulletDataMap.Count <= 0)
		{
			ExtraBulletCacheMap.Remove(entityId);
		}
	}

	public void ClearBulletDataCache()
	{
		SelfBulletCacheMap.Clear();
		ExtraBulletCacheMap.Clear();
		ClearCache(GameplayCommonBulletCache);
		ClearCache(GlobalCommonBulletCache);
		EntityMap.Clear();
	}

	public BulletDataMain? GetBulletData(Entity owner, string bulletDataName, bool errorEnable = true)
	{
		try
		{
			int id = ((ObjectBase)owner).Id;
			BaseSkillComponent component = owner.GetComponent<BaseSkillComponent>();
			if (component == null)
			{
				return ResolveCommonOnlyBulletData(owner, bulletDataName, errorEnable);
			}
			var (num, flag) = ResolveModelIdWithSource(id, owner);
			if (!num.HasValue)
			{
				LogBulletNotFound(owner, bulletDataName, errorEnable, "子弹数据未找到!");
				return null;
			}
			ResolvedBulletDataMain resolvedBulletDataMain = null;
			try
			{
				resolvedBulletDataMain = component.FindBulletDataMain(bulletDataName);
			}
			finally
			{
			}
			if (resolvedBulletDataMain == null)
			{
				LogBulletNotFound(owner, bulletDataName, errorEnable, "子弹数据未找到!");
				return null;
			}
			if (GlobalData.IsPlayInEditor)
			{
				return CreateBulletData(resolvedBulletDataMain.Info, bulletDataName, (!IsCommonSource(resolvedBulletDataMain.SourceType)) ? num.Value : 0);
			}
			BulletDataCacheInfo orCreateResolvedCache = GetOrCreateResolvedCache(resolvedBulletDataMain.SourceType, id, num.Value);
			BulletDataMain cachedBulletData = GetCachedBulletData(orCreateResolvedCache, bulletDataName, resolvedBulletDataMain.SourceTable);
			if (cachedBulletData != null)
			{
				if (resolvedBulletDataMain.SourceType == EResolvedDataSourceType.Self && !flag)
				{
					RegisterSelfCacheEntity(orCreateResolvedCache, id, num.Value);
				}
				return cachedBulletData;
			}
			BulletDataMain bulletDataMain = CreateBulletData(resolvedBulletDataMain.Info, bulletDataName, (!IsCommonSource(resolvedBulletDataMain.SourceType)) ? num.Value : 0);
			if (bulletDataMain == null)
			{
				return null;
			}
			orCreateResolvedCache.BulletDataMap[bulletDataName] = bulletDataMain;
			orCreateResolvedCache.BulletDataSourceMap[bulletDataName] = resolvedBulletDataMain.SourceTable;
			if (resolvedBulletDataMain.SourceType == EResolvedDataSourceType.Self && !flag)
			{
				RegisterSelfCacheEntity(orCreateResolvedCache, id, num.Value);
			}
			return bulletDataMain;
		}
		finally
		{
		}
	}

	private BulletDataMain? ResolveCommonOnlyBulletData(Entity owner, string bulletDataName, bool errorEnable)
	{
		ResolvedBulletDataMain resolvedBulletDataMain = BulletDataTableRepository.FindCommonBulletDataMain(bulletDataName);
		if (resolvedBulletDataMain == null)
		{
			LogBulletNotFound(owner, bulletDataName, errorEnable, "子弹数据未找到!");
			return null;
		}
		if (GlobalData.IsPlayInEditor)
		{
			return CreateBulletData(resolvedBulletDataMain.Info, bulletDataName, 0);
		}
		BulletDataCacheInfo orCreateResolvedCache = GetOrCreateResolvedCache(resolvedBulletDataMain.SourceType, 0, 0);
		BulletDataMain cachedBulletData = GetCachedBulletData(orCreateResolvedCache, bulletDataName, resolvedBulletDataMain.SourceTable);
		if (cachedBulletData != null)
		{
			return cachedBulletData;
		}
		BulletDataMain bulletDataMain = CreateBulletData(resolvedBulletDataMain.Info, bulletDataName, 0);
		if (bulletDataMain == null)
		{
			return null;
		}
		orCreateResolvedCache.BulletDataMap[bulletDataName] = bulletDataMain;
		orCreateResolvedCache.BulletDataSourceMap[bulletDataName] = resolvedBulletDataMain.SourceTable;
		return bulletDataMain;
	}

	private static void LogBulletNotFound(Entity owner, string bulletDataName, bool errorEnable, string message)
	{
		if (errorEnable)
		{
			AActor val = owner.CheckGetComponent<BaseActorComponent>()?.Owner;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("角色:", (val != null) ? ((UnrealUObject)val).GetName() : null);
			buffer[1] = ("子弹名称:", bulletDataName);
			instance.Error((ELogModule)74, (ELogAuthor)17, message, (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private BulletDataCacheInfo GetOrCreateResolvedCache(EResolvedDataSourceType sourceType, int entityId, int modelId)
	{
		return sourceType switch
		{
			EResolvedDataSourceType.Extra => GetOrCreateCache(ExtraBulletCacheMap, entityId), 
			EResolvedDataSourceType.Self => GetOrCreateCache(SelfBulletCacheMap, modelId), 
			EResolvedDataSourceType.GameplayCommon => GameplayCommonBulletCache, 
			EResolvedDataSourceType.GlobalCommon => GlobalCommonBulletCache, 
			_ => throw new Exception($"未知的子弹配置来源: {sourceType}"), 
		};
	}

	private static BulletDataCacheInfo GetOrCreateCache(Dictionary<int, BulletDataCacheInfo> cacheMap, int cacheKey)
	{
		if (!cacheMap.TryGetValue(cacheKey, out BulletDataCacheInfo value))
		{
			value = (cacheMap[cacheKey] = new BulletDataCacheInfo());
		}
		return value;
	}

	private static void ClearCache(BulletDataCacheInfo cacheInfo)
	{
		cacheInfo.BulletDataMap.Clear();
		cacheInfo.BulletDataSourceMap.Clear();
		cacheInfo.EntityCount = 0;
	}

	private static bool IsCommonSource(EResolvedDataSourceType sourceType)
	{
		if (sourceType != EResolvedDataSourceType.GameplayCommon)
		{
			return sourceType == EResolvedDataSourceType.GlobalCommon;
		}
		return true;
	}

	private static BulletDataMain? GetCachedBulletData(BulletDataCacheInfo cacheInfo, string rowName, UDataTable sourceTable)
	{
		if (cacheInfo.BulletDataSourceMap.GetValueOrDefault(rowName) != sourceTable)
		{
			return null;
		}
		return cacheInfo.BulletDataMap.GetValueOrDefault(rowName);
	}

	private void RegisterSelfCacheEntity(BulletDataCacheInfo cacheInfo, int entityId, int modelId)
	{
		EntityMap[entityId] = modelId;
		cacheInfo.EntityCount++;
	}

	private static BulletDataMain? CreateBulletData(SReBulletDataMain data, string bulletDataName, int modelId)
	{
		BulletDataMain bulletDataMain = new BulletDataMain(data, bulletDataName, BulletSpecialActionRegistry.GetOverrides(modelId, bulletDataName));
		if (!bulletDataMain.CheckValid())
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Bullet, null, "子弹配置非法", ("", (object)bulletDataName));
			return null;
		}
		return bulletDataMain;
	}

	public SHitEffect? GetBulletHitData(Entity? owner, FName dataName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (FNameUtil.IsNothing(dataName))
		{
			return null;
		}
		string rowName = ((object)dataName/*cast due to constrained. prefix*/).ToString();
		BaseSkillComponent baseSkillComponent = ((owner != null) ? owner.GetComponent<BaseSkillComponent>() : null);
		if (baseSkillComponent == null)
		{
			return DataTableUtil.GetDataTableRow<SHitEffect>(HitEffectDataTableRepository.GetCommonHitEffectDataTable(), rowName);
		}
		return baseSkillComponent.GetHitEffectInfo(rowName);
	}

	private static (CreatureDataComponent? CreatureDataComp, int? ModelId) GetCreatureDataAndModelId(int entityId, Entity? owner = null)
	{
		CreatureDataComponent obj = ((owner != null) ? owner.CheckGetComponent<CreatureDataComponent>() : null) ?? EntitySystem.Instance.GetComponent<CreatureDataComponent>(entityId);
		return (CreatureDataComp: obj, ModelId: obj?.GetModelId());
	}

	private (int? ModelId, bool FromCache) ResolveModelIdWithSource(int entityId, Entity? owner = null)
	{
		if (EntityMap.TryGetValue(entityId, out var value))
		{
			return (ModelId: value, FromCache: true);
		}
		return (ModelId: GetCreatureDataAndModelId(entityId, owner).ModelId, FromCache: false);
	}

	public void EnqueueSelfPreload(int entityId, UDataTable? table)
	{
		if (GlobalData.IsPlayInEditor || table == null)
		{
			return;
		}
		var (creatureDataComponent, num) = GetCreatureDataAndModelId(entityId);
		if (creatureDataComponent == null || !creatureDataComponent.IsRole() || !num.HasValue || SelfBulletCacheMap.ContainsKey(num.Value))
		{
			return;
		}
		List<string> list = new List<string>();
		DataTableUtil.GetDataTableAllRowNamesFromTable(table, list);
		if (list.Count > 0)
		{
			BulletDataCacheInfo bulletDataCacheInfo = new BulletDataCacheInfo();
			if (CharacterModel.Instance.IsValid(entityId))
			{
				bulletDataCacheInfo.EntityCount = 1;
				EntityMap[entityId] = num.Value;
			}
			SelfBulletCacheMap[num.Value] = bulletDataCacheInfo;
			PreloadBulletConfig preloadBulletConfig = new PreloadBulletConfig();
			preloadBulletConfig.Source = EBulletPreloadSource.Self;
			preloadBulletConfig.ModelId = num.Value;
			preloadBulletConfig.EntityId = entityId;
			preloadBulletConfig.DataTable = table;
			preloadBulletConfig.RowNames = list.ToArray();
			preloadBulletConfig.CurIndex = 0;
			AddPreloadBulletConfig(preloadBulletConfig);
		}
	}

	public void EnqueueExtraPreload(int entityId, UDataTable? table)
	{
		if (GlobalData.IsPlayInEditor || table == null || !((UnrealObject)table).IsValid())
		{
			return;
		}
		var (creatureDataComponent, num) = GetCreatureDataAndModelId(entityId);
		if (creatureDataComponent == null || !creatureDataComponent.IsRole() || !num.HasValue)
		{
			return;
		}
		List<string> list = new List<string>();
		DataTableUtil.GetDataTableAllRowNamesFromTable(table, list);
		if (list.Count > 0)
		{
			if (!ExtraBulletCacheMap.ContainsKey(entityId))
			{
				BulletDataCacheInfo value = new BulletDataCacheInfo();
				ExtraBulletCacheMap[entityId] = value;
			}
			PreloadBulletConfig preloadBulletConfig = new PreloadBulletConfig();
			preloadBulletConfig.Source = EBulletPreloadSource.Extra;
			preloadBulletConfig.ModelId = num.Value;
			preloadBulletConfig.EntityId = entityId;
			preloadBulletConfig.DataTable = table;
			preloadBulletConfig.RowNames = list.ToArray();
			preloadBulletConfig.CurIndex = 0;
			AddPreloadBulletConfig(preloadBulletConfig);
		}
	}

	public void CancelExtraPreload(int entityId, UDataTable? table)
	{
		if (table == null)
		{
			return;
		}
		for (int num = PreloadBulletConfigs.Count - 1; num >= 0; num--)
		{
			if (IsTarget(PreloadBulletConfigs[num]))
			{
				PreloadBulletConfigs.RemoveAt(num);
			}
		}
		if (IsTarget(CurPreloadBulletConfig))
		{
			CurPreloadBulletConfig.CurIndex = CurPreloadBulletConfig.RowNames.Length;
		}
		bool IsTarget(PreloadBulletConfig? config)
		{
			if (config != null && config.Source == EBulletPreloadSource.Extra && config.EntityId == entityId)
			{
				return config.DataTable == table;
			}
			return false;
		}
	}

	private void AddPreloadBulletConfig(PreloadBulletConfig preloadBulletConfig)
	{
		if (CurPreloadBulletConfig != null)
		{
			PreloadBulletConfigs.Add(preloadBulletConfig);
		}
		else
		{
			CurPreloadBulletConfig = preloadBulletConfig;
		}
	}

	public void TickPreload()
	{
		if (CurPreloadBulletConfig == null)
		{
			return;
		}
		if (CurPreloadBulletConfig.RowNames.Length <= CurPreloadBulletConfig.CurIndex)
		{
			if (PreloadBulletConfigs.Count == 0)
			{
				CurPreloadBulletConfig = null;
				return;
			}
			CurPreloadBulletConfig = PreloadBulletConfigs[PreloadBulletConfigs.Count - 1];
			PreloadBulletConfigs.RemoveAt(PreloadBulletConfigs.Count - 1);
			if (CurPreloadBulletConfig.RowNames.Length <= CurPreloadBulletConfig.CurIndex)
			{
				return;
			}
		}
		TickPreloadOne(CurPreloadBulletConfig);
	}

	private void TickPreloadOne(PreloadBulletConfig config)
	{
		string text = config.RowNames[config.CurIndex];
		BulletDataCacheInfo preloadTargetCache = GetPreloadTargetCache(config);
		if (preloadTargetCache == null)
		{
			config.CurIndex = config.RowNames.Length;
			return;
		}
		SReBulletDataMain preloadRowData = GetPreloadRowData(config, text);
		if ((UnrealScriptStructProxy)(object)preloadRowData == (UnrealScriptStructProxy)null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("rowName", text);
			buffer[1] = ("source", config.Source);
			buffer[2] = ("modelId", config.ModelId);
			buffer[3] = ("index", config.CurIndex);
			instance.Error((ELogModule)74, (ELogAuthor)17, "子弹配置为空", (ReadOnlySpan<(string, object)>)buffer);
			config.CurIndex++;
		}
		else
		{
			BulletDataMain bulletDataMain = CreateBulletData(preloadRowData, text, config.ModelId);
			if (bulletDataMain == null)
			{
				config.CurIndex++;
				return;
			}
			bulletDataMain.Preload();
			preloadTargetCache.BulletDataMap[text] = bulletDataMain;
			preloadTargetCache.BulletDataSourceMap[text] = config.DataTable;
			config.CurIndex++;
		}
	}

	private BulletDataCacheInfo? GetPreloadTargetCache(PreloadBulletConfig config)
	{
		switch (config.Source)
		{
		case EBulletPreloadSource.Self:
		{
			SelfBulletCacheMap.TryGetValue(config.ModelId, out BulletDataCacheInfo value2);
			return value2;
		}
		case EBulletPreloadSource.Extra:
		{
			ExtraBulletCacheMap.TryGetValue(config.EntityId, out BulletDataCacheInfo value);
			return value;
		}
		default:
			return null;
		}
	}

	private SReBulletDataMain? GetPreloadRowData(PreloadBulletConfig config, string rowName)
	{
		return DataTableUtil.GetDataTableRow<SReBulletDataMain>(config.DataTable, rowName);
	}

	public void ClearPreload()
	{
		CurPreloadBulletConfig = null;
		PreloadBulletConfigs.Clear();
	}

	public void PreloadCommonWhitelist()
	{
		if (GlobalData.IsPlayInEditor)
		{
			return;
		}
		UDataTable commonBulletDataTable = BulletDataTableRepository.GetCommonBulletDataTable();
		if (commonBulletDataTable == null)
		{
			return;
		}
		string[] commonPreloadWhitelist = CommonPreloadWhitelist;
		foreach (string text in commonPreloadWhitelist)
		{
			if (GlobalCommonBulletCache.BulletDataMap.ContainsKey(text) && GlobalCommonBulletCache.BulletDataSourceMap.GetValueOrDefault(text) == commonBulletDataTable)
			{
				continue;
			}
			SReBulletDataMain dataTableRow = DataTableUtil.GetDataTableRow<SReBulletDataMain>(commonBulletDataTable, text);
			if ((UnrealScriptStructProxy)(object)dataTableRow == (UnrealScriptStructProxy)null)
			{
				Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "公共子弹白名单预热失败：全局公共子弹表中无对应行", new ReadOnlySpan<(string, object)>(("rowName", (object)text)));
				continue;
			}
			BulletDataMain bulletDataMain = CreateBulletData(dataTableRow, text, 0);
			if (bulletDataMain != null)
			{
				bulletDataMain.Preload();
				GlobalCommonBulletCache.BulletDataMap[text] = bulletDataMain;
				GlobalCommonBulletCache.BulletDataSourceMap[text] = commonBulletDataTable;
			}
		}
	}

	public static BulletConfig GetOrCreateInstance()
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
		_Instance = new BulletConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BulletConfig()
	{
		CommonPreloadWhitelist = new string[2] { "100121", "100122" };
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
