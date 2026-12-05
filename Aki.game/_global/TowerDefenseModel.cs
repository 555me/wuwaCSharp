using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.TowerDefence;
using CSharpScript.Module.InstanceDungeon;

[Model(0)]
public class TowerDefenseModel : ModelBase
{
	public int CurrentSelfPhantomIdInUiTemp;

	public TowerDefenceEndNotify? DelayedEndNotify;

	private bool? IsEnterInActivityClickedCache;

	public bool IsPhantomViewOpened;

	public bool IsNeedShowMainView;

	public bool IsUiFlowOpen;

	public ParsedTowerDefenseMsg PhantomMessageCache = new ParsedTowerDefenseMsg();

	public List<ITowerDefensePhantomDataOwner> PhantomOwnerDataList = new List<ITowerDefensePhantomDataOwner>();

	public TowerDefenseRankGlobalData RankData = new TowerDefenseRankGlobalData();

	public Dictionary<int, int> RoleCfgId2PhantomIdMapCache = new Dictionary<int, int>();

	public long? SelfReviveTargetTimestampForUi;

	public Dictionary<int, Dictionary<int, TimerHandle>> TimerCacheInBattle = new Dictionary<int, Dictionary<int, TimerHandle>>();

	private static TowerDefenseModel? _Instance;

	public bool IsEnterInActivityClicked
	{
		get
		{
			if (!IsEnterInActivityClickedCache.HasValue)
			{
				bool? flag = LocalStorage.GetPlayer(ELocalStoragePlayerKey.TowerDefenseEntered, defaultValue: false);
				if (!flag.HasValue)
				{
					LocalStorage.SetPlayer(ELocalStoragePlayerKey.TowerDefenseEntered, value: false);
					flag = false;
				}
				IsEnterInActivityClickedCache = flag.Value;
			}
			return IsEnterInActivityClickedCache.Value;
		}
		set
		{
			if (IsEnterInActivityClickedCache != value)
			{
				IsEnterInActivityClickedCache = value;
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.TowerDefenseEntered, value);
			}
		}
	}

	public Dictionary<int, ITowerDefensePhantomConfig> PhantomConfigCache { get; } = new Dictionary<int, ITowerDefensePhantomConfig>();

	public List<ITowerDefensePhantomConfig> SortedPhantomConfigCache { get; } = new List<ITowerDefensePhantomConfig>();

	public static TowerDefenseModel Instance => _Instance;

	public int GetCurrentPhantomIdInBattle()
	{
		SceneTeamItem currentSceneTeamItem = TowerDefenseController.Instance.GetCurrentSceneTeamItem();
		int playerId = currentSceneTeamItem.GetPlayerId();
		int getConfigId = currentSceneTeamItem.GetConfigId;
		ITowerDefensePhantomDataOwner ownerData = GetOwnerData(playerId, getConfigId);
		if (ownerData == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PlayerID", playerId);
			buffer[1] = ("RoleCfgID", getConfigId);
			buffer[2] = ("Owner Data", ownerData);
			instance.Error((ELogModule)172, (ELogAuthor)65, "塔防战斗中获取声骸ID失败：未获取OwnerData", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		if (ownerData.PhantomId <= 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("PlayerID", playerId);
			buffer2[1] = ("RoleCfgID", getConfigId);
			buffer2[2] = ("Owner Data", ownerData);
			instance2.Error((ELogModule)172, (ELogAuthor)65, "塔防战斗中获取声骸ID失败：未赋值声骸", (ReadOnlySpan<(string, object)>)buffer2);
		}
		return ownerData.PhantomId;
	}

	private List<ITowerDefensePhantomConfigSkillData> GetCurrentPhantomSkillCfgCore(int phantomId)
	{
		if (!PhantomConfigCache.TryGetValue(phantomId, out ITowerDefensePhantomConfig value))
		{
			Log.Instance.Error((ELogModule)172, (ELogAuthor)65, "未能获得塔防声骸技能配置", new ReadOnlySpan<(string, object)>(("TowerDefensePhantomId", (object)phantomId)));
			return new List<ITowerDefensePhantomConfigSkillData>();
		}
		return value.SkillDataList;
	}

	public List<ITowerDefensePhantomConfigSkillData> GetCurrentPhantomSkillCfgListInBattle()
	{
		int currentPhantomIdInBattle = GetCurrentPhantomIdInBattle();
		return GetCurrentPhantomSkillCfgCore(currentPhantomIdInBattle);
	}

	public List<string>? GetCurrentPhantomSkillDescriptionArgsInBattle()
	{
		int currentPhantomIdInBattle = GetCurrentPhantomIdInBattle();
		string[] phantomSkillDescriptionArgsByPhantomId = TowerDefenseController.Instance.GetPhantomSkillDescriptionArgsByPhantomId(currentPhantomIdInBattle);
		if (phantomSkillDescriptionArgsByPhantomId != null)
		{
			return new List<string>(phantomSkillDescriptionArgsByPhantomId);
		}
		return null;
	}

	public int GetCurrentPhantomLevelInBattle()
	{
		int currentPhantomIdInBattle = GetCurrentPhantomIdInBattle();
		if (PhantomMessageCache.OwnPhantomInBattleDataCache.TryGetValue(currentPhantomIdInBattle, out TowerDefencePhantomInfo value))
		{
			return value.Level;
		}
		return 1;
	}

	public ITowerDefensePhantomExp GetCurrentPhantomExpPairInBattle()
	{
		int currentPhantomIdInBattle = GetCurrentPhantomIdInBattle();
		Dictionary<int, TowerDefencePhantomInfo> ownPhantomInBattleDataCache = PhantomMessageCache.OwnPhantomInBattleDataCache;
		ITowerDefensePhantomExp towerDefensePhantomExp = new TowerDefensePhantomExp
		{
			Exp = 0.0,
			Threshold = 0.0
		};
		if (ownPhantomInBattleDataCache.TryGetValue(currentPhantomIdInBattle, out TowerDefencePhantomInfo value))
		{
			if (!PhantomConfigCache.TryGetValue(value.Id, out ITowerDefensePhantomConfig value2))
			{
				Log.Instance.Error((ELogModule)172, (ELogAuthor)65, "战斗中声骸ID，协议与配置不匹配，以协议ID找不到配置数据", new ReadOnlySpan<(string, object)>(("协议声骸ID", (object)value.Id)));
				return towerDefensePhantomExp;
			}
			int level = value.Level;
			double num = 0.0;
			if (level >= 1 && value2.MaxLevel > 1)
			{
				num = ((value2.MaxLevel == value.Level) ? value2.SkillDataList[level - 2].ExpThreshold : value2.SkillDataList[level - 1].ExpThreshold).GetValueOrDefault();
			}
			towerDefensePhantomExp.Exp = ((value2.MaxLevel == value.Level) ? num : ((double)value.Exp));
			towerDefensePhantomExp.Threshold = num;
		}
		else
		{
			if (!PhantomConfigCache.TryGetValue(currentPhantomIdInBattle, out ITowerDefensePhantomConfig value3))
			{
				return towerDefensePhantomExp;
			}
			towerDefensePhantomExp.Exp = 0.0;
			towerDefensePhantomExp.Threshold = value3.SkillDataList[0].ExpThreshold.GetValueOrDefault();
		}
		return towerDefensePhantomExp;
	}

	public string GetCurrentPhantomNameTextId()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerDefencePhantomById.GetConfig(GetCurrentPhantomIdInBattle(), true);
		if (config.HasValue)
		{
			TowerDefencePhantom value = config.Value;
			return value.PhantomName;
		}
		return "";
	}

	public List<ITowerDefensePhantomConfigSkillData> GetCurrentPhantomSkillCfgTemp()
	{
		return GetCurrentPhantomSkillCfgCore(CurrentSelfPhantomIdInUiTemp);
	}

	public ParsedTowerDefenseMsg GetOrCreateParsedTowerDefenseMsg()
	{
		if (PhantomMessageCache == null)
		{
			PhantomMessageCache = new ParsedTowerDefenseMsg();
		}
		return PhantomMessageCache;
	}

	public List<int>? GetProtocolPhantomIdList(List<int> roleCfgIdList)
	{
		if (TowerDefenseController.Instance.CheckInUiFlow() || TowerDefenseController.Instance.CheckInInstanceDungeon())
		{
			List<int> list = new List<int>();
			int value = PlayerInfoModel.Instance.GetId().Value;
			{
				foreach (int roleCfgId in roleCfgIdList)
				{
					ITowerDefensePhantomDataOwner ownerData = GetOwnerData(value, roleCfgId);
					list.Add(ownerData.PhantomId);
				}
				return list;
			}
		}
		return null;
	}

	public (int rewardedCount, int totalCount) GetPreviewRewardCount()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		IReadOnlyList<TowerDefenceReward> configList = ConfigTowerDefenceRewardAll.GetConfigList(true);
		if (configList == null)
		{
			return (rewardedCount: num, totalCount: num2);
		}
		foreach (TowerDefenceReward item in configList)
		{
			TowerDefenceReward current = item;
			if (current.ActivityId == PhantomMessageCache.Id)
			{
				if (PhantomMessageCache.GetScoreRewardStateById(current.Id) == EActivityRewardState.Claimed)
				{
					num++;
				}
				num2++;
			}
		}
		foreach (ITowerDefenseParsedStageMessage item2 in PhantomMessageCache.StageListCache)
		{
			if (PhantomMessageCache.GetPassRewardStateById(item2.Id) == EActivityRewardState.Claimed)
			{
				num++;
			}
			num2++;
		}
		return (rewardedCount: num, totalCount: num2);
	}

	public IActivityRewardViewData GetPreviewRewardData()
	{
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TowerDefenceReward> configList = ConfigTowerDefenceRewardAll.GetConfigList(true);
		List<IActivityRewardData> list = new List<IActivityRewardData>();
		DropPackage value;
		if (configList != null)
		{
			foreach (TowerDefenceReward item3 in configList)
			{
				TowerDefenceReward current = item3;
				if (current.ActivityId != PhantomMessageCache.Id)
				{
					continue;
				}
				List<TItem> list2 = new List<TItem>();
				value = ConfigDropPackageById.GetConfig(current.RewardId, true).Value;
				foreach (KeyValuePair<int, int> item4 in value.DropPreview())
				{
					list2.Add(new TItem(new InventoryDefine.GetItemData(item4.Key, 0), item4.Value));
				}
				EActivityRewardState scoreRewardStateById = PhantomMessageCache.GetScoreRewardStateById(current.Id);
				ActivityRewardData activityRewardData = new ActivityRewardData();
				activityRewardData.Id = current.Id;
				activityRewardData.NameText = "";
				activityRewardData.NameTextId = "ConditionGroup_12100402_HintText";
				activityRewardData.NameTextArgs = new string[1] { current.Score.ToString() };
				activityRewardData.RewardList = list2.ToArray();
				activityRewardData.RewardState = scoreRewardStateById;
				activityRewardData.RewardButtonText = GetPreviewButtonTextByState(scoreRewardStateById);
				activityRewardData.RewardButtonRedDot = scoreRewardStateById == EActivityRewardState.Enable;
				activityRewardData.ProgressText = BuildScoreProgressText(current.Score);
				activityRewardData.ClickFunction = () =>
				{
					TowerDefenseController.Instance.RequestScoreReward(CollectClaimableScoreRewardIds());
				};
				ActivityRewardData item = activityRewardData;
				list.Add(item);
			}
		}
		list.Sort(SortRewardHandler);
		List<IActivityRewardData> list3 = new List<IActivityRewardData>();
		List<IActivityRewardData> list4 = new List<IActivityRewardData>();
		foreach (ITowerDefenseParsedStageMessage item5 in PhantomMessageCache.StageListCache)
		{
			List<TItem> list5 = new List<TItem>();
			Nullable towerDefenseInstanceCfg = ConfigTowerDefenceInstanceById.GetConfig(item5.Id, true);
			TowerDefenceInstance value2 = towerDefenseInstanceCfg.Value;
			int instanceId = value2.InstanceId;
			InstanceDungeon value3 = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value3.MapName, (string)null);
			value2 = towerDefenseInstanceCfg.Value;
			value = ConfigDropPackageById.GetConfig(value2.RewardId, true).Value;
			foreach (KeyValuePair<int, int> item6 in value.DropPreview())
			{
				list5.Add(new TItem(new InventoryDefine.GetItemData(item6.Key, 0), item6.Value));
			}
			EActivityRewardState passRewardStateById = PhantomMessageCache.GetPassRewardStateById(item5.Id);
			value2 = towerDefenseInstanceCfg.Value;
			string nameTextId = (value2.IsDifficult ? "TowerDefenceclear" : "ConditionGroup_12100401_HintText");
			value2 = towerDefenseInstanceCfg.Value;
			List<string> list6;
			if (!value2.IsDifficult)
			{
				list6 = new List<string> { localTextNew };
				List<string> list7 = list6;
				value2 = towerDefenseInstanceCfg.Value;
				list7.Add(value2.RewardScore.ToString());
			}
			else
			{
				list6 = new List<string> { localTextNew };
			}
			List<string> list8 = list6;
			ActivityRewardData activityRewardData2 = new ActivityRewardData();
			value2 = towerDefenseInstanceCfg.Value;
			activityRewardData2.Id = value2.Id;
			activityRewardData2.NameText = "";
			activityRewardData2.NameTextId = nameTextId;
			activityRewardData2.NameTextArgs = list8.ToArray();
			activityRewardData2.RewardList = list5.ToArray();
			activityRewardData2.RewardState = passRewardStateById;
			activityRewardData2.RewardButtonText = GetPreviewButtonTextByState(passRewardStateById);
			activityRewardData2.RewardButtonRedDot = passRewardStateById == EActivityRewardState.Enable;
			value2 = towerDefenseInstanceCfg.Value;
			object progressText;
			if (!value2.IsDifficult)
			{
				value2 = towerDefenseInstanceCfg.Value;
				progressText = BuildScoreProgressText(value2.RewardScore, item5.Record);
			}
			else
			{
				progressText = null;
			}
			activityRewardData2.ProgressText = (string?)progressText;
			activityRewardData2.ClickFunction = () =>
			{
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				TowerDefenseController instance = TowerDefenseController.Instance;
				TowerDefenseModel towerDefenseModel = this;
				TowerDefenceInstance value4 = towerDefenseInstanceCfg.Value;
				instance.RequestInstanceReward(towerDefenseModel.CollectClaimableInstanceRewardIds(value4.IsDifficult));
			};
			ActivityRewardData item2 = activityRewardData2;
			value2 = towerDefenseInstanceCfg.Value;
			if (value2.IsDifficult)
			{
				list4.Add(item2);
			}
			else
			{
				list3.Add(item2);
			}
		}
		list3.Sort(SortRewardHandler);
		list4.Sort(SortRewardHandler);
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew("TowerDefenceFullPoint", (string)null);
		string tabTips = ((localTextNew2 != null) ? StringUtils.Format(localTextNew2, new string[1] { PhantomMessageCache.TotalScore.ToString() }) : "");
		List<IActivityRewardDataPage> list9 = new List<IActivityRewardDataPage>();
		if (list3.Count > 0)
		{
			list9.Add(new ActivityRewardDataPage
			{
				TabName = ConfigMultiTextLang.GetLocalTextNew("TowerDefenceLevelRewardText", (string)null),
				TabTips = tabTips,
				DataList = list3
			});
		}
		if (list.Count > 0)
		{
			list9.Add(new ActivityRewardDataPage
			{
				TabName = ConfigMultiTextLang.GetLocalTextNew("TowerDefenceScoreRewardText", (string)null),
				TabTips = tabTips,
				DataList = list
			});
		}
		if (list4.Count > 0)
		{
			list9.Add(new ActivityRewardDataPage
			{
				TabName = ConfigMultiTextLang.GetLocalTextNew("PrefabTextItem_1347286118_Text", (string)null),
				TabTips = tabTips,
				DataList = list4
			});
		}
		return new ActivityRewardViewData
		{
			DataPageList = list9,
			Source = EActivityRewardSource.TowerDefence
		};
	}

	private List<int> CollectClaimableScoreRewardIds()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		IReadOnlyList<TowerDefenceReward> configList = ConfigTowerDefenceRewardAll.GetConfigList(true);
		if (configList != null)
		{
			foreach (TowerDefenceReward item in configList)
			{
				TowerDefenceReward current = item;
				if (current.ActivityId == PhantomMessageCache.Id && PhantomMessageCache.GetScoreRewardStateById(current.Id) == EActivityRewardState.Enable)
				{
					list.Add(current.Id);
				}
			}
		}
		return list;
	}

	private List<int> CollectClaimableInstanceRewardIds(bool isDifficult)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (ITowerDefenseParsedStageMessage item in PhantomMessageCache.StageListCache)
		{
			Nullable config = ConfigTowerDefenceInstanceById.GetConfig(item.Id, true);
			if (config.HasValue)
			{
				TowerDefenceInstance value = config.Value;
				if (value.IsDifficult == isDifficult && PhantomMessageCache.GetPassRewardStateById(item.Id) == EActivityRewardState.Enable)
				{
					list.Add(item.Id);
				}
			}
		}
		return list;
	}

	private string BuildScoreProgressText(int requiredScore, int current = -1)
	{
		int value = Math.Min((current < 0) ? PhantomMessageCache.TotalScore : current, requiredScore);
		return $"{value}/{requiredScore}";
	}

	private int SortRewardHandler(IActivityRewardData a, IActivityRewardData b)
	{
		if (a.RewardState == b.RewardState)
		{
			return a.Id.Value - b.Id.Value;
		}
		if (a.RewardState == EActivityRewardState.Enable)
		{
			return -1;
		}
		if (b.RewardState == EActivityRewardState.Enable)
		{
			return 1;
		}
		if (a.RewardState == EActivityRewardState.Disabled)
		{
			return -1;
		}
		if (b.RewardState == EActivityRewardState.Disabled)
		{
			return 1;
		}
		return 0;
	}

	private string GetPreviewButtonTextByState(EActivityRewardState state)
	{
		return state switch
		{
			EActivityRewardState.Claimed => ConfigMultiTextLang.GetLocalTextNew("TowerDefence_Getbt1", (string)null) ?? "", 
			EActivityRewardState.Enable => ConfigMultiTextLang.GetLocalTextNew("TowerDefence_Getbt1", (string)null) ?? "", 
			EActivityRewardState.Disabled => ConfigMultiTextLang.GetLocalTextNew("TowerDefence_Getbt3", (string)null) ?? "", 
			_ => "", 
		};
	}

	public void ResetCurrentPhantomIdInUiTempToFirstAvailable()
	{
		foreach (ITowerDefensePhantomConfig item in SortedPhantomConfigCache)
		{
			if (item.ActivityId != PhantomMessageCache.Id)
			{
				continue;
			}
			bool flag = false;
			foreach (ITowerDefensePhantomDataOwner phantomOwnerData in PhantomOwnerDataList)
			{
				if (phantomOwnerData.PhantomId == item.Id)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				CurrentSelfPhantomIdInUiTemp = item.Id;
				return;
			}
		}
		CurrentSelfPhantomIdInUiTemp = 0;
	}

	public void ResetPhantomOwnerDataList()
	{
		PhantomOwnerDataList.Clear();
		for (int i = 0; i < 3; i++)
		{
			PhantomOwnerDataList.Add(new TowerDefensePhantomDataOwner
			{
				PlayerId = PlayerInfoModel.Instance.GetId().GetValueOrDefault(),
				IsSelf = true,
				RoleCfgId = 0,
				RoleSkinId = 0,
				PhantomId = 0
			});
		}
	}

	public void ResetPhantomOwnerDataByIndex(int index)
	{
		PhantomOwnerDataList[index].PlayerId = PlayerInfoModel.Instance.GetId().Value;
		PhantomOwnerDataList[index].IsSelf = true;
		PhantomOwnerDataList[index].RoleCfgId = 0;
		PhantomOwnerDataList[index].RoleSkinId = 0;
		PhantomOwnerDataList[index].PhantomId = 0;
	}

	public void ResetAllCache()
	{
		CurrentSelfPhantomIdInUiTemp = 0;
		for (int i = 0; i < PhantomOwnerDataList.Count; i++)
		{
			ResetPhantomOwnerDataByIndex(i);
		}
		RoleCfgId2PhantomIdMapCache.Clear();
	}

	public void ResetPhantomOwnerDataByConfigId(int configId)
	{
		for (int i = 0; i < PhantomOwnerDataList.Count; i++)
		{
			ITowerDefensePhantomDataOwner towerDefensePhantomDataOwner = PhantomOwnerDataList[i];
			if (towerDefensePhantomDataOwner.IsSelf && towerDefensePhantomDataOwner.RoleCfgId == configId)
			{
				ResetPhantomOwnerDataByIndex(i);
				break;
			}
		}
		RoleCfgId2PhantomIdMapCache.Remove(configId);
	}

	public void ResetTimerCacheInBattle()
	{
		foreach (KeyValuePair<int, Dictionary<int, TimerHandle>> item in TimerCacheInBattle)
		{
			foreach (KeyValuePair<int, TimerHandle> item2 in item.Value)
			{
				item2.Value.Remove();
			}
			item.Value.Clear();
		}
		TimerCacheInBattle.Clear();
	}

	public void TryAddTimerInBattle(TimerHandle? handle, int playerId, int roleId)
	{
		if (handle != null)
		{
			if (!TimerCacheInBattle.ContainsKey(playerId))
			{
				TimerCacheInBattle[playerId] = new Dictionary<int, TimerHandle>();
			}
			Dictionary<int, TimerHandle> dictionary = TimerCacheInBattle[playerId];
			if (dictionary.ContainsKey(roleId))
			{
				dictionary[roleId].Remove();
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("playerId", playerId);
				buffer[1] = ("roleId", roleId);
				instance.Error((ELogModule)172, (ELogAuthor)65, "同一玩家的同一角色已经有timer用于复活倒计时，其将被停止，用新timer取代", (ReadOnlySpan<(string, object)>)buffer);
			}
			dictionary[roleId] = handle;
		}
	}

	public void TryRemoveTimerInBattle(int playerId, int? roleId = null)
	{
		if (!TimerCacheInBattle.TryGetValue(playerId, out Dictionary<int, TimerHandle> value))
		{
			return;
		}
		TimerHandle value2;
		if (!roleId.HasValue)
		{
			foreach (KeyValuePair<int, TimerHandle> item in value)
			{
				item.Value.Remove();
			}
			TimerCacheInBattle.Remove(playerId);
		}
		else if (value.TryGetValue(roleId.Value, out value2))
		{
			value2.Remove();
			value.Remove(roleId.Value);
			if (value.Count == 0)
			{
				TimerCacheInBattle.Remove(playerId);
			}
		}
	}

	public bool CheckHasReward()
	{
		if (!CheckHasPassReward())
		{
			return CheckHasScoreReward();
		}
		return true;
	}

	public bool CheckHasScoreReward()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TowerDefenceReward> configList = ConfigTowerDefenceRewardAll.GetConfigList(true);
		ParsedTowerDefenseMsg phantomMessageCache = PhantomMessageCache;
		foreach (TowerDefenceReward item in configList)
		{
			TowerDefenceReward current = item;
			if (current.ActivityId == PhantomMessageCache.Id && phantomMessageCache.TotalScore >= current.Score && !phantomMessageCache.ScoreRewardCache.ContainsKey(current.Id))
			{
				return true;
			}
		}
		return false;
	}

	public int GetMaxScoreRewardThreshold()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TowerDefenceReward> configList = ConfigTowerDefenceRewardAll.GetConfigList(true);
		if (configList == null)
		{
			return 0;
		}
		int num = 0;
		foreach (TowerDefenceReward item in configList)
		{
			TowerDefenceReward current = item;
			if (current.ActivityId == PhantomMessageCache.Id && current.Score > num)
			{
				num = current.Score;
			}
		}
		return num;
	}

	public bool CheckHasPassReward()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		foreach (ITowerDefenseParsedStageMessage item in PhantomMessageCache.StageListCache)
		{
			Nullable config = ConfigTowerDefenceInstanceById.GetConfig(item.Id, true);
			if (!config.HasValue)
			{
				return false;
			}
			TowerDefenceInstance value = config.Value;
			if (value.IsDifficult)
			{
				if (item.Passed && !item.Rewarded)
				{
					return true;
				}
			}
			else if (item.RecordOverThreshold && !item.Rewarded)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckHasNewStage()
	{
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		foreach (ITowerDefenseParsedStageMessage item in PhantomMessageCache.StageListCache)
		{
			if ((double)item.UnlockTime < serverTimeStamp && !item.Passed)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckLevelHasClickByInstanceId(int instanceId)
	{
		Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.TowerDefenseNewLevel);
		if (player == null)
		{
			player = new Dictionary<int, bool>();
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.TowerDefenseNewLevel, player);
			return false;
		}
		if (!player.TryGetValue(instanceId, out var value))
		{
			return false;
		}
		return value;
	}

	public bool CheckTowerDefenseInstanceHasRedDot(int instanceId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerDefenceInstanceByInstanceId.GetConfig(instanceId, true);
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			TowerDefenceInstance valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.Id;
		}
		int num2 = num;
		if (num2 <= 0 || !TowerDefenseController.Instance.CheckStageUnlockById(num2))
		{
			return false;
		}
		if (CheckLevelHasClickByInstanceId(instanceId))
		{
			return false;
		}
		return true;
	}

	public void SetLevelHasClickByInstanceId(int instanceId)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		List<ITowerDefenseParsedStageMessage> stageListCache = PhantomMessageCache.StageListCache;
		bool flag = false;
		foreach (ITowerDefenseParsedStageMessage item in stageListCache)
		{
			Nullable config = ConfigTowerDefenceInstanceById.GetConfig(item.Id, true);
			int num;
			if (!config.HasValue)
			{
				num = 0;
			}
			else
			{
				TowerDefenceInstance valueOrDefault = config.GetValueOrDefault();
				num = valueOrDefault.InstanceId;
			}
			int num2 = num;
			if (num2 != 0 && num2 == instanceId)
			{
				if (!InstanceDungeonEntranceModel.Instance.CheckInstanceUnlock(instanceId))
				{
					return;
				}
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.TowerDefenseNewLevel);
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, bool>();
			}
			dictionary[instanceId] = true;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.TowerDefenseNewLevel, dictionary);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, PhantomMessageCache.Id);
			EventSystem.Instance.Emit(EEventName.OnChallengeInstanceRedDot, instanceId);
		}
	}

	public bool HasNotClickNewLevel()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (!PhantomMessageCache.GetPreGuideQuestFinishState())
		{
			return false;
		}
		foreach (ITowerDefenseParsedStageMessage item in PhantomMessageCache.StageListCache)
		{
			Nullable config = ConfigTowerDefenceInstanceById.GetConfig(item.Id, true);
			int num;
			if (!config.HasValue)
			{
				num = 0;
			}
			else
			{
				TowerDefenceInstance valueOrDefault = config.GetValueOrDefault();
				num = valueOrDefault.InstanceId;
			}
			int num2 = num;
			if (num2 != 0 && CheckTowerDefenseInstanceHasRedDot(num2))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckPhantomAvailableInActivityByActivityId(int id)
	{
		return id == PhantomMessageCache.Id;
	}

	public bool CheckCurrentActivityShowDifferent()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentActivityConfig = GetCurrentActivityConfig();
		if (!currentActivityConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)172, (ELogAuthor)10, "塔防活动配置数据为空", new ReadOnlySpan<(string, object)>(("ActivityId", (object)PhantomMessageCache.Id)));
			return false;
		}
		TowerDefenseConfig value = currentActivityConfig.Value;
		return value.ShowDifferent;
	}

	public bool CheckPhantomIsOccupied(int id)
	{
		return false;
	}

	public ITowerDefensePhantomDataOwner? GetOwnerData(int playerId, int roleCfgId)
	{
		foreach (ITowerDefensePhantomDataOwner phantomOwnerData in PhantomOwnerDataList)
		{
			if (phantomOwnerData.PlayerId == playerId && phantomOwnerData.RoleCfgId == roleCfgId)
			{
				return phantomOwnerData;
			}
		}
		return null;
	}

	public List<ITowerDefensePhantomDataOwner> GetOwnerDataListByPlayerId(int playerId)
	{
		List<ITowerDefensePhantomDataOwner> list = new List<ITowerDefensePhantomDataOwner>();
		foreach (ITowerDefensePhantomDataOwner phantomOwnerData in PhantomOwnerDataList)
		{
			if (phantomOwnerData.PlayerId == playerId)
			{
				list.Add(phantomOwnerData);
			}
		}
		return list;
	}

	public bool CheckHasSurvivalPhantom()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		int value = PlayerInfoModel.Instance.GetId().Value;
		foreach (ITowerDefensePhantomDataOwner phantomOwnerData in PhantomOwnerDataList)
		{
			if (value != phantomOwnerData.PlayerId || phantomOwnerData.PhantomId <= 0)
			{
				continue;
			}
			Nullable config = ConfigTowerDefencePhantomById.GetConfig(phantomOwnerData.PhantomId, true);
			if (config.HasValue)
			{
				TowerDefencePhantom value2 = config.Value;
				if (value2.IsSurvivalType)
				{
					return true;
				}
			}
		}
		return false;
	}

	public Nullable GetCurrentActivityConfig()
	{
		Nullable towerDefenseConfigByActivityId = InstanceDungeonConfig.Instance.GetTowerDefenseConfigByActivityId(PhantomMessageCache.Id);
		if (!towerDefenseConfigByActivityId.HasValue)
		{
			Log.Instance.Error((ELogModule)172, (ELogAuthor)10, "塔防活动配置数据为空", new ReadOnlySpan<(string, object)>(("ActivityId", (object)PhantomMessageCache.Id)));
			return null;
		}
		return towerDefenseConfigByActivityId;
	}

	public Dictionary<int, int>? GetSortedByTitleEntranceInstanceIdList()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		List<int> entranceInstanceIdList = InstanceDungeonEntranceModel.Instance.EntranceInstanceIdList;
		if (entranceInstanceIdList == null)
		{
			return null;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item in entranceInstanceIdList)
		{
			Nullable towerDefenseInstanceByInstance = InstanceDungeonConfig.Instance.GetTowerDefenseInstanceByInstance(item);
			TowerDefenceInstance value = towerDefenseInstanceByInstance.Value;
			dictionary[item] = value.GroupId;
		}
		return dictionary;
	}

	public bool GetInstanceUnlockState(int preConfigId, int configId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(configId);
		ParsedTowerDefenseMsg phantomMessageCache = PhantomMessageCache;
		TowerDefenceInstance value = towerDefenseConfigById.Value;
		if (!phantomMessageCache.IsStageUnLocked(value.InstanceId))
		{
			return false;
		}
		if (preConfigId != 0)
		{
			Nullable towerDefenseConfigById2 = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(preConfigId);
			ParsedTowerDefenseMsg phantomMessageCache2 = Instance.PhantomMessageCache;
			value = towerDefenseConfigById2.Value;
			if (!phantomMessageCache2.IsPassedInstance(value.InstanceId))
			{
				return false;
			}
		}
		return true;
	}

	protected override bool OnInit()
	{
		ParseTowerDefensePhantomCfg();
		ResetCurrentPhantomIdInUiTempToFirstAvailable();
		ResetPhantomOwnerDataList();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		PhantomMessageCache.OwnPhantomInBattleDataCache.Clear();
		return true;
	}

	private void ParseTowerDefensePhantomCfg()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TowerDefencePhantom> configList = ConfigTowerDefencePhantomAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		foreach (TowerDefencePhantom item2 in configList)
		{
			TowerDefencePhantom current = item2;
			List<ITowerDefensePhantomConfigSkillData> list = new List<ITowerDefensePhantomConfigSkillData>();
			IReadOnlyList<TowerDefencePhantomLevel> configList2 = ConfigTowerDefencePhantomLevelByGroupId.GetConfigList(current.SkillGroup, true);
			if (configList2 == null)
			{
				continue;
			}
			foreach (TowerDefencePhantomLevel item3 in configList2)
			{
				TowerDefencePhantomLevel current2 = item3;
				ITowerDefensePhantomConfigSkillData item = new TowerDefensePhantomConfigSkillData
				{
					Name = current2.Title,
					Description = current2.Description,
					UnlockDescription = current2.UnlockDescription,
					ExpThreshold = current2.ExpLevel,
					PhantomSkill = current2.PhantomSkill
				};
				list.Add(item);
			}
			ITowerDefensePhantomConfig towerDefensePhantomConfig = new TowerDefensePhantomConfig
			{
				Id = current.Id,
				PhantomItemId = current.PhantomItemId,
				ActivityId = current.ActivityId,
				PhantomNameTextId = current.PhantomName,
				PhantomTypeTextId = current.TypeTextId,
				TypeIconPath = (UiResourceConfig.Instance.GetResourcePath(current.TypeIcon) ?? ""),
				MarkResourceId = current.MarkHex,
				SkillDataList = list,
				MaxLevel = list.Count
			};
			PhantomConfigCache[current.Id] = towerDefensePhantomConfig;
			SortedPhantomConfigCache.Add(towerDefensePhantomConfig);
		}
		SortedPhantomConfigCache.Sort(SortCache);
	}

	private int SortCache(ITowerDefensePhantomConfig a, ITowerDefensePhantomConfig b)
	{
		return a.Id.CompareTo(b.Id);
	}

	public static TowerDefenseModel GetOrCreateInstance()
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
		_Instance = new TowerDefenseModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TowerDefenseModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
