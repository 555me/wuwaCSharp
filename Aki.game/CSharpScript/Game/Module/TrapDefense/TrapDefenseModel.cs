using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.KeySetting;
using CSharpScript.Game.Module.TowerDefenseEvent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.TrapDefense;

[Model(0)]
public class TrapDefenseModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestBdBuffSelect_003Ed__69 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int id;

		public TrapDefenseModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseModel trapDefenseModel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = TrapDefenseController.Instance.RequestBdBuffSelect(id).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestBdBuffSelect_003Ed__69>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult() && trapDefenseModel.RougeModeData.BdBuffDataMap.TryGetValue(id, out TrapDefenseBdBuffData value))
				{
					value.ActiveAddBuff();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public TrapDefenseLevelModeData LevelModeData;

	public TrapDefenseRougeModeData RougeModeData;

	public TrapDefenseRewardData RewardData;

	public TrapDefenseTalentTreeData TalentTreeData;

	public readonly Dictionary<int, TrapDefenseLevelData> LevelDataFromInstIdMap = new Dictionary<int, TrapDefenseLevelData>();

	public readonly Dictionary<int, TrapDefenseLevelData> LevelDataFromIdMap = new Dictionary<int, TrapDefenseLevelData>();

	public Dictionary<EUiViewName, Func<EUiViewName, object, bool>> CheckCanOpenViewMap = new Dictionary<EUiViewName, Func<EUiViewName, object, bool>>();

	public TrapDefenseBdSumViewModel ViewModelBdSum;

	public TrapDefenseBdQualityViewModel ViewModelBdQuality;

	public TrapDefenseBdBuffSelectViewModel ViewModeBdBuffSelect;

	public TrapDefenseRewardViewModel ViewModelReward;

	public TrapDefenseMonsterViewModel ViewModelMonster;

	public TrapDefenseTalentTreeViewModel ViewModelTalentTree;

	public TrapDefenseFixedRewardViewModel ViewModelFixedReward;

	public TrapDefenseMainLevelViewModel ViewModelMainLevel;

	public TrapDefenseRougeLevelViewModel ViewModelRougeLevel;

	public TrapDefenseShopViewModel ViewModelShop;

	public TrapDefenseBattleData BattleData;

	public TrapDefenseMapModel MapData;

	public TrapDefenseShopData ShopData;

	public TrapDefenseBattleInventoryData BattleInventoryData;

	public TrapDefenseBuildingDevelopViewModel ViewModelBuildingDevelop;

	public bool NeedOpenMainView;

	public bool IsSkipMachineFullCheck;

	private TrapDefenseSyncGainingGroupsNotify? ResponseCacheBdBuff;

	private static TrapDefenseModel? _Instance;

	public bool NeedOpenActivityMainView
	{
		get
		{
			bool needOpenMainView = NeedOpenMainView;
			NeedOpenMainView = false;
			return needOpenMainView;
		}
	}

	public static TrapDefenseModel Instance => _Instance;

	public TrapDefenseModel()
	{
		ViewModelBdSum = TrapDefenseBdSumViewModel.Create(this);
		ViewModelBdQuality = TrapDefenseBdQualityViewModel.Create(this);
		ViewModeBdBuffSelect = TrapDefenseBdBuffSelectViewModel.Create(this);
		ViewModelReward = TrapDefenseRewardViewModel.Create();
		ViewModelMonster = TrapDefenseMonsterViewModel.Create(this);
		ViewModelTalentTree = TrapDefenseTalentTreeViewModel.Create();
		ViewModelFixedReward = TrapDefenseFixedRewardViewModel.Create(this);
		ViewModelMainLevel = TrapDefenseMainLevelViewModel.Create(this);
		ViewModelRougeLevel = TrapDefenseRougeLevelViewModel.Create(this);
		ViewModelShop = TrapDefenseShopViewModel.Create();
		BattleData = TrapDefenseBattleData.Create();
		MapData = TrapDefenseMapModel.Create();
		ShopData = TrapDefenseShopData.Create();
		BattleInventoryData = TrapDefenseBattleInventoryData.Create();
		ViewModelBuildingDevelop = TrapDefenseBuildingDevelopViewModel.Create(this);
	}

	protected override bool OnInit()
	{
		AddOpenViewCheck(EUiViewName.TrapDefenseMainLevelView);
		AddOpenViewCheck(EUiViewName.TrapDefenseRougeLevelView, CheckCanOpenRougeMode);
		AddOpenViewCheck(EUiViewName.TrapDefenseFixedRewardView);
		AddOpenViewCheck(EUiViewName.TrapDefenseBdSumView);
		AddOpenViewCheck(EUiViewName.TrapDefenseBdQualityView);
		AddOpenViewCheck(EUiViewName.TrapDefenseBdBuffSelectView);
		AddOpenViewCheck(EUiViewName.TrapDefenseBdBuffGetView);
		AddOpenViewCheck(EUiViewName.TrapDefenseBdBuffStrengthenView);
		return true;
	}

	protected override bool OnClear()
	{
		foreach (KeyValuePair<EUiViewName, Func<EUiViewName, object, bool>> item in CheckCanOpenViewMap)
		{
			UiManager.Instance.RemoveOpenViewCheckFunction(item.Key, item.Value);
		}
		BattleData.Clear();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		BattleData.Clear();
		return true;
	}

	private void AddOpenViewCheck(EUiViewName name, Func<EUiViewName, object, bool>? checkFun = null)
	{
		Func<EUiViewName, object, bool> func = checkFun ?? new Func<EUiViewName, object, bool>(CheckCanOpen);
		UiManager.Instance.AddOpenViewCheckFunction(name, func, $"{name}.CheckCanOpen");
		CheckCanOpenViewMap[name] = func;
	}

	private bool CheckCanOpen(EUiViewName viewName, object _)
	{
		if (LevelModeData == null)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_2500068_Text");
			return false;
		}
		return true;
	}

	private bool CheckCanOpenRougeMode(EUiViewName viewName, object _)
	{
		if (!CheckCanOpen(viewName, _))
		{
			return false;
		}
		if (!RougeModeData.CanEnterRougeMode())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(ETrapDefenseTextKey.RougeModeNotOpen.ToString());
			return false;
		}
		return true;
	}

	public void InitData(int? id = null)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		int num = id ?? GetActivityId();
		TrapDefenseLevelModeData levelModeData = LevelModeData;
		if (levelModeData != null && levelModeData.ActivityId == num)
		{
			return;
		}
		LevelModeData = TrapDefenseLevelModeDataBase.Create<TrapDefenseLevelModeData>(num);
		RougeModeData = TrapDefenseLevelModeDataBase.Create<TrapDefenseRougeModeData>(num);
		RewardData = TrapDefenseRewardData.Create(num);
		TalentTreeData = TrapDefenseTalentTreeData.Create(num);
		LevelModeData.LevelDataList.Clear();
		RougeModeData.LevelDataList.Clear();
		LevelDataFromInstIdMap.Clear();
		LevelDataFromIdMap.Clear();
		foreach (TrapDefenseActivity item in TrapDefenseConfig.Instance.GetLevelListByActivityId(num))
		{
			TrapDefenseLevelData trapDefenseLevelData = AddLevelConfigToMode(item);
			LevelDataFromInstIdMap[trapDefenseLevelData.Config.InstId] = trapDefenseLevelData;
			LevelDataFromIdMap[trapDefenseLevelData.Config.Id] = trapDefenseLevelData;
		}
		LevelModeData.SortLevelDataList();
		RougeModeData.SortLevelDataList();
	}

	public void UpdateActivityData(TrapDefenseActivityInfo data)
	{
		foreach (TrapDefenseChallengeInfo challenge in data.Challenges)
		{
			if (LevelDataFromIdMap.TryGetValue(challenge.ChallengeId, out TrapDefenseLevelData value))
			{
				value.ProtoUpdateData(challenge);
			}
		}
		foreach (int unlockBd in data.UnlockBds)
		{
			if (RougeModeData.BdDataMap.TryGetValue(unlockBd, out TrapDefenseBdData value2))
			{
				value2?.SetUnlock(unlock: true);
			}
		}
		foreach (int unlockBdGroup in data.UnlockBdGroups)
		{
			if (RougeModeData.BdBuffDataMap.TryGetValue(unlockBdGroup, out TrapDefenseBdBuffData value3))
			{
				value3?.SetUnlock(unlock: true);
			}
		}
		ViewModelBuildingDevelop.InitDevelopInfo(data);
		ViewModelBuildingDevelop.SetRemainPoints(data.LeftLevelUpPoint);
		RewardData?.UpdateRewardsByServerData(new List<TrapDefenseRewardInfo>((IEnumerable<TrapDefenseRewardInfo>)data.Rewards).ToArray());
		RewardData.SetLimitTime(data.LimitBeginTime, data.LimitEndTime);
		RewardData.SpecialRewardData?.UpdateByServerData(data.SpecialRewards[0]);
		foreach (int unlockTechNode in data.UnlockTechNodes)
		{
			TrapDefenseTalentTreeData talentTreeData = TalentTreeData;
			if (talentTreeData != null && talentTreeData.NodeIdMap.TryGetValue(unlockTechNode, out TrapDefenseTalentTreeNodeData value4))
			{
				value4?.SetUnlock();
			}
		}
		TalentTreeData?.SetRemainPoints(data.LeftTechPoint);
		TalentTreeData?.SetMaxPoints(data.TotalTechPoint);
		TalentTreeData?.RefreshLineTypeMap();
		MapData.InitMapData();
		ShopData.TryUpdateData();
		TryUpdateBdBuffAllUpdateNotify();
		EventSystem.Instance.Emit(EEventName.TrapDefenseActivityDataUpdate);
	}

	private TrapDefenseLevelData AddLevelConfigToMode(TrapDefenseActivity levelConfig)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		switch ((ETrapDefenseLevelType)levelConfig.ModeType)
		{
		case ETrapDefenseLevelType.Mainline:
			return LevelModeData.AddLevelConfig(levelConfig);
		case ETrapDefenseLevelType.RougeNormal:
		case ETrapDefenseLevelType.RougeEndless:
			return RougeModeData.AddLevelConfig(levelConfig);
		default:
			return LevelModeData.AddLevelConfig(levelConfig);
		}
	}

	public ITrapDefenseMachineIdInfo DecomposeMachineId(int id)
	{
		int branch = id % 100;
		int level = (int)Math.Floor((double)id / 100.0) % 100;
		int dataType = (int)Math.Floor((double)id / 10000.0) % 100;
		int machineType = (int)Math.Floor((double)id / 1000000.0) % 100;
		return new ITrapDefenseMachineIdInfo
		{
			MachineType = (ETrapDefenseMachineType)machineType,
			DataType = dataType,
			Level = level,
			Branch = branch
		};
	}

	public int ComposeMachineId(ITrapDefenseMachineIdInfo info)
	{
		return (int)info.MachineType * 1000000 + info.DataType * 10000 + info.Level * 100 + info.Branch;
	}

	public int GetActivityId()
	{
		return (ActivityTrapDefenseController.Instance?.Data?.Id).GetValueOrDefault();
	}

	public TrapDefenseLevelData? GetCurInstToLevelData()
	{
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (!LevelDataFromInstIdMap.TryGetValue(instanceId, out TrapDefenseLevelData value))
		{
			return null;
		}
		return value;
	}

	public TrapDefenseLevelData? GetNextLevelData(TrapDefenseLevelData data)
	{
		int nextId = data.Config.NextId;
		if (nextId == 0)
		{
			return null;
		}
		if (!LevelDataFromIdMap.TryGetValue(nextId, out TrapDefenseLevelData value))
		{
			return null;
		}
		return value;
	}

	public Nullable GetCurrentBatchData()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseLevelData curInstToLevelData = GetCurInstToLevelData();
		if (curInstToLevelData == null)
		{
			return null;
		}
		int batch = BattleData.GetBatch();
		IReadOnlyList<TrapDefenseWave> trapDefenseWavesByLevelId = TrapDefenseConfig.Instance.GetTrapDefenseWavesByLevelId(curInstToLevelData.Config.Id);
		return (batch > 0 && batch <= trapDefenseWavesByLevelId.Count) ? trapDefenseWavesByLevelId[batch - 1] : trapDefenseWavesByLevelId[0];
	}

	public bool GetCurInstIsRogue()
	{
		TrapDefenseLevelData curInstToLevelData = GetCurInstToLevelData();
		if (curInstToLevelData == null)
		{
			return false;
		}
		return curInstToLevelData.Config.ModeType != 1;
	}

	public bool IsInMainline()
	{
		TrapDefenseLevelData curInstToLevelData = GetCurInstToLevelData();
		if (curInstToLevelData == null)
		{
			return false;
		}
		return curInstToLevelData.Config.ModeType == 1;
	}

	public bool GetCurInstToLevelDataHasShop()
	{
		return GetCurInstToLevelData()?.HasShop ?? false;
	}

	public void BdBuffSelectProcessFinish()
	{
		ViewModeBdBuffSelect.ViewProcessFinish();
		CheckIsNeedOpenBdBuffSelectView();
	}

	public void CheckIsNeedOpenBdBuffSelectView()
	{
		if (!ViewModeBdBuffSelect.ShowingViewProcess && ViewModeBdBuffSelect.BackupIdList.Count > 0)
		{
			List<int> collection = ViewModeBdBuffSelect.BackupIdList[0];
			ViewModeBdBuffSelect.BackupIdList.RemoveAt(0);
			OpenViewBdBuffSelect(new List<int>(collection));
		}
	}

	public int GetAllGetStarByLevel()
	{
		int num = 0;
		foreach (TrapDefenseLevelData levelData in LevelModeData.LevelDataList)
		{
			num += levelData.ReachTargetIndexList.Count;
		}
		int num2 = 0;
		foreach (TrapDefenseLevelData levelData2 in RougeModeData.LevelDataList)
		{
			num2 += levelData2.ReachTargetIndexList.Count;
		}
		return num + num2;
	}

	public void OpenViewBdSum(bool? isInInstance = null, ETrapDefenseBdTabType? jumpTab = null, int? jumpId = null)
	{
		bool isInstance = isInInstance ?? TowerDefenseEventController.Instance.IsTowerDefenseEventInstance();
		ViewModelBdSum.SetIsInstance(isInstance);
		ViewModelBdSum.SetJumpTabType(jumpTab);
		ViewModelBdSum.SetJumpBdId(jumpId);
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseBdSumView);
	}

	public void OpenViewBdQuality(int bdId, ETrapDefenseBdBuffQuality? quality = null, bool? isNew = null, int? bdBuffId = null)
	{
		TrapDefenseBdData curSelectBdData = (RougeModeData.BdDataMap.TryGetValue(bdId, out TrapDefenseBdData value) ? value : RougeModeData.BdDataList[0]);
		TrapDefenseBdBuffData curSelectBdBuffData = ((bdBuffId.HasValue && RougeModeData.BdBuffDataMap.TryGetValue(bdBuffId.Value, out TrapDefenseBdBuffData value2)) ? value2 : null);
		ViewModelBdQuality.SetCurSelectBdData(curSelectBdData);
		ViewModelBdQuality.SetCurSelectBdBuffData(curSelectBdBuffData);
		ViewModelBdQuality.SetNewQualityMode(isNew == true);
		ViewModelBdQuality.SetShowQuality(quality);
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseBdQualityView);
	}

	public bool OpenViewBdBuffSelect(List<int> idList, int? selectId = null)
	{
		if (idList.Count <= 0)
		{
			return false;
		}
		ViewModeBdBuffSelect.SetBuffList(new List<int>(idList), selectId);
		ViewModeBdBuffSelect.OnOpenView();
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseBdBuffSelectView);
		return true;
	}

	public void OpenViewBdBuffNewGet(int buffId, bool isCheckBdProgress = true)
	{
		TrapDefenseBdBuffData lastGetBdBuffData = (RougeModeData.BdBuffDataMap.TryGetValue(buffId, out TrapDefenseBdBuffData value) ? value : RougeModeData.BdBuffDataList[0]);
		RougeModeData.SetLastGetBdBuffData(lastGetBdBuffData);
		RougeModeData.SetIsCheckBdProgress(isCheckBdProgress);
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseBdBuffGetView);
	}

	public void OpenViewBdBuffStrengthen(int buffId, bool isCheckBdProgress = true)
	{
		TrapDefenseBdBuffData lastGetBdBuffData = (RougeModeData.BdBuffDataMap.TryGetValue(buffId, out TrapDefenseBdBuffData value) ? value : RougeModeData.BdBuffDataList[0]);
		RougeModeData.SetLastGetBdBuffData(lastGetBdBuffData);
		RougeModeData.SetIsCheckBdProgress(isCheckBdProgress);
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseBdBuffStrengthenView);
	}

	public void OpenViewMonster(int? instId = null, ETrapDefenseMonsterTabType? jumpTab = null, bool? isInst = null)
	{
		TrapDefenseLevelData selectLevelData = ((instId.HasValue && LevelDataFromInstIdMap.TryGetValue(instId.Value, out TrapDefenseLevelData value)) ? value : GetCurInstToLevelData());
		bool isInstance = isInst ?? TowerDefenseEventController.Instance.IsTowerDefenseEventInstance();
		ViewModelMonster.SetSelectLevelData(selectLevelData);
		ViewModelMonster.SetJumpTabType(jumpTab);
		ViewModelMonster.SetIsInstance(isInstance);
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseMonsterView);
	}

	public void OpenViewKeySetting()
	{
		if (Info.Instance.IsInTouch())
		{
			TouchUiEditController.Instance.OpenCommonTouchUiEditView(1);
			return;
		}
		CommonKeySettingViewOpenData param = new CommonKeySettingViewOpenData
		{
			ViewType = EKeySettingExclusiveType.TrapDefense,
			BgSourceId = "T_FightEditBg"
		};
		UiManager.Instance.OpenView(EUiViewName.CommonKeySettingView, param);
	}

	public void OpenViewLimitReward()
	{
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseRewardView);
	}

	public void OpenViewTalentTree(ITrapDefenseTalentTreeViewParam? param = null)
	{
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseTalentTreeView, param);
	}

	public void OpenMainEntryView()
	{
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseMainView);
	}

	public void OpenViewFixedReward()
	{
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseFixedRewardView);
	}

	public void OpenViewMainLevelMode(int? id = null, ETrapDefenseDifficultyLevel? difficulty = null, bool? isInst = null)
	{
		bool isInstance = isInst ?? TowerDefenseEventController.Instance.IsTowerDefenseEventInstance();
		ViewModelMainLevel.SetJumpLevelData(id);
		ViewModelMainLevel.SetJumpDifficulty(difficulty);
		ViewModelMainLevel.SetIsInstance(isInstance);
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseMainLevelView);
	}

	public void OpenViewRougeLevelMode(int? id = null, bool? isInst = null)
	{
		bool isInstance = isInst ?? TowerDefenseEventController.Instance.IsTowerDefenseEventInstance();
		ViewModelRougeLevel.SetJumpLevelData(id);
		ViewModelRougeLevel.SetIsInstance(isInstance);
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseRougeLevelView);
	}

	public void OpenViewShop()
	{
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseShopView);
	}

	public bool CheckNextLevelThreshold(TrapDefenseLevelData levelData, Action cb, UiViewBase? parent)
	{
		int nextLevelCostThreshold = TrapDefenseConfig.Instance.GetNextLevelCostThreshold();
		if (ViewModelBuildingDevelop.RemainPoints < nextLevelCostThreshold)
		{
			return false;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.TrapDefenseNextLevelThreshold);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[1] = cb;
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			TrapDefenseController.Instance.OpenOrganDevelop(isInDungeon: false, parent, 0, levelData);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		return true;
	}

	public void ProtoBdBuffAllUpdateNotify(TrapDefenseSyncGainingGroupsNotify response)
	{
		if (RougeModeData == null)
		{
			ResponseCacheBdBuff = response;
			return;
		}
		Dictionary<int, TrapDefenseGainingInfo> dictionary = new Dictionary<int, TrapDefenseGainingInfo>();
		foreach (TrapDefenseGainingInfo gainingInfo in response.GainingInfos)
		{
			dictionary[gainingInfo.GroupId] = gainingInfo;
		}
		foreach (TrapDefenseBdBuffData bdBuffData in RougeModeData.BdBuffDataList)
		{
			dictionary.TryGetValue(bdBuffData.Id, out var value);
			bdBuffData.SetActive(value != null);
			bdBuffData.SetLevel((value == null) ? 1 : value.LevelId);
		}
		EventSystem.Instance.Emit(EEventName.TrapDefenseBdBuffAllUpdate);
	}

	private void TryUpdateBdBuffAllUpdateNotify()
	{
		if (ResponseCacheBdBuff != null)
		{
			ProtoBdBuffAllUpdateNotify(ResponseCacheBdBuff);
			ResponseCacheBdBuff = null;
		}
	}

	public void ProtoBdBuffSelectUpdateNotify(TrapDefenseRewardGainingGroupsNotify response)
	{
		RewardGainingPanelInfo rewardInfo = response.RewardInfo;
		if (rewardInfo == null)
		{
			return;
		}
		if (rewardInfo.GainingGroupIds.Count <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(ETrapDefenseTextKey.BdBuffSelectEmptyListTips.ToString());
			return;
		}
		ViewModeBdBuffSelect.SetRemainRefreshCount(rewardInfo.RemainRefreshTimes);
		ViewModeBdBuffSelect.SetMaxRefreshCount(rewardInfo.TotalRefreshTimes);
		ViewModeBdBuffSelect.SetRefreshBuffCostNum(rewardInfo.RefreshCost);
		if (ViewModeBdBuffSelect.ShowingViewProcess)
		{
			ViewModeBdBuffSelect.BackupIdList.Add(new List<int>((IEnumerable<int>)rewardInfo.GainingGroupIds));
			return;
		}
		ViewModeBdBuffSelect.OnOpenView();
		OpenViewBdBuffSelect(new List<int>((IEnumerable<int>)rewardInfo.GainingGroupIds));
	}

	public void ProtoBdBuffGetUpdateNotify(TrapDefenseGainingGroupUpdateNotify response)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		TrapDefenseGainingInfo gainingGroupInfo = response.GainingGroupInfo;
		if (gainingGroupInfo != null && (int)response.Reason != 2)
		{
			RougeModeData.CheckBdBuffGetUpdate(gainingGroupInfo.GroupId, gainingGroupInfo.LevelId);
		}
	}

	public void ProtoBdBuffRefreshResponse(TrapDefenseRefreshGainingGroupResponse response)
	{
		RewardGainingPanelInfo newRewardInfo = response.NewRewardInfo;
		if (newRewardInfo != null && newRewardInfo.GainingGroupIds.Count > 0)
		{
			ViewModeBdBuffSelect.SetBuffList(new List<int>((IEnumerable<int>)newRewardInfo.GainingGroupIds));
			ViewModeBdBuffSelect.SetRemainRefreshCount(newRewardInfo.RemainRefreshTimes);
			ViewModeBdBuffSelect.SetMaxRefreshCount(newRewardInfo.TotalRefreshTimes);
			ViewModeBdBuffSelect.SetRefreshBuffCostNum(newRewardInfo.RefreshCost);
		}
	}

	[AsyncStateMachine(typeof(_003CRequestBdBuffSelect_003Ed__69))]
	public UniTask RequestBdBuffSelect(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestBdBuffSelect_003Ed__69 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestBdBuffSelect_003Ed__69>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ProtoChallengeUpdateNotify(TrapDefenseChallengeUpdateNotify response)
	{
		foreach (TrapDefenseChallengeInfo item in response.ChallengeInfo)
		{
			if (LevelDataFromIdMap.TryGetValue(item.ChallengeId, out TrapDefenseLevelData value))
			{
				value.ProtoUpdateData(item);
			}
		}
		EventSystem.Instance.Emit(EEventName.TrapDefenseLevelDataListUpdate);
	}

	public void ProtoRewardUpdateNotify(TrapDefenseRewardUpdateNotify response)
	{
		RewardData?.UpdateRewardsByServerData(new List<TrapDefenseRewardInfo>((IEnumerable<TrapDefenseRewardInfo>)response.Rewards).ToArray());
		EventSystem.Instance.Emit(EEventName.TrapDefenseRewardUpdate);
		EventSystem.Instance.Emit(EEventName.RedDotUpdateTrapDefenseLimitReward);
		EventSystem.Instance.Emit(EEventName.RedDotUpdateTrapDefenseFixedReward);
		ActivityTrapDefenseController.Instance?.RefreshActivityRedDot();
	}

	public void ProtoSpecialRewardUpdateNotify(TrapDefenseSpecialRewardUpdateNotify response)
	{
		RewardData?.SpecialRewardData?.UpdateByServerData(response.SpecialRewards[0]);
		EventSystem.Instance.Emit(EEventName.TrapDefenseRewardUpdate);
		EventSystem.Instance.Emit(EEventName.RedDotUpdateTrapDefenseLimitReward);
		ActivityTrapDefenseController.Instance?.RefreshActivityRedDot();
	}

	public void ProtoTechUpdateNotify(TrapDefenseTechUpdateNotify response)
	{
		foreach (int unlockTechNode in response.UnlockTechNodes)
		{
			TrapDefenseTalentTreeData talentTreeData = TalentTreeData;
			if (talentTreeData != null && talentTreeData.NodeIdMap.TryGetValue(unlockTechNode, out TrapDefenseTalentTreeNodeData value))
			{
				value?.SetUnlock();
			}
		}
		TalentTreeData?.RefreshLineTypeMap();
		EventSystem.Instance.Emit(EEventName.TrapDefenseTalentTreeUpdate);
		EventSystem.Instance.Emit(EEventName.RedDotUpdateTrapDefenseTalentTree);
		ActivityTrapDefenseController.Instance?.RefreshActivityRedDot();
	}

	public void ProtoBdUpdateNotify(TrapDefenseBdUpdateNotify response)
	{
		foreach (int unlockBd in response.UnlockBds)
		{
			if (RougeModeData.BdDataMap.TryGetValue(unlockBd, out TrapDefenseBdData value))
			{
				value?.SetUnlock(unlock: true);
			}
		}
	}

	public void ProtoBdBuffUpdateNotify(TrapDefenseBdGroupUnlockNotify response)
	{
		foreach (int unlockBdGroup in response.UnlockBdGroups)
		{
			if (RougeModeData.BdBuffDataMap.TryGetValue(unlockBdGroup, out TrapDefenseBdBuffData value))
			{
				value?.SetUnlock(unlock: true);
			}
		}
		EventSystem.Instance.Emit(EEventName.TrapDefenseBdBuffListUpdate);
		EventSystem.Instance.Emit(EEventName.RedDotUpdateTrapDefenseBdBuffNewUnlock);
		ActivityTrapDefenseController.Instance?.RefreshActivityRedDot();
	}

	public void ProtoTechPointUpdateNotify(TrapDefenseTechPointUpdateNotify response)
	{
		TalentTreeData?.SetRemainPoints(response.LeftTechPoint);
		TalentTreeData?.SetMaxPoints(response.TotalTechPoint);
		ViewModelBuildingDevelop.SetRemainPoints(response.LeftLevelUpPoint);
		EventSystem.Instance.Emit(EEventName.TrapDefenseTalentTreeUpdate);
		EventSystem.Instance.Emit(EEventName.RedDotUpdateTrapDefenseTalentTree);
		ActivityTrapDefenseController.Instance?.RefreshActivityRedDot();
	}

	public void ProtoShopRefreshResponse(TrapDefenseRefreshShopResponse response)
	{
		if (response.NewShopInfo != null)
		{
			ShopData?.UpdateByServerData(response.NewShopInfo);
			EventSystem.Instance.Emit(EEventName.TrapDefenseShopRefresh);
		}
	}

	public void ProtoShopInitNotify(TrapDefenseShopPanelInfo response)
	{
		ShopData?.UpdateByServerData(response);
		EventSystem.Instance.Emit(EEventName.TrapDefenseShopRefresh);
	}

	public void ProtoShopPurchaseResponse(TrapDefenseShopPanelInfo response, int purchasedId)
	{
		ShopData?.UpdateByServerData(response);
		EventSystem.Instance.Emit(EEventName.TrapDefenseShopRefresh);
	}

	public bool RequestStartChallenge(TrapDefenseLevelData data)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!data.IsLeaved)
		{
			TrapDefenseController.Instance.RequestChallenge(data);
			return true;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.TrapDefenseLevelStarSwitch);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			TrapDefenseController.Instance.RequestChallenge(data);
		};
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			TrapDefenseController.Instance.RequestChallenge(data, fromSaveStar: true);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		return true;
	}

	public static TrapDefenseModel GetOrCreateInstance()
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
		_Instance = new TrapDefenseModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TrapDefenseModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
