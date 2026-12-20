using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.MingSu;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;

namespace Aki.Game.Module.Chronicle;

[Model(0)]
public class ChronicleModel : ModelBase
{
	private readonly Dictionary<int, ChronicleZoneData> ZoneDataMap = new Dictionary<int, ChronicleZoneData>();

	private readonly List<ChronicleZoneData> SortedZoneDataList = new List<ChronicleZoneData>();

	private readonly Dictionary<int, List<WanderingTrailsBGroup>> BranchGroupsByQuestId = new Dictionary<int, List<WanderingTrailsBGroup>>();

	private readonly Dictionary<int, IReadOnlyList<ChronicleUnlockConditionData>> BranchUnlockConditionsByQuestId = new Dictionary<int, IReadOnlyList<ChronicleUnlockConditionData>>();

	private Dictionary<int, ChronicleRecentQuestRecord>? RecentQuestByZone;

	private readonly Dictionary<int, WanderingTrailsZoneInfo> ServerZones = new Dictionary<int, WanderingTrailsZoneInfo>();

	private readonly Dictionary<int, WanderingTrailsBranchInfo> ServerBranches = new Dictionary<int, WanderingTrailsBranchInfo>();

	private readonly Dictionary<int, WanderingTrailsFunFactInfo> ServerFunFacts = new Dictionary<int, WanderingTrailsFunFactInfo>();

	private readonly Dictionary<int, ChronicleFunFactData> FunFactDataMap = new Dictionary<int, ChronicleFunFactData>();

	private static ChronicleModel? _Instance;

	public bool HasServerData { get; private set; }

	public int MainContentCount { get; private set; }

	public static ChronicleModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WanderingTrailsZone> allZones = ChronicleConfig.Instance.GetAllZones();
		List<WanderingTrailsContent> list = NoLinq.OrderByThenByToList<WanderingTrailsContent, int, int>(NoLinq.Where<WanderingTrailsContent>((IEnumerable<WanderingTrailsContent>)ChronicleConfig.Instance.GetAllContent(), (Func<WanderingTrailsContent, bool>)((WanderingTrailsContent config) => config.Tier == 1)), (Func<WanderingTrailsContent, int>)((WanderingTrailsContent config) => config.Sort), (Func<WanderingTrailsContent, int>)((WanderingTrailsContent config) => config.Id));
		MainContentCount = list.Count;
		foreach (WanderingTrailsZone item in allZones)
		{
			WanderingTrailsZone current = item;
			ChronicleZoneData chronicleZoneData = new ChronicleZoneData(current, ChronicleConfig.Instance.GetBranchGroupsByZoneId(current.Id), ChronicleConfig.Instance.GetEnemiesByZoneId(current.Id), ChronicleConfig.Instance.GetFunFactsByZoneId(current.Id), list);
			ZoneDataMap[chronicleZoneData.ZoneId] = chronicleZoneData;
			SortedZoneDataList.Add(chronicleZoneData);
			foreach (WanderingTrailsBGroup branchGroup in chronicleZoneData.BranchGroups)
			{
				WanderingTrailsBGroup current2 = branchGroup;
				Span<int> questTreeNodeIdsBytes = current2.GetQuestTreeNodeIdsBytes();
				for (int num = 0; num < questTreeNodeIdsBytes.Length; num++)
				{
					int key = questTreeNodeIdsBytes[num];
					if (!BranchGroupsByQuestId.TryGetValue(key, out List<WanderingTrailsBGroup> value))
					{
						value = new List<WanderingTrailsBGroup>();
						BranchGroupsByQuestId.Add(key, value);
					}
					value.Add(current2);
				}
			}
		}
		SortedZoneDataList.Sort(CompareZoneData);
		InitFunFactDataList();
		return true;
	}

	protected override bool OnClear()
	{
		ClearServerData();
		ZoneDataMap.Clear();
		SortedZoneDataList.Clear();
		BranchGroupsByQuestId.Clear();
		BranchUnlockConditionsByQuestId.Clear();
		RecentQuestByZone = null;
		MainContentCount = 0;
		FunFactDataMap.Clear();
		return true;
	}

	public ChronicleZoneData? GetZoneData(int zoneId)
	{
		return ZoneDataMap.GetValueOrDefault(zoneId);
	}

	public bool GetFirstOpenRedDot()
	{
		if (LocalStorage.HasPlayerId())
		{
			return !LocalStorage.GetPlayer(ELocalStoragePlayerKey.ChronicleMainViewOpened, defaultValue: false);
		}
		return false;
	}

	public void MarkMainViewOpened()
	{
		if (GetFirstOpenRedDot())
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.ChronicleMainViewOpened, value: true);
			EventSystem.Instance.Emit(EEventName.ChronicleFirstOpenRedDotUpdated);
		}
	}

	public bool GetNewZoneRedDot(int zoneId)
	{
		bool flag = !LocalStorage.HasPlayerId() || !ZoneDataMap.ContainsKey(zoneId);
		if (!flag)
		{
			bool flag2 = (uint)(zoneId - 101) <= 4u;
			flag = flag2;
		}
		if (flag)
		{
			return false;
		}
		HashSet<int>? player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.ChronicleReadZoneIds);
		if (player == null)
		{
			return true;
		}
		return !player.Contains(zoneId);
	}

	public void MarkZoneRead(int zoneId)
	{
		bool flag = !LocalStorage.HasPlayerId() || !ZoneDataMap.ContainsKey(zoneId);
		if (!flag)
		{
			bool flag2 = (uint)(zoneId - 101) <= 4u;
			flag = flag2;
		}
		if (!flag)
		{
			HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.ChronicleReadZoneIds) ?? new HashSet<int>();
			if (hashSet.Add(zoneId))
			{
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.ChronicleReadZoneIds, hashSet);
				EventSystem.Instance.Emit(EEventName.ChronicleZoneRedDotUpdated, zoneId);
			}
		}
	}

	private void ClearServerData()
	{
		HasServerData = false;
		ServerZones.Clear();
		ServerBranches.Clear();
		ServerFunFacts.Clear();
	}

	public void SetServerData(WanderingTrailsDataResponse response)
	{
		ClearServerData();
		ResetFunFactServerState();
		UpdateServerZones((IEnumerable<WanderingTrailsZoneInfo>)response.Zones);
		UpdateServerBranches((IEnumerable<WanderingTrailsBranchInfo>)response.Branches);
		UpdateServerFunFacts((IEnumerable<WanderingTrailsFunFactInfo>)response.FunFacts);
		HasServerData = true;
	}

	public void UpdateServerZones(IEnumerable<WanderingTrailsZoneInfo> zones)
	{
		foreach (WanderingTrailsZoneInfo zone in zones)
		{
			ServerZones[zone.Id] = zone;
		}
	}

	public void UpdateServerBranches(IEnumerable<WanderingTrailsBranchInfo> branches)
	{
		foreach (WanderingTrailsBranchInfo branch in branches)
		{
			ServerBranches[branch.Id] = branch;
		}
	}

	public void UpdateServerFunFacts(IEnumerable<WanderingTrailsFunFactInfo> funFacts)
	{
		foreach (WanderingTrailsFunFactInfo funFact in funFacts)
		{
			ServerFunFacts[funFact.Id] = funFact;
			ApplyServerFunFact(funFact);
		}
	}

	private void ResetFunFactServerState()
	{
		foreach (ChronicleFunFactData value in FunFactDataMap.Values)
		{
			value.State = ChronicleFunFactState.Lock;
			value.UnlockFinishedConditionIds = Array.Empty<int>();
			value.JumpFinishedConditionGroupIds = Array.Empty<int>();
		}
	}

	private void ApplyServerFunFact(WanderingTrailsFunFactInfo info)
	{
		ChronicleFunFactData chronicleFunFactData = FindFunFactData(info.Id);
		if (chronicleFunFactData != null)
		{
			chronicleFunFactData.State = GetFunFactState(info.Id);
			chronicleFunFactData.UnlockFinishedConditionIds = NoLinq.ToArray<int>((IEnumerable<int>)info.UnlockFinishedConditionIds);
		}
	}

	private ChronicleFunFactData? FindFunFactData(int funFactId)
	{
		return FunFactDataMap.GetValueOrDefault(funFactId);
	}

	public Nullable GetServerZoneState(int zoneId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		WanderingTrailsZoneInfo? valueOrDefault = ServerZones.GetValueOrDefault(zoneId);
		if (valueOrDefault == null)
		{
			return null;
		}
		return valueOrDefault.State;
	}

	public Nullable GetServerBranchState(int questId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		WanderingTrailsBranchInfo? valueOrDefault = ServerBranches.GetValueOrDefault(questId);
		if (valueOrDefault == null)
		{
			return null;
		}
		return valueOrDefault.State;
	}

	public Nullable GetServerFunFactState(int funFactId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		WanderingTrailsFunFactInfo? valueOrDefault = ServerFunFacts.GetValueOrDefault(funFactId);
		if (valueOrDefault == null)
		{
			return null;
		}
		return valueOrDefault.State;
	}

	public bool IsBranchQuestFinished(int questId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		return (int)GetServerBranchState(questId).GetValueOrDefault() == 2;
	}

	public bool IsZoneConditionFinished(int zoneId, int conditionId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (ServerZones.TryGetValue(zoneId, out WanderingTrailsZoneInfo value))
		{
			if (!IsServerUnlocked(value.State))
			{
				return value.FinishedConditionIds.Contains(conditionId);
			}
			return true;
		}
		return false;
	}

	public bool IsBranchConditionFinished(int questId, int conditionId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (ServerBranches.TryGetValue(questId, out WanderingTrailsBranchInfo value))
		{
			if (!IsServerUnlocked(value.State))
			{
				return value.FinishedConditionIds.Contains(conditionId);
			}
			return true;
		}
		return false;
	}

	public bool IsFunFactConditionFinished(int funFactId, int conditionId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (ServerFunFacts.TryGetValue(funFactId, out WanderingTrailsFunFactInfo value))
		{
			if (!IsServerUnlocked(value.State))
			{
				return value.UnlockFinishedConditionIds.Contains(conditionId);
			}
			return true;
		}
		return false;
	}

	private bool IsServerUnlocked(WanderingTrailsState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (state - 1 <= 1)
		{
			return true;
		}
		return false;
	}

	public EChronicleQuestState GetBranchGroupState(WanderingTrailsBGroup group)
	{
		Span<int> questTreeNodeIdsBytes = group.GetQuestTreeNodeIdsBytes();
		if (questTreeNodeIdsBytes.Length == 0)
		{
			return EChronicleQuestState.Locked;
		}
		Span<int> span;
		if (group.FinishType == 1)
		{
			bool flag = false;
			span = questTreeNodeIdsBytes;
			for (int i = 0; i < span.Length; i++)
			{
				int questId = span[i];
				if (IsBranchQuestFinished(questId))
				{
					return EChronicleQuestState.Finished;
				}
				flag |= IsBranchQuestUnlocked(questId);
			}
			if (!flag)
			{
				return EChronicleQuestState.Locked;
			}
			return EChronicleQuestState.Unlocked;
		}
		bool flag2 = true;
		bool flag3 = false;
		span = questTreeNodeIdsBytes;
		for (int i = 0; i < span.Length; i++)
		{
			int questId2 = span[i];
			if (IsBranchQuestFinished(questId2))
			{
				flag3 = true;
				continue;
			}
			flag2 = false;
			if (IsBranchQuestUnlocked(questId2))
			{
				return EChronicleQuestState.Unlocked;
			}
		}
		if (flag2)
		{
			return EChronicleQuestState.Finished;
		}
		if (!flag3)
		{
			return EChronicleQuestState.Locked;
		}
		return EChronicleQuestState.Unlocked;
	}

	public int GetBranchGroupDisplayQuestId(WanderingTrailsBGroup group)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int branchGroupGotoQuestId = GetBranchGroupGotoQuestId(group);
		if (branchGroupGotoQuestId > 0)
		{
			return branchGroupGotoQuestId;
		}
		Span<int> questTreeNodeIdsBytes = group.GetQuestTreeNodeIdsBytes();
		for (int i = 0; i < questTreeNodeIdsBytes.Length; i++)
		{
			int num = questTreeNodeIdsBytes[i];
			if (!IsBranchQuestFinished(num))
			{
				return num;
			}
		}
		if (group.QuestTreeNodeIdsLength <= 0)
		{
			return 0;
		}
		return group.QuestTreeNodeIds(0);
	}

	public IReadOnlyList<ChronicleUnlockConditionData> GetBranchUnlockConditions(int questId)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		if (BranchUnlockConditionsByQuestId.TryGetValue(questId, out IReadOnlyList<ChronicleUnlockConditionData> value))
		{
			return value;
		}
		List<ChronicleUnlockConditionData> list = new List<ChronicleUnlockConditionData>();
		Nullable branchById = ChronicleConfig.Instance.GetBranchById(questId);
		if (branchById.HasValue)
		{
			WanderingTrailsBranch valueOrDefault = branchById.GetValueOrDefault();
			if (valueOrDefault.UnlockConditionGroup > 0)
			{
				Nullable conditionGroupConfig = ConditionConfig.Instance.GetConditionGroupConfig(valueOrDefault.UnlockConditionGroup);
				if (conditionGroupConfig.HasValue)
				{
					ConditionGroup valueOrDefault2 = conditionGroupConfig.GetValueOrDefault();
					Span<int> groupIdBytes = valueOrDefault2.GetGroupIdBytes();
					for (int i = 0; i < groupIdBytes.Length; i++)
					{
						int conditionId = groupIdBytes[i];
						Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(conditionId);
						if (conditionConfig.HasValue)
						{
							Condition valueOrDefault3 = conditionConfig.GetValueOrDefault();
							list.Add(new ChronicleUnlockConditionData(valueOrDefault3, () => IsBranchConditionFinished(questId, conditionId)));
						}
					}
				}
			}
		}
		BranchUnlockConditionsByQuestId[questId] = list;
		return list;
	}

	public bool IsBranchQuestUnlocked(int questId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (!ServerBranches.TryGetValue(questId, out WanderingTrailsBranchInfo value))
		{
			return false;
		}
		if (IsServerUnlocked(value.State))
		{
			return true;
		}
		Nullable branchById = ChronicleConfig.Instance.GetBranchById(questId);
		if (branchById.HasValue)
		{
			WanderingTrailsBranch valueOrDefault = branchById.GetValueOrDefault();
			if (valueOrDefault.UnlockConditionGroup == 0)
			{
				return true;
			}
			Nullable conditionGroupConfig = ConditionConfig.Instance.GetConditionGroupConfig(valueOrDefault.UnlockConditionGroup);
			if (conditionGroupConfig.HasValue)
			{
				ConditionGroup valueOrDefault2 = conditionGroupConfig.GetValueOrDefault();
				if (valueOrDefault2.GroupIdLength != 0)
				{
					bool flag = valueOrDefault2.Relation == 1;
					Span<int> groupIdBytes = valueOrDefault2.GetGroupIdBytes();
					for (int i = 0; i < groupIdBytes.Length; i++)
					{
						int num = groupIdBytes[i];
						bool flag2 = value.FinishedConditionIds.Contains(num);
						if (flag & flag2)
						{
							return true;
						}
						if (!flag && !flag2)
						{
							return false;
						}
					}
					return !flag;
				}
			}
			return false;
		}
		return false;
	}

	public bool IsBranchGroupVisible(WanderingTrailsBGroup group)
	{
		long num = (long)TimeUtil.Instance.GetServerTime();
		Span<int> questTreeNodeIdsBytes = group.GetQuestTreeNodeIdsBytes();
		for (int i = 0; i < questTreeNodeIdsBytes.Length; i++)
		{
			int key = questTreeNodeIdsBytes[i];
			if (ServerBranches.TryGetValue(key, out WanderingTrailsBranchInfo value) && value.UnlockTime > num)
			{
				return false;
			}
		}
		return true;
	}

	public int GetVisibleBranchGroupCount(int zoneId)
	{
		ChronicleZoneData zoneData = GetZoneData(zoneId);
		if (zoneData == null)
		{
			return 0;
		}
		return NoLinq.Count<WanderingTrailsBGroup>((IEnumerable<WanderingTrailsBGroup>)zoneData.BranchGroups, (Func<WanderingTrailsBGroup, bool>)IsBranchGroupVisible);
	}

	public int GetBranchGroupGotoQuestId(WanderingTrailsBGroup group)
	{
		Span<int> questTreeNodeIdsBytes = group.GetQuestTreeNodeIdsBytes();
		for (int i = 0; i < questTreeNodeIdsBytes.Length; i++)
		{
			int num = questTreeNodeIdsBytes[i];
			if (!IsBranchQuestFinished(num) && IsBranchQuestUnlocked(num))
			{
				return num;
			}
		}
		return 0;
	}

	public bool HasBranchGroupForQuest(int questId)
	{
		return BranchGroupsByQuestId.ContainsKey(questId);
	}

	public Nullable GetBranchGroupByQuestId(int questId, int preferredZoneId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (!BranchGroupsByQuestId.TryGetValue(questId, out List<WanderingTrailsBGroup> value))
		{
			return null;
		}
		Nullable result = null;
		foreach (WanderingTrailsBGroup item in value)
		{
			WanderingTrailsBGroup current = item;
			if (IsBranchGroupVisible(current))
			{
				if (current.ZoneId == preferredZoneId)
				{
					return current;
				}
				WanderingTrailsBGroup valueOrDefault = result.GetValueOrDefault();
				if (!result.HasValue)
				{
					valueOrDefault = current;
					result = valueOrDefault;
				}
			}
		}
		return result;
	}

	public IReadOnlyList<WanderingTrailsBGroup> GetBranchGroupsInListOrder(int zoneId, int contentId)
	{
		ChronicleZoneData zoneData = GetZoneData(zoneId);
		List<WanderingTrailsBGroup> list = NoLinq.WhereToList<WanderingTrailsBGroup>((IEnumerable<WanderingTrailsBGroup>)(((zoneData == null) ? null : NoLinq.FirstOrDefault<ChronicleQuestTabData>((IEnumerable<ChronicleQuestTabData>)zoneData.BranchContents, (Func<ChronicleQuestTabData, bool>)((ChronicleQuestTabData tab) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			WanderingTrailsContent contentConfig = tab.ContentConfig;
			return contentConfig.Id == contentId;
		}))?.BranchGroups) ?? Array.Empty<WanderingTrailsBGroup>()), (Func<WanderingTrailsBGroup, bool>)IsBranchGroupVisible);
		if (contentId != 103)
		{
			int recentGroupId = GetRecentBranchGroupId(zoneId);
			return NoLinq.OrderByDescendingThenByThenByThenByToList<WanderingTrailsBGroup, bool, EChronicleQuestState, int, int>((IEnumerable<WanderingTrailsBGroup>)list, (Func<WanderingTrailsBGroup, bool>)((WanderingTrailsBGroup group) =>
			{
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				return group.Id == recentGroupId && GetBranchGroupState(group) != EChronicleQuestState.Finished;
			}), (Func<WanderingTrailsBGroup, EChronicleQuestState>)GetBranchGroupState, (Func<WanderingTrailsBGroup, int>)((WanderingTrailsBGroup group) => group.SortId), (Func<WanderingTrailsBGroup, int>)((WanderingTrailsBGroup group) => group.Id));
		}
		return NoLinq.GroupByOrderByThenByThenByToList<WanderingTrailsBGroup, int, EChronicleQuestState, int, int>((IEnumerable<WanderingTrailsBGroup>)list, (Func<WanderingTrailsBGroup, int>)((WanderingTrailsBGroup group) => group.AreaId), (Func<WanderingTrailsBGroup, EChronicleQuestState>)GetBranchGroupState, (Func<WanderingTrailsBGroup, int>)((WanderingTrailsBGroup group) => group.SortId), (Func<WanderingTrailsBGroup, int>)((WanderingTrailsBGroup group) => group.Id));
	}

	public string GetBranchGroupDescription(WanderingTrailsBGroup group, EChronicleQuestState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int branchGroupDisplayQuestId = GetBranchGroupDisplayQuestId(group);
		if (branchGroupDisplayQuestId == 0)
		{
			return string.Empty;
		}
		QuestNewModel instance = QuestNewModel.Instance;
		string questDetails = instance.GetQuestDetails(branchGroupDisplayQuestId);
		if (string.IsNullOrEmpty(questDetails))
		{
			return instance.GetQuestDetailsFromConfig(branchGroupDisplayQuestId);
		}
		return questDetails;
	}

	public List<TItem> GetBranchGroupRewardList(WanderingTrailsBGroup group)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if (group.ShowReward > 0)
		{
			return RewardConfig.Instance.GetDropPackagePreviewItemList(group.ShowReward);
		}
		Dictionary<int, (int, bool, int, int, int)> dictionary = new Dictionary<int, (int, bool, int, int, int)>();
		Span<int> questTreeNodeIdsBytes = group.GetQuestTreeNodeIdsBytes();
		int num = ((group.FinishType == 1) ? Math.Min(questTreeNodeIdsBytes.Length, 1) : questTreeNodeIdsBytes.Length);
		for (int i = 0; i < num; i++)
		{
			int questId = questTreeNodeIdsBytes[i];
			QuestNewModel instance = QuestNewModel.Instance;
			int? num2 = instance.GetQuest(questId)?.RewardId;
			int? num3;
			if (!num2.HasValue)
			{
				IQuest? questConfig = instance.GetQuestConfig(questId);
				num3 = ((questConfig != null) ? questConfig.RewardId : ((int?)null));
			}
			else
			{
				num3 = num2;
			}
			int? rewardId = num3;
			Nullable dropConfig = QuestNewConfig.Instance.GetDropConfig(rewardId);
			if (!dropConfig.HasValue)
			{
				continue;
			}
			DropPackage valueOrDefault = dropConfig.GetValueOrDefault();
			if (ChronicleConfig.Instance.HasBranchQuestRewardDrop(questId) == false)
			{
				continue;
			}
			for (int j = 0; j < valueOrDefault.DropPreviewLength; j++)
			{
				Nullable val = valueOrDefault.DropPreview(j);
				if (!val.HasValue)
				{
					continue;
				}
				DicIntInt valueOrDefault2 = val.GetValueOrDefault();
				ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(valueOrDefault2.Key);
				if (itemConfigData != null)
				{
					if (!dictionary.TryGetValue(valueOrDefault2.Key, out var value))
					{
						value = (0, true, itemConfigData.QualityId, 0, 0);
					}
					value.Item2 &= valueOrDefault2.Value > 0;
					value.Item1 += Math.Max(0, valueOrDefault2.Value);
					value.Item4 += j + 1;
					value.Item5++;
					dictionary[valueOrDefault2.Key] = value;
				}
			}
		}
		return NoLinq.OrderByDescendingThenByThenBySelectToList<KeyValuePair<int, (int, bool, int, int, int)>, int, double, int, TItem>((IEnumerable<KeyValuePair<int, (int, bool, int, int, int)>>)dictionary, (Func<KeyValuePair<int, (int, bool, int, int, int)>, int>)((KeyValuePair<int, (int Count, bool ShowCount, int Quality, int OrderSum, int Occurrences)> pair) => pair.Value.Quality), (Func<KeyValuePair<int, (int, bool, int, int, int)>, double>)((KeyValuePair<int, (int Count, bool ShowCount, int Quality, int OrderSum, int Occurrences)> pair) => (double)pair.Value.OrderSum / (double)pair.Value.Occurrences), (Func<KeyValuePair<int, (int, bool, int, int, int)>, int>)((KeyValuePair<int, (int Count, bool ShowCount, int Quality, int OrderSum, int Occurrences)> pair) => pair.Key), (Func<KeyValuePair<int, (int, bool, int, int, int)>, TItem>)((KeyValuePair<int, (int Count, bool ShowCount, int Quality, int OrderSum, int Occurrences)> pair) => new TItem(new InventoryDefine.GetItemData(pair.Key, 0), pair.Value.ShowCount ? pair.Value.Count : 0)));
	}

	public void RecordQuestProgress(int questId)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (!BranchGroupsByQuestId.TryGetValue(questId, out List<WanderingTrailsBGroup> value))
		{
			return;
		}
		Dictionary<int, ChronicleRecentQuestRecord> recentQuestRecords = GetRecentQuestRecords();
		long num = (long)TimeUtil.Instance.GetServerTime();
		long questWeekBeginTime = GetQuestWeekBeginTime(num);
		bool flag = false;
		foreach (WanderingTrailsBGroup item in value)
		{
			WanderingTrailsBGroup current = item;
			if (!recentQuestRecords.TryGetValue(current.ZoneId, out var value2) || value2.GroupId != current.Id || value2.ProgressTime < questWeekBeginTime || value2.ProgressTime > num)
			{
				recentQuestRecords[current.ZoneId] = new ChronicleRecentQuestRecord
				{
					GroupId = current.Id,
					ProgressTime = num
				};
				flag = true;
			}
		}
		if (flag)
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.ChronicleRecentQuestByZone, recentQuestRecords);
		}
	}

	public int GetRecentBranchGroupId(int zoneId)
	{
		if (!GetRecentQuestRecords().TryGetValue(zoneId, out ChronicleRecentQuestRecord value))
		{
			return 0;
		}
		long num = (long)TimeUtil.Instance.GetServerTime();
		if (value.ProgressTime < GetQuestWeekBeginTime(num) || value.ProgressTime > num)
		{
			return 0;
		}
		return value.GroupId;
	}

	private Dictionary<int, ChronicleRecentQuestRecord> GetRecentQuestRecords()
	{
		Dictionary<int, ChronicleRecentQuestRecord> dictionary = RecentQuestByZone;
		if (dictionary == null)
		{
			Dictionary<int, ChronicleRecentQuestRecord>? obj = LocalStorage.GetPlayer<Dictionary<int, ChronicleRecentQuestRecord>>(ELocalStoragePlayerKey.ChronicleRecentQuestByZone) ?? new Dictionary<int, ChronicleRecentQuestRecord>();
			Dictionary<int, ChronicleRecentQuestRecord> dictionary2 = obj;
			RecentQuestByZone = obj;
			dictionary = dictionary2;
		}
		return dictionary;
	}

	private static long GetQuestWeekBeginTime(long now)
	{
		long weeklyBeginTime = WeeklyChallengeModel.Instance.WeeklyBeginTime;
		if (weeklyBeginTime > 0)
		{
			return weeklyBeginTime + (long)Math.Floor((double)(now - weeklyBeginTime) / 604800.0) * 604800;
		}
		DateTime dateTime = TimeUtil.Instance.GetDataFromTimeStamp(now).AddHours(-TimeUtil.Instance.CrossDayHour);
		int num = (int)(dateTime.DayOfWeek + 6) % 7;
		return new DateTimeOffset(dateTime.Date.AddDays(-num).AddHours(TimeUtil.Instance.CrossDayHour)).ToUnixTimeSeconds();
	}

	public IReadOnlyList<ChronicleZoneData> GetZoneDataList(bool onlyUnlocked = false)
	{
		if (!onlyUnlocked)
		{
			return SortedZoneDataList;
		}
		List<ChronicleZoneData> list = new List<ChronicleZoneData>();
		foreach (ChronicleZoneData sortedZoneData in SortedZoneDataList)
		{
			if (IsZoneUnlocked(sortedZoneData.ZoneId))
			{
				list.Add(sortedZoneData);
			}
		}
		return list;
	}

	public bool IsZoneUnlocked(int zoneId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable serverZoneState = GetServerZoneState(zoneId);
		if (serverZoneState.HasValue)
		{
			WanderingTrailsState valueOrDefault = serverZoneState.GetValueOrDefault();
			return IsServerUnlocked(valueOrDefault);
		}
		return false;
	}

	public int? GetDefaultZoneId()
	{
		int? playerZoneId = GetPlayerZoneId();
		if (playerZoneId.HasValue)
		{
			return playerZoneId.GetValueOrDefault();
		}
		if (!HasServerData)
		{
			return null;
		}
		for (int num = SortedZoneDataList.Count - 1; num >= 0; num--)
		{
			if (IsZoneUnlocked(SortedZoneDataList[num].ZoneId))
			{
				return SortedZoneDataList[num].ZoneId;
			}
		}
		return null;
	}

	private int? GetPlayerZoneId()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		AreaModel instance = AreaModel.Instance;
		Nullable areaInfo = instance.AreaInfo;
		if (areaInfo.HasValue)
		{
			Area valueOrDefault = areaInfo.GetValueOrDefault();
			List<int> allAreaIdInheritable = instance.GetAllAreaIdInheritable(valueOrDefault);
			int num = 0;
			foreach (int item in allAreaIdInheritable)
			{
				areaInfo = AreaConfig.Instance.GetAreaInfo(item);
				if (areaInfo.HasValue)
				{
					Area valueOrDefault2 = areaInfo.GetValueOrDefault();
					if (valueOrDefault2.CountryId == valueOrDefault.CountryId && valueOrDefault2.StateId > 0)
					{
						num = valueOrDefault2.StateId;
						break;
					}
				}
			}
			List<ChronicleZoneData> list = new List<ChronicleZoneData>();
			foreach (ChronicleZoneData sortedZoneData in SortedZoneDataList)
			{
				WanderingTrailsZone zoneConfig = sortedZoneData.ZoneConfig;
				for (int i = 0; i < zoneConfig.AreaListLength; i++)
				{
					Nullable val = zoneConfig.AreaList(i);
					if (!val.HasValue)
					{
						continue;
					}
					DicIntIntArray valueOrDefault3 = val.GetValueOrDefault();
					if (valueOrDefault3.Key != valueOrDefault.CountryId)
					{
						continue;
					}
					if (num > 0)
					{
						Nullable value = valueOrDefault3.Value;
						if (value.HasValue)
						{
							IntArray valueOrDefault4 = value.GetValueOrDefault();
							if (NoLinq.Contains<int>(valueOrDefault4.GetArrayIntArray(), num))
							{
								return sortedZoneData.ZoneId;
							}
						}
					}
					list.Add(sortedZoneData);
					break;
				}
			}
			if (num > 0)
			{
				return null;
			}
			if (list.Count == 1)
			{
				return list[0].ZoneId;
			}
			return null;
		}
		return null;
	}

	public DirectTrainSubActivityViewModel? GetQuestDirectTrain(int questId)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		DirectTrainModel instance = DirectTrainModel.Instance;
		bool flag = FunctionModel.Instance.IsOpen(10053);
		foreach (int item in flag ? instance.GetMainSubActivityIds() : instance.GetProSubActivityIds())
		{
			Nullable directTrainActivityConfById = ActivityDirectTrainConfig.Instance.GetDirectTrainActivityConfById(item);
			if (!directTrainActivityConfById.HasValue)
			{
				continue;
			}
			DirectTrainActivity valueOrDefault = directTrainActivityConfById.GetValueOrDefault();
			if (valueOrDefault.SkipQuestId != questId)
			{
				continue;
			}
			ActivityBaseData activityBaseData = (flag ? ActivityModel.Instance.GetActivityById(item) : ActivityDirectTrainModel.Instance.GetActivityById(item));
			if (activityBaseData != null && activityBaseData.CheckIfInShowTime() && !activityBaseData.FinishShowState)
			{
				DirectTrainSubActivityViewModel directTrainSubActivityViewModel = instance.BuildSubActivityViewModel(item);
				if (directTrainSubActivityViewModel != null)
				{
					return directTrainSubActivityViewModel;
				}
			}
		}
		return null;
	}

	private int CompareZoneData(ChronicleZoneData left, ChronicleZoneData right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		WanderingTrailsZone zoneConfig = left.ZoneConfig;
		int listSort = zoneConfig.ListSort;
		zoneConfig = right.ZoneConfig;
		int num = listSort.CompareTo(zoneConfig.ListSort);
		if (num == 0)
		{
			return left.ZoneId.CompareTo(right.ZoneId);
		}
		return num;
	}

	public (QuestTreeNodeData? Node, int CompletedCount, int TotalCount) GetChapterDisplayData(int zoneId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		ChronicleZoneData zoneData = GetZoneData(zoneId);
		if (zoneData == null)
		{
			return (Node: null, CompletedCount: 0, TotalCount: 0);
		}
		QuestTreeNodeData questTreeNodeData = null;
		QuestTreeNodeData questTreeNodeData2 = null;
		int num = 0;
		WanderingTrailsZone zoneConfig = zoneData.ZoneConfig;
		Span<int> questTreeNodeIdsBytes = zoneConfig.GetQuestTreeNodeIdsBytes();
		for (int i = 0; i < questTreeNodeIdsBytes.Length; i++)
		{
			int nodeId = questTreeNodeIdsBytes[i];
			QuestTreeNodeData nodeDataFromNodeId = QuestTreeModel.Instance.GetNodeDataFromNodeId(nodeId);
			if (nodeDataFromNodeId == null)
			{
				continue;
			}
			bool flag = nodeDataFromNodeId.State == EQuestTreeNodeState.Finished;
			if (flag)
			{
				num++;
			}
			QuestTreeNode config = nodeDataFromNodeId.Config;
			if (config.QuestType == 1)
			{
				if (questTreeNodeData == null)
				{
					questTreeNodeData = nodeDataFromNodeId;
				}
				if (flag)
				{
					questTreeNodeData2 = nodeDataFromNodeId;
				}
			}
		}
		zoneConfig = zoneData.ZoneConfig;
		int questTreeNodeIdsLength = zoneConfig.QuestTreeNodeIdsLength;
		return (Node: questTreeNodeData2 ?? questTreeNodeData, CompletedCount: num, TotalCount: questTreeNodeIdsLength);
	}

	public int? GetContentCompletedCount(int zoneId, EChronicleContentType contentType)
	{
		if (HasServerData)
		{
			ChronicleZoneData zoneData = GetZoneData(zoneId);
			if (zoneData != null)
			{
				return contentType switch
				{
					EChronicleContentType.Branch => (int?)NoLinq.Count<WanderingTrailsBGroup>((IEnumerable<WanderingTrailsBGroup>)zoneData.BranchGroups, (Func<WanderingTrailsBGroup, bool>)((WanderingTrailsBGroup group) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_000a: Unknown result type (might be due to invalid IL or missing references)
						return IsBranchGroupVisible(group) && GetBranchGroupState(group) == EChronicleQuestState.Finished;
					})), 
					EChronicleContentType.Enemy => NoLinq.Count<WanderingTrailsEnemy>((IEnumerable<WanderingTrailsEnemy>)zoneData.Enemies, (Func<WanderingTrailsEnemy, bool>)((WanderingTrailsEnemy enemy) => IsBossUnlocked(enemy.MapMarkId))), 
					EChronicleContentType.FunFact => NoLinq.Count<WanderingTrailsFunFact>((IEnumerable<WanderingTrailsFunFact>)zoneData.FunFacts, (Func<WanderingTrailsFunFact, bool>)((WanderingTrailsFunFact funFact) =>
					{
						//IL_001e: Unknown result type (might be due to invalid IL or missing references)
						//IL_0024: Invalid comparison between Unknown and I4
						return funFact.MajorType != 50201 && (int)GetServerFunFactState(funFact.Id).GetValueOrDefault() == 2;
					})), 
					_ => null, 
				};
			}
		}
		return null;
	}

	public int? GetExplorationPercent(int zoneId)
	{
		if (!HasServerData || GetZoneData(zoneId) == null)
		{
			return null;
		}
		int num = 0;
		int num2 = 0;
		foreach (ExploreStateData item in GetExploreStateDataListByZone(zoneId))
		{
			foreach (ExploreAreaData exploreAreaData in item.ExploreAreaDataList)
			{
				num2 += exploreAreaData.GetProgress();
				num++;
			}
		}
		if (num <= 0)
		{
			return null;
		}
		return num2 / num;
	}

	public List<ExploreStateData> GetExploreStateDataListByZone(int zoneId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		List<ExploreStateData> list = new List<ExploreStateData>();
		ChronicleZoneData zoneData = GetZoneData(zoneId);
		if (zoneData == null)
		{
			return list;
		}
		WanderingTrailsZone zoneConfig = zoneData.ZoneConfig;
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		for (int i = 0; i < zoneConfig.AreaListLength; i++)
		{
			Nullable val = zoneConfig.AreaList(i);
			if (!val.HasValue)
			{
				continue;
			}
			DicIntIntArray value = val.Value;
			int key = value.Key;
			ExploreCountryData exploreCountryData = ExploreProgressModel.Instance.GetExploreCountryData(key);
			if (exploreCountryData == null)
			{
				continue;
			}
			List<ExploreStateData> list2 = new List<ExploreStateData>();
			value = val.Value;
			Nullable value2 = value.Value;
			object obj;
			if (!value2.HasValue)
			{
				obj = null;
			}
			else
			{
				IntArray valueOrDefault = value2.GetValueOrDefault();
				obj = valueOrDefault.GetArrayIntArray();
			}
			int[] array = (int[])obj;
			if (array != null)
			{
				int[] array2 = array;
				foreach (int num in array2)
				{
					if (hashSet.Add(num))
					{
						ExploreStateData stateDataByStateId = exploreCountryData.GetStateDataByStateId(num);
						if (stateDataByStateId != null && !stateDataByStateId.IsNoneState && stateDataByStateId.ExploreAreaDataList.Count != 0)
						{
							list2.Add(stateDataByStateId);
						}
					}
				}
			}
			if (list2.Count > 0)
			{
				list.AddRange(list2);
			}
			else if (hashSet2.Add(key))
			{
				ExploreStateData exploreStateData = CreateCountryExploreStateData(exploreCountryData);
				if (exploreStateData != null)
				{
					list.Add(exploreStateData);
				}
			}
		}
		list.Sort(CompareExploreStateData);
		return list;
	}

	private ExploreStateData? CreateCountryExploreStateData(ExploreCountryData countryData)
	{
		List<ExploreAreaData> exploreAreaDataList = countryData.GetExploreAreaDataList();
		if (exploreAreaDataList.Count == 0)
		{
			return null;
		}
		ExploreStateData exploreStateData = new ExploreStateData();
		exploreStateData.Initialize(0, countryData.CountryId);
		foreach (ExploreAreaData item in exploreAreaDataList)
		{
			exploreStateData.PushAreaData(item);
		}
		return exploreStateData;
	}

	private int CompareExploreStateData(ExploreStateData left, ExploreStateData right)
	{
		int num = left.SortIndex.CompareTo(right.SortIndex);
		if (num == 0)
		{
			return left.StateId.CompareTo(right.StateId);
		}
		return num;
	}

	private void InitFunFactDataList()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		foreach (ChronicleZoneData sortedZoneData in SortedZoneDataList)
		{
			foreach (WanderingTrailsFunFact funFact in sortedZoneData.FunFacts)
			{
				WanderingTrailsFunFact current2 = funFact;
				FunFactDataMap[current2.Id] = new ChronicleFunFactData
				{
					FunFactId = current2.Id,
					ContentId = current2.MajorType,
					ZoneId = sortedZoneData.ZoneId
				};
			}
		}
	}

	private int CompareFunFactData(ChronicleFunFactData left, ChronicleFunFactData right)
	{
		int state = (int)left.State;
		int num = state.CompareTo((int)right.State);
		if (num == 0)
		{
			return left.FunFactId.CompareTo(right.FunFactId);
		}
		return num;
	}

	public List<ChronicleFunFactData> GetSortedFunFactDataList(int contentId)
	{
		List<ChronicleFunFactData> list = new List<ChronicleFunFactData>();
		foreach (ChronicleFunFactData value in FunFactDataMap.Values)
		{
			if (value.ContentId == contentId && IsFunFactVisible(value.FunFactId))
			{
				list.Add(value);
			}
		}
		list.Sort(CompareFunFactData);
		return list;
	}

	public bool IsFunFactVisible(int funFactId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		return (int)GetServerFunFactState(funFactId).GetValueOrDefault() != 3;
	}

	public int GetVisibleFunFactCount(int zoneId)
	{
		ChronicleZoneData zoneData = GetZoneData(zoneId);
		if (zoneData == null)
		{
			return 0;
		}
		return NoLinq.Count<WanderingTrailsFunFact>((IEnumerable<WanderingTrailsFunFact>)zoneData.FunFacts, (Func<WanderingTrailsFunFact, bool>)((WanderingTrailsFunFact funFact) => funFact.MajorType != 50201 && IsFunFactVisible(funFact.Id)));
	}

	public ChronicleFunFactState GetFunFactState(int funFactId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		Nullable serverFunFactState = GetServerFunFactState(funFactId);
		if (serverFunFactState.HasValue)
		{
			WanderingTrailsState valueOrDefault = serverFunFactState.GetValueOrDefault();
			if ((int)valueOrDefault == 1)
			{
				return ChronicleFunFactState.UnLock;
			}
			if ((int)valueOrDefault == 2)
			{
				return ChronicleFunFactState.Finished;
			}
		}
		return ChronicleFunFactState.Lock;
	}

	public int GetFunFactCollectItemId(int funFactId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable funFactById = ChronicleConfig.Instance.GetFunFactById(funFactId);
		if (funFactById.HasValue)
		{
			return ChronicleConfig.Instance.GetFunFactCollectMark(funFactById.Value).ItemId;
		}
		return 0;
	}

	public int GetFunFactCollectCount(int funFactId)
	{
		int funFactCollectItemId = GetFunFactCollectItemId(funFactId);
		MingSuInstance funFactCollectPool = GetFunFactCollectPool(funFactCollectItemId);
		int num = funFactCollectPool?.GetCoreId() ?? funFactCollectItemId;
		if (num <= 0)
		{
			return 0;
		}
		int num2 = InventoryModel.Instance.GetItemCountByConfigId(num);
		if (funFactCollectPool == null)
		{
			return num2;
		}
		if (!funFactCollectPool.IsMaxLevel())
		{
			num2 += funFactCollectPool.GetHadCoreCount();
		}
		int[] goalList = funFactCollectPool.GetGoalList();
		int dragonPoolLevel = funFactCollectPool.GetDragonPoolLevel();
		for (int i = 0; i < dragonPoolLevel && i < goalList.Length; i++)
		{
			num2 += goalList[i];
		}
		return num2;
	}

	public int GetFunFactCollectTotal(int funFactId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		int funFactCollectItemId = GetFunFactCollectItemId(funFactId);
		Nullable dragonPoolConfigByCoreId = CollectItemConfig.Instance.GetDragonPoolConfigByCoreId(funFactCollectItemId);
		if (!dragonPoolConfigByCoreId.HasValue)
		{
			return 0;
		}
		int num = 0;
		DragonPool value = dragonPoolConfigByCoreId.Value;
		int[] goalArray = value.GetGoalArray();
		foreach (int num2 in goalArray)
		{
			num += num2;
		}
		return num;
	}

	public bool CanFunFactCollectDelivery(int funFactId)
	{
		int funFactCollectItemId = GetFunFactCollectItemId(funFactId);
		MingSuInstance funFactCollectPool = GetFunFactCollectPool(funFactCollectItemId);
		if (funFactCollectPool == null || funFactCollectPool.IsMaxLevel())
		{
			return false;
		}
		return MingSuModel.Instance.CanLevelUp(funFactCollectPool.DragonPoolId);
	}

	private MingSuInstance? GetFunFactCollectPool(int itemId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (itemId <= 0)
		{
			return null;
		}
		Nullable dragonPoolConfigByCoreId = CollectItemConfig.Instance.GetDragonPoolConfigByCoreId(itemId);
		if (!dragonPoolConfigByCoreId.HasValue)
		{
			return null;
		}
		MingSuModel instance = MingSuModel.Instance;
		DragonPool value = dragonPoolConfigByCoreId.Value;
		return instance.GetDragonPoolInstanceById(value.Id);
	}

	public List<ChronicleFunFactTabData> GetFunFactTabDataList(int zoneId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		List<ChronicleFunFactTabData> list = new List<ChronicleFunFactTabData>();
		IReadOnlyList<WanderingTrailsFunFact> readOnlyList = GetZoneData(zoneId)?.FunFacts ?? Array.Empty<WanderingTrailsFunFact>();
		IReadOnlyList<WanderingTrailsContent> childContents = ChronicleConfig.Instance.GetChildContents(5, 2);
		for (int i = 0; i < childContents.Count; i++)
		{
			WanderingTrailsContent subContent = childContents[i];
			IReadOnlyList<WanderingTrailsContent> childContents2 = ChronicleConfig.Instance.GetChildContents(subContent.Id, 3);
			if (NoLinq.Any<WanderingTrailsFunFact>((IEnumerable<WanderingTrailsFunFact>)readOnlyList, (Func<WanderingTrailsFunFact, bool>)((WanderingTrailsFunFact funFact) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return funFact.MajorType == subContent.Id || NoLinq.Any<WanderingTrailsContent>((IEnumerable<WanderingTrailsContent>)childContents2, (Func<WanderingTrailsContent, bool>)((WanderingTrailsContent child) => child.Id == funFact.MajorType));
			})))
			{
				list.Add(new ChronicleFunFactTabData
				{
					Content = subContent,
					ChildContents = NoLinq.ToList<WanderingTrailsContent>((IEnumerable<WanderingTrailsContent>)childContents2),
					TabViewName = GetFunFactTabViewName(i)
				});
			}
		}
		return list;
	}

	private EUiTabViewName GetFunFactTabViewName(int index)
	{
		if (index != 0)
		{
			return EUiTabViewName.ChronicleFunFactLevelTabView;
		}
		return EUiTabViewName.ChronicleFunFactRoleTabView;
	}

	public bool IsBossUnlocked(int mapMarkId)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ((mapMarkId > 0) ? MapConfig.Instance.GetConfigMark(mapMarkId) : ((Nullable)null));
		if (!val.HasValue || !MapModel.Instance.IsConfigMarkIdUnlock(mapMarkId))
		{
			return false;
		}
		MapMark value = val.Value;
		if (value.RelativeType == 2 || InstanceDungeonEntranceConfig.Instance.CheckMarkIdLinkDungeonEntrance(mapMarkId))
		{
			return !MapModel.Instance.IsTeleportLocked(mapMarkId);
		}
		LevelPlayModel instance = LevelPlayModel.Instance;
		value = val.Value;
		LevelPlayInfo levelPlayInfo = instance.GetLevelPlayInfo(value.RelativeId);
		if (levelPlayInfo != null)
		{
			return !levelPlayInfo.IsClose;
		}
		return false;
	}

	public List<ChronicleBossData> GetSortedBossDataListByZone(int zoneId)
	{
		List<ChronicleBossData> list = BuildBossDataList(zoneId);
		list.Sort(CompareBossData);
		if (list.Count == 1)
		{
			list.Add(new ChronicleBossData
			{
				ZoneId = zoneId,
				IsEmpty = true
			});
		}
		return list;
	}

	private List<ChronicleBossData> BuildBossDataList(int zoneId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		List<ChronicleBossData> list = new List<ChronicleBossData>();
		ChronicleZoneData zoneData = GetZoneData(zoneId);
		if (zoneData == null)
		{
			return list;
		}
		for (int i = 0; i < zoneData.Enemies.Count; i++)
		{
			list.Add(CreateBossData(zoneData.Enemies[i], i + 1));
		}
		return list;
	}

	private ChronicleBossData CreateBossData(WanderingTrailsEnemy enemyConfig, int bossNumber)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		MapMark value = MapConfig.Instance.GetConfigMark(enemyConfig.MapMarkId).Value;
		return new ChronicleBossData
		{
			BossId = enemyConfig.Id,
			ZoneId = enemyConfig.ZoneId,
			MapMarkId = enemyConfig.MapMarkId,
			BossNumber = bossNumber,
			LocationName = GetBossLocationName(value.MapId, value.EntityConfigId)
		};
	}

	private string GetBossLocationName(int mapId, int entityId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Nullable entityConfigByMapIdAndEntityId = MapConfig.Instance.GetEntityConfigByMapIdAndEntityId(mapId, entityId);
		int num;
		if (!entityConfigByMapIdAndEntityId.HasValue)
		{
			num = 0;
		}
		else
		{
			LevelEntityConfig valueOrDefault = entityConfigByMapIdAndEntityId.GetValueOrDefault();
			num = valueOrDefault.AreaId;
		}
		int areaId = num;
		return GetAreaLocationName(areaId);
	}

	private int CompareBossData(ChronicleBossData left, ChronicleBossData right)
	{
		int num = left.IsLocated.CompareTo(right.IsLocated);
		if (num == 0)
		{
			return left.BossNumber.CompareTo(right.BossNumber);
		}
		return num;
	}

	public string GetAreaLocationName(int areaId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
		if (!areaInfo.HasValue)
		{
			return "";
		}
		AreaConfig instance = AreaConfig.Instance;
		Area value = areaInfo.Value;
		string areaLocalName = instance.GetAreaLocalName(value.Title);
		if (string.IsNullOrEmpty(areaLocalName))
		{
			return "";
		}
		AreaConfig instance2 = AreaConfig.Instance;
		value = areaInfo.Value;
		Nullable areaInfo2 = instance2.GetAreaInfo(value.Father);
		if (areaInfo2.HasValue)
		{
			value = areaInfo2.Value;
			if (value.Father != 0)
			{
				value = areaInfo2.Value;
				if (value.Level > 0)
				{
					AreaConfig instance3 = AreaConfig.Instance;
					value = areaInfo2.Value;
					string areaLocalName2 = instance3.GetAreaLocalName(value.Title);
					if (!string.IsNullOrEmpty(areaLocalName2))
					{
						return areaLocalName2 + "-" + areaLocalName;
					}
					return areaLocalName;
				}
			}
		}
		return areaLocalName;
	}

	public static ChronicleModel GetOrCreateInstance()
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
		_Instance = new ChronicleModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ChronicleModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
