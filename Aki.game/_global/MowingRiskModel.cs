using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Google.Protobuf.Collections;

[Model(0)]
public class MowingRiskModel : ModelBase
{
	private static MowingRiskModel? _Instance;

	private MowingRiskConfigContext ConfigContext { get; set; }

	private MowingRiskProtocolContext ProtocolContext { get; set; }

	private MowingRiskUiContext UiContext { get; set; }

	private bool IsContextInit { get; set; }

	public ActivityBaseData ActivityData => ProtocolContext;

	public EMowingBuffViewUsage CurrentBuffViewUsage
	{
		get
		{
			return UiContext.CurrentBuffViewUsage;
		}
		set
		{
			UiContext.CurrentBuffViewUsage = value;
		}
	}

	public EMowingBuffTabViewType CurrentBuffViewType
	{
		get
		{
			return UiContext.CurrentBuffViewType;
		}
		set
		{
			UiContext.CurrentBuffViewType = value;
		}
	}

	public int? CurrentChosenOverviewBuffId
	{
		get
		{
			int? num = UiContext.CurrentChosenOverviewBuffId;
			if (!num.HasValue)
			{
				num = GetDefaultChosenOverviewBuffId();
				UiContext.CurrentChosenOverviewBuffId = num;
			}
			return num;
		}
		set
		{
			UiContext.CurrentChosenOverviewBuffId = value;
		}
	}

	public int? CurrentChosenProgressIndex
	{
		get
		{
			int? num = UiContext.CurrentChosenProgressIndex;
			if (!num.HasValue)
			{
				num = 0;
				UiContext.CurrentChosenProgressIndex = num;
			}
			return num;
		}
		set
		{
			UiContext.CurrentChosenProgressIndex = value;
		}
	}

	public int CurrentHelpButtonId => ProtocolContext.GetHelpId();

	public int CurrentInstanceId => InstanceDungeonEntranceModel.Instance?.SelectInstanceId ?? 0;

	public bool IsNewInstanceOpen
	{
		get
		{
			Dictionary<int, bool> isInstanceNewCache = ConfigContext.IsInstanceNewCache;
			Dictionary<double, bool> dictionary = new Dictionary<double, bool>();
			foreach (var (id, flag2) in isInstanceNewCache)
			{
				double instanceUnlockTimestampById = ProtocolContext.GetInstanceUnlockTimestampById(id);
				if (!dictionary.TryGetValue(instanceUnlockTimestampById, out var value))
				{
					value = true;
				}
				bool flag3 = ProtocolContext.IsInstancePassUnlockTimeById(id);
				dictionary[instanceUnlockTimestampById] = (value && !ProtocolContext.IsInstancePlayedById(id)) & flag2 & flag3;
			}
			foreach (bool value2 in dictionary.Values)
			{
				if (value2)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool IsPreQuestFinished => ProtocolContext.GetPreGuideQuestFinishState();

	public int UnFinishPreGuideQuestId => ProtocolContext.GetUnFinishPreGuideQuestId();

	public string InstanceSubViewResourceId => "UiItem_CheckpointsMowing";

	public string ActivityTitleTextId
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable localConfig = ref ProtocolContext.LocalConfig;
			object obj;
			if (!localConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				Activity valueOrDefault = localConfig.GetValueOrDefault();
				obj = valueOrDefault.Title;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			return (string)obj;
		}
	}

	public string ActivityDescriptionTextId
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable localConfig = ref ProtocolContext.LocalConfig;
			object obj;
			if (!localConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				Activity valueOrDefault = localConfig.GetValueOrDefault();
				obj = valueOrDefault.Desc;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			return (string)obj;
		}
	}

	public bool HasAnyReward
	{
		get
		{
			if (!HasAnyInstanceReward && !HasAnyScoreReward)
			{
				return HasAnyStarReward;
			}
			return true;
		}
	}

	public bool HasAnyInstanceReward
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			foreach (RiskHarvestInst item in ConfigContext.GetRiskHarvestInstByActivityId(ProtocolContext.Id))
			{
				if (GetRewardStateByRiskHarvestInst(item) == EActivityRewardState.Enable)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool HasAnyScoreReward
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			foreach (RiskHarvestScoreReward item in ConfigContext.GetRiskHarvestScoreRewardByActivityId(ProtocolContext.Id))
			{
				if (GetRewardStateByRiskHarvestScoreReward(item) == EActivityRewardState.Enable)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool HasAnyStarReward
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			foreach (RiskHarvestInst item in ConfigContext.GetRiskHarvestInstByActivityId(ProtocolContext.Id))
			{
				RiskHarvestInst current = item;
				int num = current.StarRewardList().Length;
				for (int i = 0; i < num; i++)
				{
					if (GetRewardStateByRiskHarvestStarReward(current, i) == EActivityRewardState.Enable)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	public int MapMarkId => 380034;

	public int MapMarkType => 6;

	public int? NextNewBuffId
	{
		get
		{
			if (UiContext.NewBuffToShowCache.Count > 0)
			{
				int value = UiContext.NewBuffToShowCache[0];
				UiContext.NewBuffToShowCache.RemoveAt(0);
				return value;
			}
			return null;
		}
	}

	public static MowingRiskModel Instance => _Instance;

	public void InitContext()
	{
		if (!IsContextInit)
		{
			IsContextInit = true;
			ConfigContext = new MowingRiskConfigContext();
			ProtocolContext = new MowingRiskProtocolContext();
			UiContext = new MowingRiskUiContext(this);
		}
	}

	protected override bool OnClear()
	{
		ConfigContext?.Dispose();
		ProtocolContext?.Dispose();
		UiContext?.Dispose();
		return true;
	}

	public void SyncProtocolRiskHarvestEndNotify(RiskHarvestEndNotify message)
	{
		ProtocolContext?.ParseRiskHarvestEndNotify(message);
	}

	public void SyncProtocolRiskHarvestInstUpdateNotify(RiskHarvestInstUpdateNotify message)
	{
		ProtocolContext?.ParseRiskHarvestInstUpdateNotify(message);
	}

	public void SyncProtocolRiskHarvestArtifactNotify(RiskHarvestArtifactNotify message)
	{
		ProtocolContext?.ParseRiskHarvestArtifactNotify(message);
	}

	public void SyncProtocolRiskHarvestBuffUpdateNotify(RiskHarvestBuffUpdateNotify message)
	{
		ProtocolContext?.ParseRiskHarvestBuffUpdateNotify(message);
		UiContext?.SyncNewBuff((IEnumerable<int>)message.AddBuffGroups);
	}

	public void SyncProtocolRiskHarvestBuffUnlockNotify(RiskHarvestBuffUnlockNotify message)
	{
		ProtocolContext?.ParseRiskHarvestBuffUnlockNotify(message);
	}

	public void SyncProtocolRiskHarvestActivityUpdateNotify(RiskHarvestActivityUpdateNotify message)
	{
		ProtocolContext?.ParseRiskHarvestActivityUpdateNotify(message);
	}

	public void ResetBuffViewCache()
	{
		CurrentBuffViewType = EMowingBuffTabViewType.Overview;
		CurrentChosenOverviewBuffId = null;
		CurrentChosenProgressIndex = null;
	}

	public void ResetCacheInBattle()
	{
		ProtocolContext.ResetCacheInBattle();
		UiContext.ResetCacheInBattle();
	}

	public EMowingBuffType? GetBuffTypeByBuffId(int id)
	{
		return ConfigContext.GetBuffTypeById(id);
	}

	public RiskHarvestInst GetRiskHarvestInstConfigByInstanceId(int instanceId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return ConfigRiskHarvestInstById.GetConfig(ConfigContext.GetIdByInstanceId(instanceId).Value, true).Value;
	}

	public RiskHarvestDifficulty GetDifficultyConfigByInstanceId(int instanceId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		RiskHarvestInst value = ConfigRiskHarvestInstById.GetConfig(ConfigContext.GetIdByInstanceId(instanceId).Value, true).Value;
		return ConfigRiskHarvestDifficultyById.GetConfig(value.Difficulty, true).Value;
	}

	public int GetMonsterRatioByInstanceId(int instanceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RiskHarvestDifficulty difficultyConfigByInstanceId = GetDifficultyConfigByInstanceId(instanceId);
		return difficultyConfigByInstanceId.MonsterRatio;
	}

	public int GetRecordScoreById(int id)
	{
		return ProtocolContext.GetScoreById(id);
	}

	public int GetMaxScoreByInstanceId(int instanceId)
	{
		int value = ConfigContext.GetIdByInstanceId(instanceId).Value;
		return GetMaxScoreById(value);
	}

	public int GetMaxScoreById(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRiskHarvestInstById.GetConfig(id, true);
		if (config.HasValue)
		{
			RiskHarvestInst value = config.Value;
			return value.MaxScore;
		}
		return 0;
	}

	public float GetProgressOverallPercentage(int artifactId, int count)
	{
		return ConfigContext.GetProgressOverallPercentage(artifactId, count);
	}

	public IMowingBuffIntroduceData BuildBuffIntroduceDataInOverviewById(int id)
	{
		MowingRiskConfigContext configContext = ConfigContext;
		bool flag = ProtocolContext.IsBuffUnlocked(id);
		int? buffCountInBattleById = ProtocolContext.GetBuffCountInBattleById(id);
		MowingBuffIntroduceData mowingBuffIntroduceData = new MowingBuffIntroduceData();
		mowingBuffIntroduceData.BackgroundPath = configContext.GetBuffIntroduceBackgroundPath(id);
		mowingBuffIntroduceData.LevelTextId = ((flag && buffCountInBattleById.HasValue) ? "RiskHarvest_LV" : null);
		mowingBuffIntroduceData.LevelTextArgs = ((!flag || !buffCountInBattleById.HasValue) ? null : new string[1] { buffCountInBattleById.Value.ToString() });
		mowingBuffIntroduceData.NameTextId = (flag ? configContext.GetBuffNameTextIdById(id) : "RiskHarvest_TitleUnlock");
		mowingBuffIntroduceData.TipsTextId = (flag ? configContext.GetBuffDescriptionTextIdById(id) : "riskharvest_BuffunlockDesc");
		mowingBuffIntroduceData.TipsArgs = (flag ? configContext.GetBuffDescriptionArgsById(id) : new string[0]);
		mowingBuffIntroduceData.IconPath = (flag ? configContext.GetBuffIconPathById(id) : null);
		mowingBuffIntroduceData.HexColor = configContext.GetBuffHexColorById(id).ToString();
		mowingBuffIntroduceData.IsUnlock = flag;
		return mowingBuffIntroduceData;
	}

	public IMowingBuffIntroduceData BuildBuffIntroduceDataInProgressById(int id)
	{
		MowingRiskConfigContext configContext = ConfigContext;
		return new MowingBuffIntroduceData
		{
			BackgroundPath = configContext.GetBuffIntroduceBackgroundPath(id),
			LevelTextId = null,
			LevelTextArgs = null,
			NameTextId = configContext.GetBuffNameTextIdById(id),
			TipsTextId = configContext.GetBuffDescriptionTextIdById(id),
			TipsArgs = configContext.GetBuffDescriptionArgsById(id),
			IconPath = configContext.GetBuffIconPathById(id),
			HexColor = configContext.GetBuffHexColorById(id).ToString(),
			IsUnlock = ProtocolContext.IsBuffUnlocked(id)
		};
	}

	public IMowingBuffGridItemData BuildBuffItemDataById(int id)
	{
		MowingRiskConfigContext configContext = ConfigContext;
		bool flag = ProtocolContext.IsBuffUnlocked(id);
		return new MowingBuffGridItemData
		{
			BuffId = id,
			QualityPath = configContext.GetBuffQualityPathById(id),
			IconPath = (flag ? configContext.GetBuffIconPathById(id) : null),
			NameTextId = (flag ? configContext.GetBuffNameTextIdById(id) : "RiskHarvest_TitleUnlock"),
			IsShowBackground = true,
			IsChosen = (id == CurrentChosenOverviewBuffId),
			IsUnlock = flag,
			LevelContent = GetBuffLevelContentById(id)
		};
	}

	public IMowingBuffUnitData[] BuildSuperBuffUnitDataListById(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int artifactBasicBuffTotalCount = ProtocolContext.ArtifactBasicBuffTotalCount;
		MowingRiskConfigContext configContext = ConfigContext;
		RiskHarvestArtifact artifactConfig = configContext.GetArtifactConfig(id);
		List<IMowingBuffUnitData> list = new List<IMowingBuffUnitData>();
		for (int i = 0; i < artifactConfig.BuffGroupLength; i++)
		{
			int num = artifactConfig.BuffGroup(i);
			int buffThresholdByArtifactIdAndIndex = configContext.GetBuffThresholdByArtifactIdAndIndex(id, i);
			MowingBuffUnitData item = new MowingBuffUnitData
			{
				Index = i,
				BuffId = num,
				IsChosen = (i == CurrentChosenProgressIndex),
				IsActive = (artifactBasicBuffTotalCount >= buffThresholdByArtifactIdAndIndex),
				IconPath = configContext.GetBuffIconPathById(i),
				NameTextId = configContext.GetBuffNameTextIdById(num),
				ThresholdCount = buffThresholdByArtifactIdAndIndex
			};
			list.Add(item);
		}
		return list.ToArray();
	}

	private IMowingBuffGridItemData[] BuildBuffItemListData(IEnumerable<RiskHarvestBuffGroup> configList)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		List<IMowingBuffGridItemData> list = new List<IMowingBuffGridItemData>();
		foreach (RiskHarvestBuffGroup config in configList)
		{
			RiskHarvestBuffGroup current = config;
			list.Add(BuildBuffItemDataById(current.Id));
		}
		return list.ToArray();
	}

	public IMowingBuffOverviewData BuildOverviewViewData()
	{
		if (!CurrentChosenOverviewBuffId.HasValue)
		{
			return null;
		}
		List<IMowingBuffGridGroupData> list = new List<IMowingBuffGridGroupData>();
		bool showUnlockText = CurrentBuffViewUsage == EMowingBuffViewUsage.BeforeBattle;
		RiskHarvestBuffGroup[] superBuffConfigsAfterSort = GetSuperBuffConfigsAfterSort();
		if (superBuffConfigsAfterSort.Length != 0)
		{
			list.Add(new MowingBuffGridGroupData
			{
				GroupNameTextId = "riskharvest_superbuff",
				BuffItemList = BuildBuffItemListData(superBuffConfigsAfterSort),
				ShowUnlockText = showUnlockText
			});
		}
		RiskHarvestBuffGroup[] basicBuffConfigsAfterSort = GetBasicBuffConfigsAfterSort();
		if (basicBuffConfigsAfterSort.Length != 0)
		{
			list.Add(new MowingBuffGridGroupData
			{
				GroupNameTextId = "riskharvest_normalbuff",
				BuffItemList = BuildBuffItemListData(basicBuffConfigsAfterSort),
				ShowUnlockText = showUnlockText
			});
		}
		return new MowingBuffOverviewData
		{
			IntroduceData = BuildBuffIntroduceDataInOverviewById(CurrentChosenOverviewBuffId.Value),
			BuffGroupData = list.ToArray()
		};
	}

	public IMowingBuffProgressData BuildProgressViewData()
	{
		MowingRiskProtocolContext protocolContext = ProtocolContext;
		MowingRiskConfigContext configContext = ConfigContext;
		int artifactId = protocolContext.ArtifactId;
		int artifactBasicBuffTotalCount = protocolContext.ArtifactBasicBuffTotalCount;
		int buffMaxCountByArtifactId = configContext.GetBuffMaxCountByArtifactId(artifactId);
		int buffIdByArtifactIdAndIndex = configContext.GetBuffIdByArtifactIdAndIndex(artifactId, CurrentChosenProgressIndex.Value);
		MowingBuffProgressData mowingBuffProgressData = new MowingBuffProgressData();
		mowingBuffProgressData.ArtifactId = artifactId;
		mowingBuffProgressData.CurBasicBuffCount = artifactBasicBuffTotalCount;
		mowingBuffProgressData.MaxBasicBuffCount = buffMaxCountByArtifactId;
		mowingBuffProgressData.CountTextId = "PrefabTextItem_1333511122_Text";
		mowingBuffProgressData.CountTextArgs = new string[2]
		{
			artifactBasicBuffTotalCount.ToString(),
			buffMaxCountByArtifactId.ToString()
		};
		mowingBuffProgressData.ProgressPercentage = configContext.GetProgressOverallPercentage(artifactId, artifactBasicBuffTotalCount);
		mowingBuffProgressData.SuperBuffList = BuildSuperBuffUnitDataListById(artifactId);
		mowingBuffProgressData.IntroduceData = BuildBuffIntroduceDataInProgressById(buffIdByArtifactIdAndIndex);
		return mowingBuffProgressData;
	}

	public IMowingBuffCaptionData BuildCaptionViewData()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = InstanceDungeonEntranceConfig.Instance?.GetConfig(8500);
		MowingBuffCaptionData mowingBuffCaptionData = new MowingBuffCaptionData();
		object obj;
		InstanceDungeonEntrance valueOrDefault;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		mowingBuffCaptionData.TitleTextId = (string)obj;
		object obj2;
		if (!val.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			obj2 = valueOrDefault.TitleSprite;
		}
		if (obj2 == null)
		{
			obj2 = string.Empty;
		}
		mowingBuffCaptionData.IconPath = (string)obj2;
		return mowingBuffCaptionData;
	}

	public IMowingRiskInstanceDetailData BuildInstanceDetailDataByInstanceId(int id)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = InstanceDungeonConfig.Instance?.GetConfig(id);
		int? idByInstanceId = ConfigContext.GetIdByInstanceId(id);
		MowingRiskInstanceDetailData mowingRiskInstanceDetailData = new MowingRiskInstanceDetailData();
		object obj;
		InstanceDungeon valueOrDefault;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.MapName;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		mowingRiskInstanceDetailData.TitleTextId = (string)obj;
		object obj2;
		if (!val.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			obj2 = valueOrDefault.DungeonDesc;
		}
		if (obj2 == null)
		{
			obj2 = string.Empty;
		}
		mowingRiskInstanceDetailData.ContentTextId = (string)obj2;
		MowingRiskInstanceDetailAttributeItemData[] array = new MowingRiskInstanceDetailAttributeItemData[1];
		MowingRiskInstanceDetailAttributeItemData mowingRiskInstanceDetailAttributeItemData = new MowingRiskInstanceDetailAttributeItemData();
		object attributeTextId;
		if (!val.HasValue)
		{
			attributeTextId = null;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			attributeTextId = valueOrDefault.MonsterTips;
		}
		mowingRiskInstanceDetailAttributeItemData.AttributeTextId = (string)attributeTextId;
		array[0] = mowingRiskInstanceDetailAttributeItemData;
		IMowingRiskInstanceDetailAttributeItemData[] attributeList = array;
		mowingRiskInstanceDetailData.AttributeList = attributeList;
		mowingRiskInstanceDetailData.LockData = ((idByInstanceId.HasValue && ProtocolContext.IsInstanceUnlockedById(idByInstanceId.Value)) ? null : BuildInstanceLockDataByInstanceId(id));
		return mowingRiskInstanceDetailData;
	}

	public IMowingRiskInstanceDetailLockItemData BuildInstanceDetailLockDataByInstanceId(int id)
	{
		int? idByInstanceId = ConfigContext.GetIdByInstanceId(id);
		if (!idByInstanceId.HasValue || !ProtocolContext.IsInstanceUnlockedById(idByInstanceId.Value))
		{
			return BuildInstanceLockDataByInstanceId(id);
		}
		return null;
	}

	public IMowingRiskInstanceDetailLockItemData BuildInstanceLockDataByInstanceId(int id)
	{
		int? idByInstanceId = ConfigContext.GetIdByInstanceId(id);
		MowingRiskInstanceDetailLockItemData mowingRiskInstanceDetailLockItemData = new MowingRiskInstanceDetailLockItemData
		{
			IsUnlock = false
		};
		if (!idByInstanceId.HasValue)
		{
			return mowingRiskInstanceDetailLockItemData;
		}
		mowingRiskInstanceDetailLockItemData.LockDescriptionTextId = BuildInstanceSubtitleTextIdById(idByInstanceId.Value);
		mowingRiskInstanceDetailLockItemData.LockDescriptionTextArgs = BuildInstanceSubtitleTextArgsById(idByInstanceId.Value);
		return mowingRiskInstanceDetailLockItemData;
	}

	public IMowingRiskInstanceRecommendData BuildInstanceRecommendDataByInstanceId(int id)
	{
		int recommendLevel = InstanceDungeonConfig.Instance?.GetRecommendLevel(id, WorldLevelModel.Instance.CurWorldLevel) ?? 0;
		MowingRiskInstanceRecommendData mowingRiskInstanceRecommendData = new MowingRiskInstanceRecommendData();
		mowingRiskInstanceRecommendData.TextId = "RecommendLevel";
		mowingRiskInstanceRecommendData.TextArgs = new string[1] { recommendLevel.ToString() };
		mowingRiskInstanceRecommendData.RecommendLevel = recommendLevel;
		return mowingRiskInstanceRecommendData;
	}

	public string BuildInstanceTotalScore()
	{
		return $"{ProtocolContext.TotalScore}";
	}

	public IMowingRiskInBattleBuffData BuildInBattleBuffDataById(int id)
	{
		MowingRiskConfigContext configContext = ConfigContext;
		return new MowingRiskInBattleBuffData
		{
			IconPath = configContext.GetBuffIconPathById(id),
			TitleTextId = configContext.GetBuffNameTextIdById(id)
		};
	}

	public IMowingRiskInBattleRootData BuildInBattleRootData()
	{
		MowingRiskProtocolContext protocolContext = ProtocolContext;
		MowingRiskConfigContext configContext = ConfigContext;
		int artifactId = protocolContext.ArtifactId;
		int artifactBasicBuffTotalCount = protocolContext.ArtifactBasicBuffTotalCount;
		return new MowingRiskInBattleRootData
		{
			LevelText = configContext.GetProgressLevel(artifactId, artifactBasicBuffTotalCount).ToString(),
			ProgressPercentage = configContext.GetProgressPartialPercentage(artifactId, artifactBasicBuffTotalCount)
		};
	}

	public IActivityRewardViewData BuildActivityRewardViewData()
	{
		List<IActivityRewardDataPage> list = new List<IActivityRewardDataPage>();
		IActivityRewardDataPage activityRewardDataPage = BuildRewardPageByType(EMowingRiskRewardType.InstanceClear);
		if (activityRewardDataPage != null)
		{
			list.Add(activityRewardDataPage);
		}
		IActivityRewardDataPage activityRewardDataPage2 = BuildRewardPageByType(EMowingRiskRewardType.ScoreRecord);
		if (activityRewardDataPage2 != null)
		{
			list.Add(activityRewardDataPage2);
		}
		IActivityRewardDataPage activityRewardDataPage3 = BuildRewardPageByType(EMowingRiskRewardType.Star);
		if (activityRewardDataPage3 != null)
		{
			list.Add(activityRewardDataPage3);
		}
		return new ActivityRewardViewData
		{
			DataPageList = new List<IActivityRewardDataPage>(list),
			Source = EActivityRewardSource.MowingRisk
		};
	}

	public IMowingRiskNewBasicBuffTipsData BuildNewBuffTipsDataById(int id)
	{
		MowingRiskConfigContext configContext = ConfigContext;
		return new MowingRiskNewBasicBuffTipsData
		{
			IsGolden = configContext.IsNewBuffGoldenById(id),
			NameTextId = configContext.GetBuffNameTextIdById(id),
			NameHexColor = configContext.GetNewBuffNameHexColorById(id),
			IconPath = configContext.GetBuffIconPathById(id),
			DescriptionTextId = configContext.GetBuffDescriptionTextIdById(id),
			DescriptionArgs = configContext.GetBuffDescriptionArgsById(id),
			QualityTexPath = configContext.GetNewBuffQualityTexPathById(id),
			QualityFlowPath = configContext.GetNewBuffQualityFlowTexPathById(id)
		};
	}

	public string? BuildInstanceSubtitleTextIdByInstanceId(int id)
	{
		int? idByInstanceId = ConfigContext.GetIdByInstanceId(id);
		if (!idByInstanceId.HasValue)
		{
			return null;
		}
		return BuildInstanceSubtitleTextIdById(idByInstanceId.Value);
	}

	public string[]? BuildInstanceSubtitleTextArgsByInstanceId(int id)
	{
		int? idByInstanceId = ConfigContext.GetIdByInstanceId(id);
		if (!idByInstanceId.HasValue)
		{
			return null;
		}
		return BuildInstanceSubtitleTextArgsById(idByInstanceId.Value);
	}

	public bool CheckInstanceFinishedByInstanceId(int instanceId)
	{
		int? idByInstanceId = ConfigContext.GetIdByInstanceId(instanceId);
		if (!idByInstanceId.HasValue)
		{
			return false;
		}
		if (ProtocolContext.IsInstanceUnlockedById(idByInstanceId.Value))
		{
			int scoreById = ProtocolContext.GetScoreById(idByInstanceId.Value);
			int maxScoreById = GetMaxScoreById(idByInstanceId.Value);
			return scoreById >= maxScoreById;
		}
		return false;
	}

	public bool IsSuperBuffById(int id)
	{
		return ConfigContext.IsSuperBuffByBuffId(id);
	}

	public bool IsBuffGottenInBattleById(int id)
	{
		MowingRiskProtocolContext protocolContext = ProtocolContext;
		MowingRiskConfigContext configContext = ConfigContext;
		if (protocolContext.BasicBuffInfoInBattle.ContainsKey(id))
		{
			return true;
		}
		if (configContext.IsSuperBuffByBuffId(id))
		{
			return ConfigContext.IsSuperBuffAvailable(protocolContext.ArtifactId, id, protocolContext.ArtifactBasicBuffTotalCount);
		}
		return false;
	}

	public List<RiskHarvestBuffGroup> GetBasicBuffConfigListInBattle()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		MowingRiskProtocolContext protocolContext = ProtocolContext;
		MowingRiskConfigContext configContext = ConfigContext;
		List<RiskHarvestBuffGroup> list = new List<RiskHarvestBuffGroup>();
		foreach (int key in protocolContext.BasicBuffInfoInBattle.Keys)
		{
			Nullable buffConfigById = configContext.GetBuffConfigById(key);
			if (buffConfigById.HasValue)
			{
				list.Add(buffConfigById.Value);
			}
		}
		return list;
	}

	public List<RiskHarvestBuffGroup> GetSuperBuffConfigListInBattle()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		MowingRiskProtocolContext protocolContext = ProtocolContext;
		MowingRiskConfigContext configContext = ConfigContext;
		List<RiskHarvestBuffGroup> list = new List<RiskHarvestBuffGroup>();
		RiskHarvestArtifact artifactConfig = configContext.GetArtifactConfig(protocolContext.ArtifactId);
		int artifactBasicBuffTotalCount = protocolContext.ArtifactBasicBuffTotalCount;
		for (int i = 0; i < artifactConfig.BuffGroupLength; i++)
		{
			int id = artifactConfig.BuffGroup(i);
			int num = artifactConfig.BasicBuffGroup(i);
			if (artifactBasicBuffTotalCount >= num)
			{
				Nullable buffConfigById = configContext.GetBuffConfigById(id);
				if (buffConfigById.HasValue)
				{
					list.Add(buffConfigById.Value);
				}
			}
		}
		return list;
	}

	public IReadOnlyList<RiskHarvestBuffGroup> GetBuffConfigList()
	{
		return ConfigContext.GetBuffConfigListByActivityId(ProtocolContext.Id);
	}

	public List<RiskHarvestBuffGroup> GetBasicBuffConfigListBeforeBattle()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RiskHarvestBuffGroup> buffConfigList = GetBuffConfigList();
		List<RiskHarvestBuffGroup> list = new List<RiskHarvestBuffGroup>();
		foreach (RiskHarvestBuffGroup item in buffConfigList)
		{
			RiskHarvestBuffGroup current = item;
			if (current.BuffProgress > 0)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public List<RiskHarvestBuffGroup> GetSuperBuffConfigListBeforeBattle()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RiskHarvestBuffGroup> buffConfigList = GetBuffConfigList();
		List<RiskHarvestBuffGroup> list = new List<RiskHarvestBuffGroup>();
		foreach (RiskHarvestBuffGroup item in buffConfigList)
		{
			RiskHarvestBuffGroup current = item;
			if (current.BuffProgress == 0)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public bool IsBuffAvailableInActivity(RiskHarvestBuffGroup buffCfg)
	{
		return ProtocolContext.Id == buffCfg.ActivityId;
	}

	public bool IsInstanceUnlockedByInstanceId(int instanceId)
	{
		int? idByInstanceId = ConfigContext.GetIdByInstanceId(instanceId);
		if (!idByInstanceId.HasValue)
		{
			return false;
		}
		return ProtocolContext.IsInstanceUnlockedById(idByInstanceId.Value);
	}

	public bool IsInstanceNewById(int id)
	{
		bool value;
		return ConfigContext.IsInstanceNewCache.TryGetValue(id, out value) & value;
	}

	public void SetInstanceOldById(int id)
	{
		Dictionary<int, bool> isInstanceNewCache = ConfigContext.IsInstanceNewCache;
		isInstanceNewCache[id] = false;
		ConfigContext.IsInstanceNewCache = isInstanceNewCache;
	}

	public void SetCurrentInstancesOld()
	{
		Dictionary<int, RiskHarvestInstInfo> instanceInfo = ProtocolContext.InstanceInfo;
		Dictionary<int, bool> isInstanceNewCache = ConfigContext.IsInstanceNewCache;
		foreach (int key in instanceInfo.Keys)
		{
			if (ProtocolContext.IsInstancePassUnlockTimeById(key))
			{
				isInstanceNewCache[key] = false;
			}
		}
		ConfigContext.IsInstanceNewCache = isInstanceNewCache;
	}

	public void RecordBuffId(int buffId)
	{
		ProtocolContext.RecordBuffId(buffId);
	}

	public HashSet<int> GetRecordBuffIdSet()
	{
		return ProtocolContext.GetRecordBuffIdSet();
	}

	public bool HasBuffIdRecord(int buffId)
	{
		return GetRecordBuffIdSet().Contains(buffId);
	}

	public void RecordProgressPanelBasicBuffCount(int superBuffCount)
	{
		ProtocolContext.RecordProgressPanelBasicBuffCount(superBuffCount);
	}

	public int GetProgressPanelBasicBuffCountRecord()
	{
		return ProtocolContext.GetProgressPanelBasicBuffCountRecord();
	}

	private IActivityRewardDataPage BuildRewardPageByType(EMowingRiskRewardType type)
	{
		IActivityRewardData[] array = BuildRewardDataListByType(type);
		if (array == null || array.Length == 0)
		{
			return null;
		}
		return new ActivityRewardDataPage
		{
			TabName = GetRewardTabNameByType(type),
			TabTips = ((type == EMowingRiskRewardType.ScoreRecord) ? GetRewardTabTipsByType() : null),
			DataList = new List<IActivityRewardData>(array)
		};
	}

	private IActivityRewardData[] BuildRewardDataListByType(EMowingRiskRewardType type)
	{
		return type switch
		{
			EMowingRiskRewardType.InstanceClear => BuildRewardDataListOfInstanceClear(), 
			EMowingRiskRewardType.ScoreRecord => BuildRewardDataListOfScoreRecord(), 
			EMowingRiskRewardType.Star => BuildRewardDataListOfStar(), 
			_ => new IActivityRewardData[0], 
		};
	}

	private IActivityRewardData[] BuildRewardDataListOfInstanceClear()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		List<IActivityRewardData> list = new List<IActivityRewardData>();
		foreach (RiskHarvestInst item2 in ConfigContext.GetRiskHarvestInstByActivityId(ProtocolContext.Id))
		{
			RiskHarvestInst instCfg = item2;
			EActivityRewardState rewardStateByRiskHarvestInst = GetRewardStateByRiskHarvestInst(instCfg);
			ActivityRewardData item = new ActivityRewardData
			{
				NameText = string.Empty,
				NameTextId = instCfg.Desc,
				RewardList = RewardConfig.Instance?.GetDropPackagePreviewItemList(instCfg.Reward).ToArray(),
				RewardState = rewardStateByRiskHarvestInst,
				RewardButtonText = GetPreviewButtonTextByState(rewardStateByRiskHarvestInst),
				RewardButtonRedDot = (rewardStateByRiskHarvestInst == EActivityRewardState.Enable),
				ClickFunction = () =>
				{
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					//IL_0026: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.ContinueWith(ActivityMowingRiskController.Instance.RequestRiskHarvestInstRewardRequest(instCfg.Id), (Action)HandleRewardResponseFulfill);
				}
			};
			list.Add(item);
		}
		return list.ToArray();
	}

	private IActivityRewardData[] BuildRewardDataListOfScoreRecord()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		List<IActivityRewardData> list = new List<IActivityRewardData>();
		foreach (RiskHarvestScoreReward item2 in ConfigContext.GetRiskHarvestScoreRewardByActivityId(ProtocolContext.Id))
		{
			RiskHarvestScoreReward scoreCfg = item2;
			EActivityRewardState rewardStateByRiskHarvestScoreReward = GetRewardStateByRiskHarvestScoreReward(scoreCfg);
			ActivityRewardData item = new ActivityRewardData
			{
				NameText = string.Empty,
				NameTextId = scoreCfg.Desc,
				RewardList = RewardConfig.Instance?.GetDropPackagePreviewItemList(scoreCfg.Reward).ToArray(),
				RewardState = rewardStateByRiskHarvestScoreReward,
				RewardButtonText = GetPreviewButtonTextByState(rewardStateByRiskHarvestScoreReward),
				RewardButtonRedDot = (rewardStateByRiskHarvestScoreReward == EActivityRewardState.Enable),
				ClickFunction = () =>
				{
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					//IL_0026: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.ContinueWith(ActivityMowingRiskController.Instance.RequestRiskHarvestScoreRewardRequest(scoreCfg.Id), (Action)HandleRewardResponseFulfill);
				}
			};
			list.Add(item);
		}
		return list.ToArray();
	}

	private IActivityRewardData[] BuildRewardDataListOfStar()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		List<IActivityRewardData> list = new List<IActivityRewardData>();
		foreach (RiskHarvestInst item2 in ConfigContext.GetRiskHarvestInstByActivityId(ProtocolContext.Id))
		{
			RiskHarvestInst instCfg = item2;
			IntPair[] array = instCfg.StarRewardList();
			int num = array.Length;
			int index;
			for (index = 0; index < num; index++)
			{
				IntPair val = array[index];
				Nullable val2 = InstanceDungeonConfig.Instance?.GetConfig(instCfg.InstanceID);
				EActivityRewardState rewardStateByRiskHarvestStarReward = GetRewardStateByRiskHarvestStarReward(instCfg, index);
				ActivityRewardData activityRewardData = new ActivityRewardData();
				activityRewardData.NameText = string.Empty;
				activityRewardData.NameTextId = instCfg.StarRewardDesc;
				string[] array2 = new string[2];
				object obj;
				if (!val2.HasValue)
				{
					obj = null;
				}
				else
				{
					InstanceDungeon valueOrDefault = val2.GetValueOrDefault();
					obj = valueOrDefault.MapName;
				}
				array2[0] = ConfigMultiTextLang.GetLocalTextNew((string)obj, (string)null) ?? string.Empty;
				array2[1] = GetStarRewardTargetScore(instCfg, index).ToString();
				activityRewardData.NameTextArgs = array2;
				activityRewardData.RewardList = RewardConfig.Instance?.GetDropPackagePreviewItemList(val.Item2).ToArray();
				activityRewardData.RewardState = rewardStateByRiskHarvestStarReward;
				activityRewardData.RewardButtonText = GetPreviewButtonTextByState(rewardStateByRiskHarvestStarReward);
				activityRewardData.RewardButtonRedDot = rewardStateByRiskHarvestStarReward == EActivityRewardState.Enable;
				activityRewardData.ClickFunction = () =>
				{
					//IL_0016: Unknown result type (might be due to invalid IL or missing references)
					//IL_002c: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.ContinueWith(ActivityMowingRiskController.Instance.RequestRiskHarvestStarRewardRequest(instCfg.Id, index), (Action)HandleRewardResponseFulfill);
				};
				ActivityRewardData item = activityRewardData;
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public (int, int) GetRewardCount()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		foreach (RiskHarvestInst item in ConfigContext.GetRiskHarvestInstByActivityId(ProtocolContext.Id))
		{
			RiskHarvestInst current = item;
			if (GetRewardStateByRiskHarvestInst(current) == EActivityRewardState.Claimed)
			{
				num++;
			}
			num2++;
			int num3 = current.StarRewardList().Length;
			for (int i = 0; i < num3; i++)
			{
				if (GetRewardStateByRiskHarvestStarReward(current, i) == EActivityRewardState.Claimed)
				{
					num++;
				}
			}
			num2 += num3;
		}
		foreach (RiskHarvestScoreReward item2 in ConfigContext.GetRiskHarvestScoreRewardByActivityId(ProtocolContext.Id))
		{
			if (GetRewardStateByRiskHarvestScoreReward(item2) == EActivityRewardState.Claimed)
			{
				num++;
			}
			num2++;
		}
		return (num, num2);
	}

	private EActivityRewardState GetRewardStateByRiskHarvestInst(RiskHarvestInst cfg)
	{
		if (!ProtocolContext.InstanceInfo.TryGetValue(cfg.Id, out RiskHarvestInstInfo value))
		{
			return EActivityRewardState.Disabled;
		}
		if (!value.IsUnlock || value.Score < cfg.RewardScore)
		{
			return EActivityRewardState.Disabled;
		}
		if (value.Rewarded)
		{
			return EActivityRewardState.Claimed;
		}
		return EActivityRewardState.Enable;
	}

	private EActivityRewardState GetRewardStateByRiskHarvestStarReward(RiskHarvestInst cfg, int index)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		if (!ProtocolContext.InstanceInfo.TryGetValue(cfg.Id, out RiskHarvestInstInfo value))
		{
			return EActivityRewardState.Disabled;
		}
		if (!value.IsUnlock)
		{
			return EActivityRewardState.Disabled;
		}
		RepeatedField<RiskHarvestStarRewardInfo> starRewardInfos = value.StarRewardInfos;
		if (starRewardInfos == null || index < 0 || index >= starRewardInfos.Count)
		{
			return EActivityRewardState.Disabled;
		}
		RiskHarvestStarRewardInfo val = starRewardInfos[index];
		int targetScore = val.TargetScore;
		if (value.Score < targetScore)
		{
			return EActivityRewardState.Disabled;
		}
		if ((int)val.StarRewardStates == 2)
		{
			return EActivityRewardState.Claimed;
		}
		return EActivityRewardState.Enable;
	}

	private EActivityRewardState GetRewardStateByRiskHarvestScoreReward(RiskHarvestScoreReward cfg)
	{
		MowingRiskProtocolContext protocolContext = ProtocolContext;
		if (protocolContext.TotalScore < cfg.Score)
		{
			return EActivityRewardState.Disabled;
		}
		if (protocolContext.HasScoreRewarded(cfg.Id))
		{
			return EActivityRewardState.Claimed;
		}
		return EActivityRewardState.Enable;
	}

	private int GetStarRewardTargetScore(RiskHarvestInst cfg, int index)
	{
		if (!ProtocolContext.InstanceInfo.TryGetValue(cfg.Id, out RiskHarvestInstInfo value))
		{
			return 0;
		}
		RepeatedField<RiskHarvestStarRewardInfo> starRewardInfos = value.StarRewardInfos;
		if (starRewardInfos == null || index < 0 || index >= starRewardInfos.Count)
		{
			return 0;
		}
		return starRewardInfos[index].TargetScore;
	}

	private string GetPreviewButtonTextByState(EActivityRewardState state)
	{
		return state switch
		{
			EActivityRewardState.Claimed => ConfigMultiTextLang.GetLocalTextNew("TowerDefence_Getbt1", (string)null) ?? string.Empty, 
			EActivityRewardState.Enable => ConfigMultiTextLang.GetLocalTextNew("TowerDefence_Getbt1", (string)null) ?? string.Empty, 
			EActivityRewardState.Disabled => ConfigMultiTextLang.GetLocalTextNew("TowerDefence_Getbt3", (string)null) ?? string.Empty, 
			_ => string.Empty, 
		};
	}

	private string GetRewardTabNameByType(EMowingRiskRewardType type)
	{
		return type switch
		{
			EMowingRiskRewardType.InstanceClear => TextConfig.Instance.GetTextById("BossRushLevelRewardText") ?? string.Empty, 
			EMowingRiskRewardType.ScoreRecord => TextConfig.Instance.GetTextById("RiskHarvest_PointTap") ?? string.Empty, 
			EMowingRiskRewardType.Star => ConfigMultiTextLang.GetLocalTextNew("RiskHarvest_StarRewardTap", (string)null) ?? string.Empty, 
			_ => string.Empty, 
		};
	}

	private string GetRewardTabTipsByType()
	{
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("RiskHarvest_InstanceToppoint", (string)null), new string[1] { ProtocolContext.TotalScore.ToString() });
	}

	private string GetBuffLevelContentById(int id)
	{
		int? buffCountInBattleById = ProtocolContext.GetBuffCountInBattleById(id);
		if (!buffCountInBattleById.HasValue)
		{
			return null;
		}
		return StringUtils.Format(TextConfig.Instance.GetTextById("OverSeaServerLv"), new string[1] { buffCountInBattleById.Value.ToString() });
	}

	private string BuildInstanceSubtitleTextIdById(int id)
	{
		if (ProtocolContext.IsInstanceUnlockedById(id))
		{
			return GetInstanceUnlockTextIdById(id);
		}
		return GetInstanceLockTextIdById(id);
	}

	public string GetInstanceUnlockTextIdById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		RiskHarvestInst value = ConfigRiskHarvestInstById.GetConfig(id, true).Value;
		if (!value.Accumulate)
		{
			return "RiskHarvest_InstanceToppoint";
		}
		return "RiskHarvest_TotleScore";
	}

	public string GetInstanceLockTextIdByInstanceId(int instanceId)
	{
		int? idByInstanceId = ConfigContext.GetIdByInstanceId(instanceId);
		if (!idByInstanceId.HasValue)
		{
			return string.Empty;
		}
		return GetInstanceLockTextIdById(idByInstanceId.Value);
	}

	public string GetInstanceLockTextIdById(int id)
	{
		if (!ProtocolContext.IsInstancePassUnlockTimeById(id))
		{
			return "Text_ActiveToOpenTime_Text";
		}
		return "RiskHarvest_Unlock";
	}

	private string[] BuildInstanceSubtitleTextArgsById(int id)
	{
		if (ProtocolContext.IsInstanceUnlockedById(id))
		{
			int scoreById = ProtocolContext.GetScoreById(id);
			return new string[1] { scoreById.ToString() };
		}
		return GetLockTextArgsById(id);
	}

	public string[] GetLockTextArgsById(int id)
	{
		List<string> list = new List<string>();
		double instanceUnlockTimestampById = ProtocolContext.GetInstanceUnlockTimestampById(id);
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		if (instanceUnlockTimestampById > serverTimeStamp)
		{
			double num = instanceUnlockTimestampById - serverTimeStamp;
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat(num * TimeUtil.Instance.Millisecond);
			list.Add(remainTimeDataFormat.CountDownText ?? string.Empty);
			return list.ToArray();
		}
		list.Add(ConfigContext.GetScoreToUnlockById(id).ToString());
		return list.ToArray();
	}

	public string[]? GetLockTextArgsByInstanceId(int instanceId)
	{
		int? idByInstanceId = ConfigContext.GetIdByInstanceId(instanceId);
		if (!idByInstanceId.HasValue)
		{
			return null;
		}
		return GetLockTextArgsById(idByInstanceId.Value);
	}

	private void HandleRewardResponseFulfill()
	{
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRewardPopUpView, BuildActivityRewardViewData());
	}

	public int? GetDefaultChosenOverviewBuffId()
	{
		List<RiskHarvestBuffGroup> basicBuffConfigListBeforeBattle = GetBasicBuffConfigListBeforeBattle();
		if (basicBuffConfigListBeforeBattle != null && basicBuffConfigListBeforeBattle.Count > 0)
		{
			return FindBuffConfigsFirstId(basicBuffConfigListBeforeBattle);
		}
		RiskHarvestBuffGroup[] superBuffConfigsAfterSort = GetSuperBuffConfigsAfterSort();
		return FindBuffConfigsFirstId(superBuffConfigsAfterSort);
	}

	public RiskHarvestBuffGroup[] GetBasicBuffConfigsAfterSort()
	{
		List<RiskHarvestBuffGroup> list = ((CurrentBuffViewUsage == EMowingBuffViewUsage.InBattle) ? GetBasicBuffConfigListInBattle() : GetBasicBuffConfigListBeforeBattle());
		list.Sort(HandleCompareBuff);
		return list.ToArray();
	}

	public RiskHarvestBuffGroup[] GetSuperBuffConfigsAfterSort()
	{
		List<RiskHarvestBuffGroup> list = ((CurrentBuffViewUsage == EMowingBuffViewUsage.InBattle) ? GetSuperBuffConfigListInBattle() : GetSuperBuffConfigListBeforeBattle());
		list.Sort(HandleCompareBuff);
		return list.ToArray();
	}

	private int HandleCompareBuff(RiskHarvestBuffGroup a, RiskHarvestBuffGroup b)
	{
		if (a.BuffType == b.BuffType)
		{
			return a.Id - b.Id;
		}
		return b.BuffType - a.BuffType;
	}

	private int FindBuffConfigsFirstId(IReadOnlyList<RiskHarvestBuffGroup> configList)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (configList.Count == 0)
		{
			return 0;
		}
		RiskHarvestBuffGroup val = configList[0];
		foreach (RiskHarvestBuffGroup config in configList)
		{
			RiskHarvestBuffGroup current = config;
			if (current.BuffType > val.BuffType)
			{
				val = current;
			}
			else if (current.BuffType == val.BuffType && current.Id < val.Id)
			{
				val = current;
			}
		}
		return val.Id;
	}

	public static MowingRiskModel GetOrCreateInstance()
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
		_Instance = new MowingRiskModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MowingRiskModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
