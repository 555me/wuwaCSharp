using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Morale;

[Config(0)]
public class MoraleConfig : ConfigBase
{
	private static MoraleConfig? _Instance;

	public static MoraleConfig Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public IReadOnlyList<OccupyScore> GetAllScoreConfigList()
	{
		return ConfigOccupyScoreAll.GetConfigList(true) ?? Array.Empty<OccupyScore>();
	}

	public IReadOnlyList<FlagArea> GetFlagConfigListByAreaId(int areaId)
	{
		return ConfigFlagAreaByAreaId.GetConfigList(areaId, true) ?? Array.Empty<FlagArea>();
	}

	public Nullable GetFlagTypeConfig(int flagTypeId)
	{
		return ConfigMoraleFlagTypeByType.GetConfig(flagTypeId, true);
	}

	public IReadOnlyList<MoraleLvPower> GetAllMoraleLvPowerConfigList()
	{
		return ConfigMoraleLvPowerAll.GetConfigList(true) ?? Array.Empty<MoraleLvPower>();
	}

	public IReadOnlyList<MoraleArea> GetAllAreaConfigList()
	{
		return ConfigMoraleAreaAll.GetConfigList(true) ?? Array.Empty<MoraleArea>();
	}

	public IReadOnlyList<int> GetAllAttrAddIdList()
	{
		return ConfigCommonParamById.GetIntArrayConfig("MoraleRoleAttrAddIdList") ?? Array.Empty<int>();
	}

	public Nullable GetRoleAttrAddConfigByLv(int lv)
	{
		return ConfigMoraleRoleGrowthByLevel.GetConfig(lv, true);
	}

	public int GetScoreProgressRichValue()
	{
		return ConfigCommonParamById.GetIntConfig("MoraleScoreProgressRichValue").GetValueOrDefault();
	}

	public int GetMoraleGameOverQuestId()
	{
		return ConfigCommonParamById.GetIntConfig("MoraleGameOver").GetValueOrDefault();
	}

	public bool GetMoraleMarkIsAutoTrack()
	{
		return ConfigCommonParamById.GetBoolConfig("MoraleMarkIsAutoTrack") == true;
	}

	public int GetMoraleBuffShowTime()
	{
		return ConfigCommonParamById.GetIntConfig("MoraleBuffShowTime") ?? 1;
	}

	public bool GetMoraleSelectHighLevelFlag()
	{
		return ConfigCommonParamById.GetBoolConfig("MoraleSelectHighLevelFlag") == true;
	}

	public bool GetMoraleIsShowSmallFlagProgress()
	{
		return ConfigCommonParamById.GetBoolConfig("MoraleIsShowSmallFlagProgress") == true;
	}

	public bool GetMoraleHighFlagUnFinishIsShowExploreBoxProgress()
	{
		return ConfigCommonParamById.GetBoolConfig("MoraleHighFlagUnFinishIsShowExploreBoxProgress") == true;
	}

	public static MoraleConfig GetOrCreateInstance()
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
		_Instance = new MoraleConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoraleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
