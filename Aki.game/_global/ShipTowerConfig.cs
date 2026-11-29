using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ShipTowerConfig : ConfigBase
{
	private static ShipTowerConfig? _Instance;

	public static ShipTowerConfig Instance => _Instance;

	public Nullable GetStageCfgById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigSlashAndTowerCfgById.GetConfig(id, true).Value;
	}

	public IReadOnlyList<SlashTowerShowStage>? GetAllShowStageCfg()
	{
		return ConfigSlashTowerShowStageAll.GetConfigList(true);
	}

	public Nullable GetStageInfoCfgByInstId(int instId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigSlashTowerStageInfoByInstId.GetConfig(instId, true).Value;
	}

	public IReadOnlyList<SlashAndTowerCfg>? GetStageCfgBySeason(int season)
	{
		return ConfigSlashAndTowerCfgBySeason.GetConfigList(season, true);
	}

	public IReadOnlyList<SlashAndTowerReward>? GetChallengeRewardCfgBySeason(int season)
	{
		return ConfigSlashAndTowerRewardByBelongToSeason.GetConfigList(season, true);
	}

	public IReadOnlyList<SlashBuffToItem>? GetAllBuffCfg()
	{
		return ConfigSlashBuffToItemAll.GetConfigList(true);
	}

	public Nullable GetBuffCfgById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigSlashBuffToItemById.GetConfig(id, true).Value;
	}

	public Nullable GetBuffCfgByItemId(int itemId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigSlashBuffToItemByItemId.GetConfig(itemId, true).Value;
	}

	public IReadOnlyList<SlashBuffToItem>? GetBuffCfgBySeason(int season)
	{
		return ConfigSlashBuffToItemBySeason.GetConfigList(season, true);
	}

	public Nullable GetBuffCfgByItemIdAndSeason(int itemId, int season)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ConfigSlashBuffToItemByItemIdAndSeason.GetConfig(itemId, season, true).Value;
	}

	public IReadOnlyList<SlashBuffToItem>? GetBuffCfgByItemIdList(int itemId)
	{
		return ConfigSlashBuffToItemByItemIdList.GetConfigList(itemId, true);
	}

	public Nullable GetWordInfoCfgById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigSlashTowerTagInfoById.GetConfig(id, true).Value;
	}

	public Nullable GetSeasonCfgById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigSlashAndTowerSeasonById.GetConfig(id, true).Value;
	}

	public static ShipTowerConfig GetOrCreateInstance()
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
		_Instance = new ShipTowerConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ShipTowerConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
