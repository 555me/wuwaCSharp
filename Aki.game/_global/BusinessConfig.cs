using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class BusinessConfig : ConfigBase
{
	private static BusinessConfig? _Instance;

	public static BusinessConfig Instance => _Instance;

	public TrackMoonEntrust GetDelegationConfig(int delegateId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigTrackMoonEntrustById.GetConfig(delegateId, true).Value;
	}

	public Evaluate GetEvaluateByLevel(int level)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigEvaluateById.GetConfig(level, true).Value;
	}

	public Character GetCharacterConfig(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigCharacterById.GetConfig(id, true).Value;
	}

	public EntrustRole GetEntrustRoleById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigEntrustRoleById.GetConfig(id, true).Value;
	}

	public IReadOnlyList<EntrustRole> GetEntrustRoleAll()
	{
		return ConfigEntrustRoleAll.GetConfigList(true);
	}

	public IReadOnlyList<Popularity> GetPopularityAll()
	{
		return ConfigPopularityAll.GetConfigList(true);
	}

	public IReadOnlyList<RoleDevelopCurve> GetRoleDevelopCurveByGroupId(int groupId)
	{
		return ConfigRoleDevelopCurveByGroupId.GetConfigList(groupId, true);
	}

	public EntrustFinishDialog GetEntrustFinishDialogByIdAndLevel(int id, int level)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ConfigEntrustFinishDialogByEntrustIdAndLevel.GetConfig(id, level, true).Value;
	}

	public EntrustType GetEntrustTypeById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigEntrustTypeById.GetConfig(id, true).Value;
	}

	public TrainRoleDialog GetTrainRoleDialogByIdAndType(int id, int type)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ConfigTrainRoleDialogByRoleIdAndTrainType.GetConfig(id, type, true).Value;
	}

	public RoleDevelopType GetRoleDevelopTypeById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigRoleDevelopTypeById.GetConfig(id, true).Value;
	}

	public int GetPowerItemId()
	{
		return ConfigCommonParamById.GetIntConfig("MoonFiestaEnergyItemId").GetValueOrDefault();
	}

	public int GetCoinItemId()
	{
		return ConfigCommonParamById.GetIntConfig("MoonFiestaCoinItemId").GetValueOrDefault();
	}

	public int GetWishItemId()
	{
		return ConfigCommonParamById.GetIntConfig("MoonFiestaWishItemId").GetValueOrDefault();
	}

	public int GetPopularityItemId()
	{
		return ConfigCommonParamById.GetIntConfig("MoonFiestaPopularityItemId").GetValueOrDefault();
	}

	public int GetTokenItemId()
	{
		return ConfigCommonParamById.GetIntConfig("MoonFiestaTokenItemId").GetValueOrDefault();
	}

	public string GetTipsCommonRoleIcon()
	{
		return ConfigCommonParamById.GetStringConfig("MoonFiestaHintRole") ?? "";
	}

	public int GetSkipAnimDelayTime()
	{
		return ConfigCommonParamById.GetIntConfig("MoonChasingBusinessSkipAnimDelayTime").GetValueOrDefault();
	}

	public int GetEntrustScoreMax()
	{
		return ConfigCommonParamById.GetIntConfig("MoonChasingEntrustScoreMax").GetValueOrDefault();
	}

	public int GetRoleCharacterMax()
	{
		return ConfigCommonParamById.GetIntConfig("MoonChasingRoleCharacterMax").GetValueOrDefault();
	}

	public static BusinessConfig GetOrCreateInstance()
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
		_Instance = new BusinessConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BusinessConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
