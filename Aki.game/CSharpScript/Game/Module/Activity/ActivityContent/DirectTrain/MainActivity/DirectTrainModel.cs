using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;

[Model(0)]
public class DirectTrainModel : ModelBase
{
	private readonly Dictionary<int, IDirectTrainSubActivityCache> SubActivityCacheMap = new Dictionary<int, IDirectTrainSubActivityCache>();

	private readonly Dictionary<int, IDirectTrainSubActivityCache> ProSubActivityCacheMap = new Dictionary<int, IDirectTrainSubActivityCache>();

	private int ProMainActivityId;

	private readonly List<int> MainSubActivityIds = new List<int>();

	private readonly List<int> ProSubActivityIds = new List<int>();

	private static DirectTrainModel? _Instance;

	public static DirectTrainModel Instance => _Instance;

	public IReadOnlyList<int> GetMainSubActivityIds()
	{
		return MainSubActivityIds;
	}

	public IReadOnlyList<int> GetProSubActivityIds()
	{
		return ProSubActivityIds;
	}

	public void SetMainSubActivityIds(IReadOnlyList<int>? ids)
	{
		MainSubActivityIds.Clear();
		if (ids != null)
		{
			MainSubActivityIds.AddRange(ids);
		}
	}

	public int GetProMainActivityId()
	{
		return ProMainActivityId;
	}

	public int GetProMainActivityHelpId()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (ProMainActivityId == 0)
		{
			return 0;
		}
		Nullable activityConfig = ActivityConfig.Instance.GetActivityConfig(ProMainActivityId);
		if (!activityConfig.HasValue)
		{
			return 0;
		}
		Activity value = activityConfig.Value;
		return value.HelpId;
	}

	public IDirectTrainSubActivityCache? GetSubActivityCache(int subActivityId)
	{
		if (!SubActivityCacheMap.TryGetValue(subActivityId, out IDirectTrainSubActivityCache value))
		{
			return null;
		}
		return value;
	}

	public IReadOnlyDictionary<int, IDirectTrainSubActivityCache> GetAllSubActivityCaches()
	{
		return SubActivityCacheMap;
	}

	public IReadOnlyDictionary<int, IDirectTrainSubActivityCache> GetAllProSubActivityCaches()
	{
		return ProSubActivityCacheMap;
	}

	public DirectTrainSubActivityViewModel? BuildSubActivityViewModel(int subActivityId)
	{
		if (!SubActivityCacheMap.TryGetValue(subActivityId, out IDirectTrainSubActivityCache value) && !ProSubActivityCacheMap.TryGetValue(subActivityId, out value))
		{
			return null;
		}
		DirectTrainSubActivityViewModel directTrainSubActivityViewModel = new DirectTrainSubActivityViewModel();
		directTrainSubActivityViewModel.LoadConfig(value);
		return directTrainSubActivityViewModel;
	}

	public IReadOnlyList<DirectTrainSubActivityViewModel> BuildSubActivityViewModels(IReadOnlyList<int> subActivityIdOrder, IReadOnlyDictionary<int, IDirectTrainSubActivityCache> cacheSource, int mainActivityId)
	{
		Dictionary<int, int> orderIndex = new Dictionary<int, int>();
		List<DirectTrainSubActivityViewModel> list = new List<DirectTrainSubActivityViewModel>();
		for (int i = 0; i < subActivityIdOrder.Count; i++)
		{
			int key = subActivityIdOrder[i];
			orderIndex[key] = i;
			if (cacheSource.TryGetValue(key, out IDirectTrainSubActivityCache value))
			{
				DirectTrainSubActivityViewModel directTrainSubActivityViewModel = new DirectTrainSubActivityViewModel();
				directTrainSubActivityViewModel.LoadConfig(value);
				directTrainSubActivityViewModel.MainActivityId = mainActivityId;
				list.Add(directTrainSubActivityViewModel);
			}
		}
		list.Sort((DirectTrainSubActivityViewModel a, DirectTrainSubActivityViewModel b) =>
		{
			if (a.IsFinish != b.IsFinish)
			{
				if (!a.IsFinish)
				{
					return -1;
				}
				return 1;
			}
			int num = (orderIndex.TryGetValue(a.SubActivityId, out var value2) ? value2 : int.MaxValue);
			int num2 = (orderIndex.TryGetValue(b.SubActivityId, out var value3) ? value3 : int.MaxValue);
			return num - num2;
		});
		return list;
	}

	public void RefreshSubActivityCache(int subActivityId)
	{
		ActivityBaseData activityBaseData = ActivityModel.Instance?.GetActivityById(subActivityId);
		if (activityBaseData != null)
		{
			IDirectTrainSubActivityCache value = new IDirectTrainSubActivityCache
			{
				Id = subActivityId,
				IsUnLock = activityBaseData.IsUnLock(),
				IsFinish = activityBaseData.FinishShowState,
				InShowTime = activityBaseData.CheckIfInShowTime()
			};
			SubActivityCacheMap[subActivityId] = value;
		}
	}

	public void RefreshProSubActivityCache(int subActivityId)
	{
		ActivityDirectTrainData activityDirectTrainData = ActivityDirectTrainModel.Instance?.GetActivityById(subActivityId);
		if (activityDirectTrainData != null)
		{
			if (ProSubActivityCacheMap.TryGetValue(subActivityId, out IDirectTrainSubActivityCache value))
			{
				value.IsUnLock = activityDirectTrainData.IsUnLock();
				value.IsFinish = activityDirectTrainData.FinishShowState;
				value.InShowTime = activityDirectTrainData.CheckIfInShowTime();
			}
			else if (ProSubActivityIds.Contains(subActivityId))
			{
				ProSubActivityCacheMap[subActivityId] = new IDirectTrainSubActivityCache
				{
					Id = subActivityId,
					IsUnLock = activityDirectTrainData.IsUnLock(),
					IsFinish = activityDirectTrainData.FinishShowState,
					InShowTime = activityDirectTrainData.CheckIfInShowTime()
				};
			}
		}
	}

	public void LoadFromProInfoProto(DirectTrainInfoResponse? proto)
	{
		ProSubActivityCacheMap.Clear();
		ProMainActivityId = 0;
		ProSubActivityIds.Clear();
		if (proto == null)
		{
			return;
		}
		ActivityData mainActivity = proto.MainActivity;
		ProMainActivityId = ((mainActivity != null) ? mainActivity.Id : 0);
		ActivityData mainActivity2 = proto.MainActivity;
		object obj;
		if (mainActivity2 == null)
		{
			obj = null;
		}
		else
		{
			ThroughTrainSummaryActivityData throughTrainSummaryActivityData = mainActivity2.ThroughTrainSummaryActivityData;
			obj = ((throughTrainSummaryActivityData != null) ? throughTrainSummaryActivityData.ActivityIds : null);
		}
		RepeatedField<int> val = (RepeatedField<int>)obj;
		if (val != null)
		{
			ProSubActivityIds.AddRange((IEnumerable<int>)val);
		}
		RepeatedField<ActivityData> val2 = proto.Activitys ?? new RepeatedField<ActivityData>();
		if (val2.Count <= 0)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (ActivityData item in val2)
		{
			int id = item.Id;
			ActivityDirectTrainData activityDirectTrainData = ActivityDirectTrainModel.Instance?.GetActivityById(id);
			IDirectTrainSubActivityCache directTrainSubActivityCache = new IDirectTrainSubActivityCache
			{
				Id = id,
				IsUnLock = (activityDirectTrainData?.IsUnLock() ?? false),
				IsFinish = (activityDirectTrainData?.FinishShowState ?? false),
				InShowTime = (activityDirectTrainData?.CheckIfInShowTime() ?? false)
			};
			ProSubActivityCacheMap[id] = directTrainSubActivityCache;
			list.Add($"子活动{id}: 解锁={directTrainSubActivityCache.IsUnLock}, 完成={directTrainSubActivityCache.IsFinish}, 展示中={directTrainSubActivityCache.InShowTime}");
		}
	}

	private ServerStorageSet? GetFirstCheckSet()
	{
		return ServerStorageModel.Instance.Get((EClientStorageSystemIdType)49) as ServerStorageSet;
	}

	public bool HasUnReadSubActivity()
	{
		foreach (int key in SubActivityCacheMap.Keys)
		{
			if (IsSubActivityRedDotOn(key))
			{
				return true;
			}
		}
		foreach (int key2 in ProSubActivityCacheMap.Keys)
		{
			if (IsSubActivityRedDotOn(key2))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsSubActivityUnRead(int subActivityId)
	{
		ServerStorageSet firstCheckSet = GetFirstCheckSet();
		if (firstCheckSet == null)
		{
			return false;
		}
		return !firstCheckSet.Has(subActivityId);
	}

	public bool IsSubActivityRedDotOn(int subActivityId)
	{
		if (!SubActivityCacheMap.TryGetValue(subActivityId, out IDirectTrainSubActivityCache value) && !ProSubActivityCacheMap.TryGetValue(subActivityId, out value))
		{
			return false;
		}
		if (value.IsFinish || !value.IsUnLock)
		{
			return false;
		}
		return IsSubActivityUnRead(subActivityId);
	}

	public void MarkSubActivityAsRead(int subActivityId)
	{
		if ((SubActivityCacheMap.TryGetValue(subActivityId, out IDirectTrainSubActivityCache value) || ProSubActivityCacheMap.TryGetValue(subActivityId, out value)) && value.IsUnLock)
		{
			ServerStorageSet firstCheckSet = GetFirstCheckSet();
			if (firstCheckSet != null && !firstCheckSet.Has(subActivityId))
			{
				firstCheckSet.Add(subActivityId);
				EventSystem.Instance.Emit(EEventName.ActivityDirectTrainRedDotUpdate, 0);
			}
		}
	}

	public static DirectTrainModel GetOrCreateInstance()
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
		_Instance = new DirectTrainModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DirectTrainModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
