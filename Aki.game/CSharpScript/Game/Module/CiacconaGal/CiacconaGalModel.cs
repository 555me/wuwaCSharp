using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.CiacconaGal;

[Model(0)]
public class CiacconaGalModel : ModelBase
{
	private readonly Dictionary<Type, Dictionary<int, object>> DataMap = new Dictionary<Type, Dictionary<int, object>>();

	private readonly List<CiacconaGalStepData> CurStepDataList = new List<CiacconaGalStepData>();

	private CiacconaGalActivityData? ActivityDataInternal;

	public int DataUpdateMask;

	public bool IsCurStepDataListDirty;

	private static CiacconaGalModel? _Instance;

	public CiacconaGalActivityData? ActivityData => ActivityDataInternal ?? GetActivityDataById(104800001);

	public static CiacconaGalModel Instance => _Instance;

	protected override bool OnClear()
	{
		IsCurStepDataListDirty = false;
		DataUpdateMask = 0;
		DataMap.Clear();
		CurStepDataList.Clear();
		ActivityDataInternal = null;
		return true;
	}

	private TData? GetOrCreateData<TData, TConfig>(int id, Func<TConfig, TData> ctor) where TData : class where TConfig : struct
	{
		TConfig? val = null;
		Type typeFromHandle = typeof(TData);
		if (typeFromHandle == typeof(CiacconaGalChapterData))
		{
			val = ConfigCiacconaGalChapterById.GetConfig(id, true) as TConfig?;
		}
		else if (typeFromHandle == typeof(CiacconaGalEndingData))
		{
			val = ConfigCiacconaGalEndingById.GetConfig(id, true) as TConfig?;
		}
		else if (typeFromHandle == typeof(CiacconaGalSubEndingData))
		{
			val = ConfigCiacconaGalSubEndingById.GetConfig(id, true) as TConfig?;
		}
		else if (typeFromHandle == typeof(CiacconaGalStepData))
		{
			val = ConfigCiacconaGalStepById.GetConfig(id, true) as TConfig?;
		}
		else if (typeFromHandle == typeof(CiacconaGalChoiceData))
		{
			val = ConfigCiacconaGalChoiceById.GetConfig(id, true) as TConfig?;
		}
		else if (typeFromHandle == typeof(CiacconaGalChapterSlotData))
		{
			val = ConfigCiacconaChapterSlotById.GetConfig(id, true) as TConfig?;
		}
		else if (typeFromHandle == typeof(CiacconaGalActivityData))
		{
			val = ConfigCiacconaActivityConfigById.GetConfig(id, true) as TConfig?;
		}
		else if (typeFromHandle == typeof(CiacconaGalRewardData))
		{
			val = ConfigCiacconaActivityRewardById.GetConfig(id, true) as TConfig?;
		}
		if (!val.HasValue)
		{
			return null;
		}
		if (!DataMap.TryGetValue(typeFromHandle, out Dictionary<int, object> value))
		{
			value = new Dictionary<int, object>();
			DataMap.Add(typeFromHandle, value);
		}
		if (!value.TryGetValue(id, out var value2))
		{
			value2 = ctor(val.Value);
			value.Add(id, value2);
		}
		return value2 as TData;
	}

	public void UpdateByServerActivityData(ActivityData data, int activityId)
	{
		CiacconaActivityPbData ciacconaActivityPbData = data.CiacconaActivityPbData;
		if (ciacconaActivityPbData == null)
		{
			Log.Instance.Error((ELogModule)268, (ELogAuthor)75, "夏空活动服务器数据异常", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UpdateAllChapterData((IReadOnlyList<CiacconaChapterPbData>)ciacconaActivityPbData.ChapterDatas);
		UpdateAllEndingData((IReadOnlyList<CiacconaActivityResultPbData>)ciacconaActivityPbData.ActivityResultDatas);
		UpdateProgressRewardData((IReadOnlyList<CiacconaScheduleRewardPbData>)ciacconaActivityPbData.ScheduleRewardDatas);
		ActivityDataInternal = GetActivityDataById(activityId);
		ActivityDataInternal.UpdateByServerData(ciacconaActivityPbData);
		ActivityDataInternal.UpdateEndTime(data.EndShowTime);
		DataUpdateMask = -1;
	}

	public void UpdateAllChapterData(IReadOnlyList<CiacconaChapterPbData> dataList)
	{
		foreach (CiacconaChapterPbData data in dataList)
		{
			GetChapterDataById(data.CharacterId).UpdateByServerData(data);
			foreach (CiacconaChapterChoicePbData choiceData in data.ChoiceDatas)
			{
				GetChoiceDataById(choiceData.ChoiceId).UpdateByServerData(data);
			}
			foreach (CiacconaChapterResultPbData resultData in data.ResultDatas)
			{
				GetSubEndingDataById(resultData.ResultId).UpdateByServerData(resultData);
			}
		}
		DataUpdateMask |= 1;
	}

	public void UpdateAllEndingData(IReadOnlyList<CiacconaActivityResultPbData> dataList)
	{
		foreach (CiacconaActivityResultPbData data in dataList)
		{
			GetEndingDataById(data.ResultId).UpdateByServerData(data);
		}
		DataUpdateMask |= 8;
	}

	public void UpdateProgressRewardData(IReadOnlyList<CiacconaScheduleRewardPbData> dataList)
	{
		foreach (CiacconaScheduleRewardPbData data in dataList)
		{
			GetRewardDataById(data.RewardId).UpdateByServerData(data);
		}
		DataUpdateMask |= 4;
	}

	public void UpdateInspirationData(CiacconaInspirationPbData? data)
	{
		if (data != null)
		{
			ActivityDataInternal?.UpdateInspirationData(data);
			DataUpdateMask |= 2;
		}
	}

	public void UpdateActivityState(CiacconaActivityStateUnlockUpdateNotify data)
	{
		ActivityDataInternal?.UpdateState(data);
		DataUpdateMask |= 16;
	}

	public CiacconaGalChapterData? GetChapterDataById(int id)
	{
		return GetOrCreateData<CiacconaGalChapterData, CiacconaGalChapter>(id, (Func<CiacconaGalChapter, CiacconaGalChapterData>)((CiacconaGalChapter config) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return new CiacconaGalChapterData(config);
		}));
	}

	public CiacconaGalChoiceData? GetChoiceDataById(int id)
	{
		return GetOrCreateData<CiacconaGalChoiceData, CiacconaGalChoice>(id, (Func<CiacconaGalChoice, CiacconaGalChoiceData>)((CiacconaGalChoice config) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return new CiacconaGalChoiceData(config);
		}));
	}

	public CiacconaGalEndingData? GetEndingDataById(int id)
	{
		return GetOrCreateData<CiacconaGalEndingData, CiacconaGalEnding>(id, (Func<CiacconaGalEnding, CiacconaGalEndingData>)((CiacconaGalEnding config) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return new CiacconaGalEndingData(config);
		}));
	}

	public CiacconaGalStepData? GetStepDataById(int id)
	{
		return GetOrCreateData<CiacconaGalStepData, CiacconaGalStep>(id, (Func<CiacconaGalStep, CiacconaGalStepData>)((CiacconaGalStep config) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return new CiacconaGalStepData(config);
		}));
	}

	public CiacconaGalEndingData[] GetAllEndingDataList()
	{
		return NoLinq.SelectToArray<CiacconaGalEnding, CiacconaGalEndingData>((IEnumerable<CiacconaGalEnding>)ConfigCiacconaGalEndingAll.GetConfigList(true), (Func<CiacconaGalEnding, CiacconaGalEndingData>)((CiacconaGalEnding cfg) => GetOrCreateData<CiacconaGalEndingData, CiacconaGalEnding>(cfg.Id, (Func<CiacconaGalEnding, CiacconaGalEndingData>)((CiacconaGalEnding config) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return new CiacconaGalEndingData(config);
		}))));
	}

	public CiacconaGalSubEndingData? GetSubEndingDataById(int id)
	{
		return GetOrCreateData<CiacconaGalSubEndingData, CiacconaGalSubEnding>(id, (Func<CiacconaGalSubEnding, CiacconaGalSubEndingData>)((CiacconaGalSubEnding config) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return new CiacconaGalSubEndingData(config);
		}));
	}

	public CiacconaGalChapterSlotData? GetChapterSlotDataById(int id)
	{
		return GetOrCreateData<CiacconaGalChapterSlotData, CiacconaChapterSlot>(id, (Func<CiacconaChapterSlot, CiacconaGalChapterSlotData>)((CiacconaChapterSlot config) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return new CiacconaGalChapterSlotData(config);
		}));
	}

	public CiacconaGalActivityData? GetActivityDataById(int id)
	{
		return GetOrCreateData<CiacconaGalActivityData, CiacconaActivityConfig>(id, (Func<CiacconaActivityConfig, CiacconaGalActivityData>)((CiacconaActivityConfig config) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return new CiacconaGalActivityData(config);
		}));
	}

	public CiacconaGalRewardData? GetRewardDataById(int id)
	{
		return GetOrCreateData<CiacconaGalRewardData, CiacconaActivityReward>(id, (Func<CiacconaActivityReward, CiacconaGalRewardData>)((CiacconaActivityReward config) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return new CiacconaGalRewardData(config);
		}));
	}

	public CiacconaGalRewardData[] GetAllRewardDataByActivityId(int activityId)
	{
		return NoLinq.WhereSelectToArray<CiacconaActivityReward, CiacconaGalRewardData>((IEnumerable<CiacconaActivityReward>)ConfigCiacconaActivityRewardAll.GetConfigList(true), (Func<CiacconaActivityReward, bool>)((CiacconaActivityReward cfg) => cfg.ActivityId == activityId), (Func<CiacconaActivityReward, CiacconaGalRewardData>)((CiacconaActivityReward cfg) => GetOrCreateData<CiacconaGalRewardData, CiacconaActivityReward>(cfg.Id, (Func<CiacconaActivityReward, CiacconaGalRewardData>)((CiacconaActivityReward config) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return new CiacconaGalRewardData(config);
		}))));
	}

	public CiacconaGalChapterData? GetChapterDataBySubEndingId(int subEndingId)
	{
		if (ActivityData == null)
		{
			return null;
		}
		int[] slotIds = ActivityData.SlotIds;
		foreach (int id in slotIds)
		{
			CiacconaGalChapterSlotData chapterSlotDataById = GetChapterSlotDataById(id);
			CiacconaGalChapterData chapterDataById = GetChapterDataById(chapterSlotDataById.ChapterId);
			if (Array.IndexOf(chapterDataById.SubEndingIds, subEndingId) >= 0)
			{
				return chapterDataById;
			}
		}
		return null;
	}

	public List<CiacconaGalChapterData>? GetAllChapterData()
	{
		if (ActivityData == null)
		{
			return null;
		}
		int[] slotIds = ActivityData.SlotIds;
		List<CiacconaGalChapterData> list = new List<CiacconaGalChapterData>();
		int[] array = slotIds;
		foreach (int id in array)
		{
			CiacconaGalChapterSlotData chapterSlotDataById = GetChapterSlotDataById(id);
			list.Add(GetChapterDataById(chapterSlotDataById.ChapterId));
		}
		return list;
	}

	public bool HasAnyProgressReward()
	{
		CiacconaGalRewardData[] allRewardDataByActivityId = GetAllRewardDataByActivityId(ActivityData.Id);
		foreach (CiacconaGalRewardData ciacconaGalRewardData in allRewardDataByActivityId)
		{
			if (ciacconaGalRewardData.CanReceive && !ciacconaGalRewardData.IsReceived)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnyEndingReward()
	{
		CiacconaGalEndingData[] allEndingDataList = GetAllEndingDataList();
		foreach (CiacconaGalEndingData ciacconaGalEndingData in allEndingDataList)
		{
			if (ciacconaGalEndingData.IsFinished && !ciacconaGalEndingData.IsRewarded)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnySubEndingReward()
	{
		int[] slotIds = ActivityData.SlotIds;
		foreach (int id in slotIds)
		{
			CiacconaGalChapterSlotData chapterSlotDataById = GetChapterSlotDataById(id);
			int[] subEndingIds = GetChapterDataById(chapterSlotDataById.ChapterId).SubEndingIds;
			foreach (int id2 in subEndingIds)
			{
				CiacconaGalSubEndingData subEndingDataById = GetSubEndingDataById(id2);
				if (subEndingDataById.IsFinished && !subEndingDataById.IsRewarded)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool HasAnySubEndingRewardByChapterId(int chapterId)
	{
		int[] subEndingIds = GetChapterDataById(chapterId).SubEndingIds;
		foreach (int id in subEndingIds)
		{
			CiacconaGalSubEndingData subEndingDataById = GetSubEndingDataById(id);
			if (subEndingDataById.IsFinished && !subEndingDataById.IsRewarded)
			{
				return true;
			}
		}
		return false;
	}

	public (int, int) GetEndingProgress()
	{
		CiacconaGalEndingData[] allEndingDataList = GetAllEndingDataList();
		int num = 0;
		CiacconaGalEndingData[] array = allEndingDataList;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].IsFinished)
			{
				num++;
			}
		}
		return (num, allEndingDataList.Length);
	}

	public bool HasAllRewardReceived()
	{
		CiacconaGalEndingData[] allEndingDataList = GetAllEndingDataList();
		for (int i = 0; i < allEndingDataList.Length; i++)
		{
			if (!allEndingDataList[i].IsRewarded)
			{
				return false;
			}
		}
		int[] slotIds = ActivityData.SlotIds;
		foreach (int id in slotIds)
		{
			CiacconaGalChapterSlotData chapterSlotDataById = GetChapterSlotDataById(id);
			int[] subEndingIds = GetChapterDataById(chapterSlotDataById.ChapterId).SubEndingIds;
			foreach (int id2 in subEndingIds)
			{
				if (!GetSubEndingDataById(id2).IsRewarded)
				{
					return false;
				}
			}
		}
		return true;
	}

	public (int, int) GetSubEndingProgress()
	{
		int[] slotIds = ActivityData.SlotIds;
		int num = 0;
		int num2 = 0;
		int[] array = slotIds;
		foreach (int id in array)
		{
			CiacconaGalChapterSlotData chapterSlotDataById = GetChapterSlotDataById(id);
			int[] subEndingIds = GetChapterDataById(chapterSlotDataById.ChapterId).SubEndingIds;
			foreach (int id2 in subEndingIds)
			{
				CiacconaGalSubEndingData? subEndingDataById = GetSubEndingDataById(id2);
				num2++;
				if (subEndingDataById.IsFinished)
				{
					num++;
				}
			}
		}
		return (num, num2);
	}

	public (int, int) GetProgressRewardProgress()
	{
		CiacconaGalRewardData[] allRewardDataByActivityId = GetAllRewardDataByActivityId(ActivityData.Id);
		int num = 0;
		CiacconaGalRewardData[] array = allRewardDataByActivityId;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].CanReceive)
			{
				num++;
			}
		}
		return (num, allRewardDataByActivityId.Length);
	}

	public CiacconaGalStepData[] GetCurStepDataList()
	{
		return CurStepDataList.ToArray();
	}

	public bool TryPushCurStepDataById(int id)
	{
		CiacconaGalStepData stepDataById = GetStepDataById(id);
		if (stepDataById != null)
		{
			PushCurStepData(stepDataById);
			return true;
		}
		return false;
	}

	public void PushCurStepData(CiacconaGalStepData stepData)
	{
		IsCurStepDataListDirty = true;
		CurStepDataList.Add(stepData);
	}

	public CiacconaGalStepData? PopCurStepData()
	{
		IsCurStepDataListDirty = true;
		if (CurStepDataList.Count > 0)
		{
			CiacconaGalStepData result = CurStepDataList[CurStepDataList.Count - 1];
			CurStepDataList.RemoveAt(CurStepDataList.Count - 1);
			return result;
		}
		return null;
	}

	public void ClearCurStepData()
	{
		IsCurStepDataListDirty = true;
		CurStepDataList.Clear();
	}

	public static CiacconaGalModel GetOrCreateInstance()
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
		_Instance = new CiacconaGalModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CiacconaGalModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
