using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

namespace Aki.Game.Module.MainLineProgress;

[Model(0)]
public class MainLineProgressModel : ModelBase
{
	private readonly HashSet<int> UnlockedRegionBadgeIds = new HashSet<int>();

	private readonly Dictionary<int, uint> UnlockedPhotoEntries = new Dictionary<int, uint>();

	private ServerStorageMap? TipsRecordStorage;

	private static MainLineProgressModel? _Instance;

	public bool IsTipsRecordStorageReady => TipsRecordStorage != null;

	public static MainLineProgressModel Instance => _Instance;

	protected override bool OnClear()
	{
		UnlockedRegionBadgeIds.Clear();
		UnlockedPhotoEntries.Clear();
		TipsRecordStorage = null;
		return true;
	}

	public void MergePhotoEntries(IEnumerable<(int Id, uint UnlockTime)> entries)
	{
		foreach (var entry in entries)
		{
			CachePhotoEntry(EHandBookTabType.Quest, entry.Id, entry.UnlockTime);
		}
	}

	public bool CachePhotoEntry(EHandBookTabType type, int id, uint unlockTime)
	{
		if (type != EHandBookTabType.Quest || id <= 0 || !UnlockedPhotoEntries.TryAdd(id, unlockTime))
		{
			return false;
		}
		return true;
	}

	public uint GetPhotoUnlockTime(int nodeId)
	{
		return UnlockedPhotoEntries.GetValueOrDefault(nodeId, 0u);
	}

	public bool IsNodeFinished(int nodeId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Nullable nodeConfig = MainLineProgressConfig.Instance.GetNodeConfig(nodeId);
		if (!nodeConfig.HasValue)
		{
			return false;
		}
		HandBookConfig instance = HandBookConfig.Instance;
		PhotographHandBook value = nodeConfig.Value;
		Nullable plotTypeConfig = instance.GetPlotTypeConfig(value.Type);
		int? num;
		if (!plotTypeConfig.HasValue)
		{
			num = null;
		}
		else
		{
			PlotType valueOrDefault = plotTypeConfig.GetValueOrDefault();
			num = valueOrDefault.Type;
		}
		if (num == 7)
		{
			return UnlockedPhotoEntries.ContainsKey(nodeId);
		}
		return false;
	}

	public bool IsMainChapterFinished(int chapterId)
	{
		int[] chapterNodeIds = MainLineProgressConfig.Instance.GetChapterNodeIds(chapterId);
		if (chapterNodeIds.Length == 0)
		{
			return false;
		}
		int[] array = chapterNodeIds;
		foreach (int nodeId in array)
		{
			if (!IsNodeFinished(nodeId))
			{
				return false;
			}
		}
		return true;
	}

	public bool IsRegionFinished(int regionId)
	{
		int[] badgeChapterIds = MainLineProgressConfig.Instance.GetBadgeChapterIds(regionId);
		if (badgeChapterIds.Length == 0)
		{
			return false;
		}
		int[] array = badgeChapterIds;
		foreach (int chapterId in array)
		{
			if (!IsMainChapterFinished(chapterId))
			{
				return false;
			}
		}
		return true;
	}

	public (int Finished, int Total) GetRegionProgress(int regionId, bool isBadge = false)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (isBadge)
		{
			int[] badgeChapterIds = MainLineProgressConfig.Instance.GetBadgeChapterIds(regionId);
			int[] array = badgeChapterIds;
			foreach (int chapterId in array)
			{
				if (IsMainChapterFinished(chapterId))
				{
					num++;
				}
			}
			return (Finished: num, Total: badgeChapterIds.Length);
		}
		IReadOnlyList<MainLineQuest> chaptersByRegionId = MainLineProgressConfig.Instance.GetChaptersByRegionId(regionId);
		foreach (MainLineQuest item in chaptersByRegionId)
		{
			MainLineQuest current = item;
			if (IsMainChapterFinished(current.Id))
			{
				num++;
			}
		}
		return (Finished: num, Total: chaptersByRegionId.Count);
	}

	public (int Finished, int Total) GetChapterProgress(int chapterId)
	{
		int[] chapterNodeIds = MainLineProgressConfig.Instance.GetChapterNodeIds(chapterId);
		int num = 0;
		int[] array = chapterNodeIds;
		foreach (int nodeId in array)
		{
			if (IsNodeFinished(nodeId))
			{
				num++;
			}
		}
		return (Finished: num, Total: chapterNodeIds.Length);
	}

	public int GetAutoScrollPhotoIndex(IReadOnlyList<int> nodeIds)
	{
		int num = -1;
		for (int i = 0; i < nodeIds.Count; i++)
		{
			if (HasPhotoRedDot(nodeIds[i]))
			{
				return i;
			}
			if (num < 0 && !IsNodeFinished(nodeIds[i]))
			{
				num = i;
			}
		}
		if (num < 0)
		{
			if (nodeIds.Count <= 0)
			{
				return -1;
			}
			return 0;
		}
		return num;
	}

	public EMainLineProgressRegionState GetRegionState(int regionId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable regionById = MainLineProgressConfig.Instance.GetRegionById(regionId);
		if (!regionById.HasValue)
		{
			return EMainLineProgressRegionState.None;
		}
		MainLineRegion value = regionById.Value;
		if (value.IsFinalRegion)
		{
			value = regionById.Value;
			if (value.BadgeChapterIdsLength != 0)
			{
				if (!IsRegionFinished(regionId))
				{
					return EMainLineProgressRegionState.Unfinished;
				}
				return EMainLineProgressRegionState.Finished;
			}
		}
		return EMainLineProgressRegionState.Continuing;
	}

	public bool HasPhotoRedDot(int nodeId)
	{
		if (IsNodeFinished(nodeId))
		{
			return !HasRecord(nodeId, EMainLineProgressRecord.PhotoRead);
		}
		return false;
	}

	public bool HasChapterCompleteRedDot(int chapterId)
	{
		if (IsMainChapterFinished(chapterId))
		{
			return !HasRecord(chapterId, EMainLineProgressRecord.ChapterRead);
		}
		return false;
	}

	public bool HasRegionBadgeRedDot(int regionId)
	{
		if (IsBadgeUnlocked(regionId))
		{
			return !HasRecord(regionId, EMainLineProgressRecord.RegionBadgeRead);
		}
		return false;
	}

	public bool NeedPlayRegionBadgeSwitch(int regionId)
	{
		if (IsBadgeUnlocked(regionId))
		{
			return !HasRecord(regionId, EMainLineProgressRecord.RegionBadgeSwitchPlayed);
		}
		return false;
	}

	public bool HasChapterRedDot(int chapterId)
	{
		if (HasChapterCompleteRedDot(chapterId))
		{
			return true;
		}
		int[] chapterNodeIds = MainLineProgressConfig.Instance.GetChapterNodeIds(chapterId);
		foreach (int nodeId in chapterNodeIds)
		{
			if (HasPhotoRedDot(nodeId))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasRegionRedDot(int regionId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (HasRegionBadgeRedDot(regionId))
		{
			return true;
		}
		foreach (MainLineQuest item in MainLineProgressConfig.Instance.GetChaptersByRegionId(regionId))
		{
			MainLineQuest current = item;
			if (HasChapterRedDot(current.Id))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasTerminalRedDot()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		MainLineProgressConfig instance = MainLineProgressConfig.Instance;
		foreach (MainLineRegion allRegion in instance.GetAllRegions())
		{
			MainLineRegion current = allRegion;
			if (HasRegionBadgeRedDot(current.Id))
			{
				return true;
			}
			foreach (MainLineQuest item in instance.GetChaptersByRegionId(current.Id))
			{
				MainLineQuest current2 = item;
				if (HasChapterCompleteRedDot(current2.Id))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool MarkChapterRedDotRead(int chapterId)
	{
		if (TipsRecordStorage == null || !MainLineProgressConfig.Instance.GetChapterById(chapterId).HasValue)
		{
			return false;
		}
		bool result = false;
		int[] chapterNodeIds = MainLineProgressConfig.Instance.GetChapterNodeIds(chapterId);
		foreach (int num in chapterNodeIds)
		{
			if (HasPhotoRedDot(num))
			{
				AddRecord(num, EMainLineProgressRecord.PhotoRead);
				result = true;
			}
		}
		if (HasChapterCompleteRedDot(chapterId))
		{
			AddRecord(chapterId, EMainLineProgressRecord.ChapterRead);
			result = true;
		}
		return result;
	}

	public bool MarkRegionBadgeRedDotRead(int regionId)
	{
		if (TipsRecordStorage == null || !HasRegionBadgeRedDot(regionId))
		{
			return false;
		}
		AddRecord(regionId, EMainLineProgressRecord.RegionBadgeRead);
		return true;
	}

	public void MarkRegionBadgeSwitchPlayed(int regionId)
	{
		if (TipsRecordStorage != null && NeedPlayRegionBadgeSwitch(regionId))
		{
			AddRecord(regionId, EMainLineProgressRecord.RegionBadgeSwitchPlayed);
		}
	}

	public void InitTipsRecordStorage()
	{
		TipsRecordStorage = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)111) as ServerStorageMap;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("available", TipsRecordStorage != null);
		buffer[1] = ("storageInfo", TipsRecordStorage?.Deserialize());
		instance.Info((ELogModule)185, (ELogAuthor)59, "MainLineProgress record storage initialized", (ReadOnlySpan<(string, object)>)buffer);
	}

	private bool HasRecord(int id, EMainLineProgressRecord record)
	{
		return ((uint)(TipsRecordStorage?.Get(id)).GetValueOrDefault() & (uint)record) != 0;
	}

	private void AddRecord(int id, EMainLineProgressRecord record)
	{
		if (TipsRecordStorage != null)
		{
			int valueOrDefault = TipsRecordStorage.Get(id).GetValueOrDefault();
			int num = valueOrDefault | (int)record;
			if (valueOrDefault != num)
			{
				TipsRecordStorage.Set(id, num);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("id", id);
				buffer[1] = ("record", record);
				buffer[2] = ("oldFlags", valueOrDefault);
				buffer[3] = ("newFlags", num);
				instance.Info((ELogModule)185, (ELogAuthor)59, "MainLineProgress record updated locally", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public (List<int> regionIds, List<int> chapterIds) CollectUnplayedTips()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (TipsRecordStorage == null)
		{
			return (regionIds: list, chapterIds: list2);
		}
		foreach (int unlockedRegionBadgeId in UnlockedRegionBadgeIds)
		{
			if (!HasRecord(unlockedRegionBadgeId, EMainLineProgressRecord.RegionBadgeTips))
			{
				list.Add(unlockedRegionBadgeId);
			}
		}
		MainLineProgressConfig instance = MainLineProgressConfig.Instance;
		foreach (MainLineRegion allRegion in instance.GetAllRegions())
		{
			MainLineRegion current2 = allRegion;
			if (current2.Id <= 0)
			{
				continue;
			}
			foreach (MainLineQuest item in instance.GetChaptersByRegionId(current2.Id))
			{
				MainLineQuest current3 = item;
				if (current3.Id > 0 && !HasRecord(current3.Id, EMainLineProgressRecord.ChapterTips) && IsMainChapterFinished(current3.Id))
				{
					list2.Add(current3.Id);
				}
			}
		}
		return (regionIds: list, chapterIds: list2);
	}

	public bool MarkRegionBadgeTip(int regionId)
	{
		if (TipsRecordStorage == null || HasRecord(regionId, EMainLineProgressRecord.RegionBadgeTips))
		{
			return false;
		}
		AddRecord(regionId, EMainLineProgressRecord.RegionBadgeTips);
		return true;
	}

	public int MarkMainShowChaptersAndGetLatest(List<int> chapterIds)
	{
		if (TipsRecordStorage == null)
		{
			return 0;
		}
		int result = 0;
		foreach (int chapterId in chapterIds)
		{
			AddRecord(chapterId, EMainLineProgressRecord.ChapterTips);
			result = chapterId;
		}
		return result;
	}

	public void UpdateServerBadges(IEnumerable<int> unlockedRegionBadgeIds)
	{
		foreach (int unlockedRegionBadgeId in unlockedRegionBadgeIds)
		{
			if (unlockedRegionBadgeId > 0)
			{
				UnlockedRegionBadgeIds.Add(unlockedRegionBadgeId);
			}
		}
	}

	public bool IsBadgeUnlocked(int regionId)
	{
		return UnlockedRegionBadgeIds.Contains(regionId);
	}

	public static MainLineProgressModel GetOrCreateInstance()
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
		_Instance = new MainLineProgressModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MainLineProgressModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
