using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingRiskConfigContext : IMowingRiskContextDisposable
{
	private Dictionary<EMowingBuffType, IMowingRiskConfigQualityData> type2QualityData;

	public Dictionary<int, bool> IsInstanceNewCache
	{
		get
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.MowingRiskIsInstanceNew);
			if (player == null)
			{
				Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
				IReadOnlyList<RiskHarvestInst> configList = ConfigRiskHarvestInstAll.GetConfigList(true);
				if (configList != null)
				{
					foreach (RiskHarvestInst item in configList)
					{
						RiskHarvestInst current = item;
						dictionary[current.Id] = true;
					}
				}
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.MowingRiskIsInstanceNew, dictionary);
				return dictionary;
			}
			return player;
		}
		set
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.MowingRiskIsInstanceNew, value);
		}
	}

	public MowingRiskConfigContext()
	{
		type2QualityData = new Dictionary<EMowingBuffType, IMowingRiskConfigQualityData>
		{
			{
				EMowingBuffType.BasicLow,
				new MowingRiskConfigQualityData
				{
					HexColor = EMowingBuffQualityHexColor.Blue,
					CfgQualityInfoId = InventoryDefine.EQuality.Blue,
					BackgroundResource = EMowingBuffIntroduceQualityBackground.Blue
				}
			},
			{
				EMowingBuffType.BasicHigh,
				new MowingRiskConfigQualityData
				{
					HexColor = EMowingBuffQualityHexColor.Purple,
					CfgQualityInfoId = InventoryDefine.EQuality.Purple,
					BackgroundResource = EMowingBuffIntroduceQualityBackground.Purple
				}
			},
			{
				EMowingBuffType.Super,
				new MowingRiskConfigQualityData
				{
					HexColor = EMowingBuffQualityHexColor.Gold,
					CfgQualityInfoId = InventoryDefine.EQuality.Orange,
					BackgroundResource = EMowingBuffIntroduceQualityBackground.Gold
				}
			}
		};
	}

	public void Dispose()
	{
	}

	public EMowingBuffQualityHexColor GetBuffHexColorById(int id)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRiskHarvestBuffGroupById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return EMowingBuffQualityHexColor.Default;
		}
		Dictionary<EMowingBuffType, IMowingRiskConfigQualityData> dictionary = type2QualityData;
		RiskHarvestBuffGroup value = config.Value;
		if (!dictionary.TryGetValue((EMowingBuffType)value.BuffType, out IMowingRiskConfigQualityData value2))
		{
			return EMowingBuffQualityHexColor.Default;
		}
		return value2.HexColor;
	}

	public string GetBuffNameTextIdById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRiskHarvestBuffGroupById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			RiskHarvestBuffGroup valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.BuffName;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public string GetBuffDescriptionTextIdById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRiskHarvestBuffGroupById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			RiskHarvestBuffGroup valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.BuffDesc;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public string[] GetBuffDescriptionArgsById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRiskHarvestBuffGroupById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			RiskHarvestBuffGroup valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.BuffFactors();
		}
		if (obj == null)
		{
			obj = Array.Empty<string>();
		}
		return (string[])obj;
	}

	public string GetBuffIconPathById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRiskHarvestBuffGroupById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			RiskHarvestBuffGroup valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.BuffIcon;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public Nullable GetBuffQualityInfoById(int id)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRiskHarvestBuffGroupById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return null;
		}
		Dictionary<EMowingBuffType, IMowingRiskConfigQualityData> dictionary = type2QualityData;
		RiskHarvestBuffGroup value = config.Value;
		if (!dictionary.TryGetValue((EMowingBuffType)value.BuffType, out IMowingRiskConfigQualityData value2))
		{
			return null;
		}
		return CommonConfig.Instance?.GetItemQualityById((int)value2.CfgQualityInfoId);
	}

	public string GetBuffQualityPathById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable buffQualityInfoById = GetBuffQualityInfoById(id);
		object obj;
		if (!buffQualityInfoById.HasValue)
		{
			obj = null;
		}
		else
		{
			QualityInfo valueOrDefault = buffQualityInfoById.GetValueOrDefault();
			obj = valueOrDefault.MediumItemGridQualitySpritePath;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public string GetNewBuffNameHexColorById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable buffQualityInfoById = GetBuffQualityInfoById(id);
		object obj;
		if (!buffQualityInfoById.HasValue)
		{
			obj = null;
		}
		else
		{
			QualityInfo valueOrDefault = buffQualityInfoById.GetValueOrDefault();
			obj = valueOrDefault.TextColor;
		}
		if (obj == null)
		{
			obj = EMowingBuffQualityHexColor.Default.ToString();
		}
		return (string)obj;
	}

	public string GetNewBuffQualityTexPathById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable buffQualityInfoById = GetBuffQualityInfoById(id);
		object obj;
		if (!buffQualityInfoById.HasValue)
		{
			obj = null;
		}
		else
		{
			QualityInfo valueOrDefault = buffQualityInfoById.GetValueOrDefault();
			obj = valueOrDefault.TextureAcquireBg;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public string GetNewBuffQualityFlowTexPathById(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable buffQualityInfoById = GetBuffQualityInfoById(id);
		object obj;
		if (!buffQualityInfoById.HasValue)
		{
			obj = null;
		}
		else
		{
			QualityInfo valueOrDefault = buffQualityInfoById.GetValueOrDefault();
			obj = valueOrDefault.TextureAcquireFlow;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public bool IsNewBuffGoldenById(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable buffQualityInfoById = GetBuffQualityInfoById(id);
		if (!buffQualityInfoById.HasValue)
		{
			return false;
		}
		QualityInfo valueOrDefault = buffQualityInfoById.GetValueOrDefault();
		return valueOrDefault.Id == 5;
	}

	public string GetBuffIntroduceBackgroundPath(int id)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRiskHarvestBuffGroupById.GetConfig(id, true);
		if (config.HasValue)
		{
			Dictionary<EMowingBuffType, IMowingRiskConfigQualityData> dictionary = type2QualityData;
			RiskHarvestBuffGroup value = config.Value;
			if (dictionary.TryGetValue((EMowingBuffType)value.BuffType, out IMowingRiskConfigQualityData value2))
			{
				return UiResourceConfig.Instance.GetResourcePath(value2.BackgroundResource.ToString());
			}
		}
		return string.Empty;
	}

	public int GetBuffMaxCountByArtifactId(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRiskHarvestArtifactById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return 0;
		}
		RiskHarvestArtifact value = config.Value;
		int[] array = value.BasicBuffGroup();
		if (array.Length == 0)
		{
			return 0;
		}
		return array[^1];
	}

	public int GetProgressLevel(int id, int count)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RiskHarvestArtifact artifactConfig = GetArtifactConfig(id);
		int[] array = artifactConfig.BasicBuffGroup();
		int num = array[^1];
		if (count >= num)
		{
			return array.Length;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (count < array[i])
			{
				return i;
			}
		}
		return 0;
	}

	public float GetProgressOverallPercentage(int id, int count)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RiskHarvestArtifact artifactConfig = GetArtifactConfig(id);
		int[] array = artifactConfig.BasicBuffGroup();
		int num = array[^1];
		if (count >= num)
		{
			return 1f;
		}
		int progressLevel = GetProgressLevel(id, count);
		int num2 = ((progressLevel > 0) ? array[progressLevel - 1] : 0);
		int num3 = array[progressLevel];
		return (float)(count - num2) / (float)(num3 - num2);
	}

	public float GetProgressPartialPercentage(int id, int count)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RiskHarvestArtifact artifactConfig = GetArtifactConfig(id);
		int num = artifactConfig.BasicBuffGroup()[^1];
		if (count >= num)
		{
			return 1f;
		}
		int progressLevel = GetProgressLevel(id, count);
		float progressOverallPercentage = GetProgressOverallPercentage(id, count);
		int buffGroupLength = artifactConfig.BuffGroupLength;
		return (progressOverallPercentage + (float)progressLevel) / (float)buffGroupLength;
	}

	public RiskHarvestArtifact GetArtifactConfig(int artifactId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigRiskHarvestArtifactById.GetConfig(artifactId, true).Value;
	}

	public int GetBuffThresholdByArtifactIdAndIndex(int artifactId, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RiskHarvestArtifact artifactConfig = GetArtifactConfig(artifactId);
		return artifactConfig.BasicBuffGroup()[index];
	}

	public int GetBuffIdByArtifactIdAndIndex(int artifactId, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RiskHarvestArtifact artifactConfig = GetArtifactConfig(artifactId);
		return artifactConfig.BuffGroup()[index];
	}

	public Nullable GetBuffConfigById(int id)
	{
		return ConfigRiskHarvestBuffGroupById.GetConfig(id, true);
	}

	public EMowingBuffType? GetBuffTypeById(int id)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRiskHarvestBuffGroupById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return null;
		}
		RiskHarvestBuffGroup value = config.Value;
		return (EMowingBuffType)value.BuffType;
	}

	public int? GetIdByInstanceId(int instanceId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRiskHarvestInstByInstanceID.GetConfig(instanceId, true);
		if (!config.HasValue)
		{
			return null;
		}
		RiskHarvestInst valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.Id;
	}

	public int GetInstanceRewardScoreById(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRiskHarvestInstById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return 0;
		}
		RiskHarvestInst valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.RewardScore;
	}

	public int GetScoreToUnlockById(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRiskHarvestInstById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return 0;
		}
		RiskHarvestInst value = config.Value;
		if (value.UnlockInst != 0)
		{
			value = config.Value;
			return value.UnlockScore;
		}
		return 0;
	}

	public bool IsSuperBuffByBuffId(int id)
	{
		return GetBuffTypeById(id) == EMowingBuffType.Super;
	}

	public bool IsSuperBuffAvailable(int artifactId, int buffId, int basicBuffTotalCount)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!IsSuperBuffByBuffId(buffId))
		{
			return false;
		}
		RiskHarvestArtifact artifactConfig = GetArtifactConfig(artifactId);
		int[] array = artifactConfig.BasicBuffGroup();
		int[] array2 = artifactConfig.BuffGroup();
		for (int i = 0; i < array.Length; i++)
		{
			if (array2[i] == buffId && basicBuffTotalCount >= array[i])
			{
				return true;
			}
		}
		return false;
	}

	public IReadOnlyList<RiskHarvestInst> GetRiskHarvestInstByActivityId(int activityId)
	{
		return ConfigRiskHarvestInstByActivityId.GetConfigList(activityId, true) ?? Array.Empty<RiskHarvestInst>();
	}

	public IReadOnlyList<RiskHarvestScoreReward> GetRiskHarvestScoreRewardByActivityId(int activityId)
	{
		return ConfigRiskHarvestScoreRewardByActivityId.GetConfigList(activityId, true) ?? Array.Empty<RiskHarvestScoreReward>();
	}

	public IReadOnlyList<RiskHarvestBuffGroup> GetBuffConfigListByActivityId(int activityId)
	{
		return ConfigRiskHarvestBuffGroupByActivityId.GetConfigList(activityId, true) ?? Array.Empty<RiskHarvestBuffGroup>();
	}
}
