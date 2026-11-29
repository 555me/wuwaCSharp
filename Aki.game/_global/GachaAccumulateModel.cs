using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using Google.Protobuf.Collections;

[Model(0)]
public class GachaAccumulateModel : ModelBase
{
	private readonly Dictionary<int, GachaAccumulateData> AccumulateDataMap = new Dictionary<int, GachaAccumulateData>();

	private readonly Dictionary<int, List<GachaAccumulateData>> GroupIdDataMap = new Dictionary<int, List<GachaAccumulateData>>();

	private static GachaAccumulateModel? _Instance;

	public static GachaAccumulateModel Instance => _Instance;

	protected override bool OnInit()
	{
		AccumulateDataMap.Clear();
		GroupIdDataMap.Clear();
		return true;
	}

	protected override bool OnClear()
	{
		AccumulateDataMap.Clear();
		GroupIdDataMap.Clear();
		return true;
	}

	public bool CheckAccumulateIfNeedRequest(int accumulateId)
	{
		return !AccumulateDataMap.ContainsKey(accumulateId);
	}

	public GachaAccumulateData? GetAccumulateData(int accumulateId)
	{
		if (!AccumulateDataMap.TryGetValue(accumulateId, out GachaAccumulateData value))
		{
			return null;
		}
		return value;
	}

	public GachaAccumulateData[] GetAccumulateDataByGroupId(int groupId)
	{
		if (!GroupIdDataMap.TryGetValue(groupId, out List<GachaAccumulateData> value))
		{
			return Array.Empty<GachaAccumulateData>();
		}
		return value.ToArray();
	}

	public GachaAccumulateData[] GetAllAccumulateData()
	{
		Dictionary<int, GachaAccumulateData>.ValueCollection values = AccumulateDataMap.Values;
		GachaAccumulateData[] array = new GachaAccumulateData[values.Count];
		values.CopyTo(array, 0);
		return array;
	}

	public bool HasAnyClaimable()
	{
		foreach (GachaAccumulateData value in AccumulateDataMap.Values)
		{
			if (value.HasClaimable)
			{
				return true;
			}
		}
		return false;
	}

	public void NotifyDataUpdate(int accumulateId)
	{
		EventSystem.Instance.Emit(EEventName.GachaAccumulateDataUpdate, accumulateId);
	}

	public void UpdateAccumulateInfo(GachaAccumulateInfo protoInfo)
	{
		int gachaAccumulateId = protoInfo.GachaAccumulateId;
		if (gachaAccumulateId == 0)
		{
			Log.Instance.Error((ELogModule)160, (ELogAuthor)28, "[GachaAccumulateModel] AccumulateId 为 0，数据异常", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GachaAccumulateData gachaAccumulateData = new GachaAccumulateData
		{
			AccumulateId = gachaAccumulateId
		};
		GachaAccumulateGroupInfo gachaAccumulateGroupInfo = protoInfo.GachaAccumulateGroupInfo;
		if (gachaAccumulateGroupInfo != null)
		{
			gachaAccumulateData.GroupData = ConvertGroupInfo(gachaAccumulateGroupInfo);
		}
		AccumulateDataMap[gachaAccumulateId] = gachaAccumulateData;
		RemoveFromGroupIdMap(gachaAccumulateId);
		int num = gachaAccumulateData.GroupData?.GroupId ?? 0;
		if (num != 0)
		{
			if (!GroupIdDataMap.TryGetValue(num, out List<GachaAccumulateData> value))
			{
				value = new List<GachaAccumulateData>();
				GroupIdDataMap[num] = value;
			}
			value.Add(gachaAccumulateData);
		}
	}

	private void RemoveFromGroupIdMap(int accumulateId)
	{
		if (!AccumulateDataMap.TryGetValue(accumulateId, out GachaAccumulateData value) || value.GroupData == null)
		{
			return;
		}
		int groupId = value.GroupData.GroupId;
		if (!GroupIdDataMap.TryGetValue(groupId, out List<GachaAccumulateData> value2))
		{
			return;
		}
		for (int i = 0; i < value2.Count; i++)
		{
			if (value2[i].AccumulateId == accumulateId)
			{
				value2.RemoveAt(i);
				break;
			}
		}
	}

	private GachaAccumulateGroupData ConvertGroupInfo(GachaAccumulateGroupInfo protoGroup)
	{
		GachaAccumulateGroupData gachaAccumulateGroupData = new GachaAccumulateGroupData
		{
			GroupId = protoGroup.GroupId,
			CurGachaNum = protoGroup.CurGachaNum
		};
		foreach (GachaAccumulateRewardInfo gachaAccumulateRewardInfo in protoGroup.GachaAccumulateRewardInfos)
		{
			gachaAccumulateGroupData.RewardInfos.Add(ConvertRewardInfo(gachaAccumulateRewardInfo));
		}
		gachaAccumulateGroupData.RewardInfos.Sort((GachaAccumulateRewardData a, GachaAccumulateRewardData b) => a.GachaNum.CompareTo(b.GachaNum));
		return gachaAccumulateGroupData;
	}

	private GachaAccumulateRewardData ConvertRewardInfo(GachaAccumulateRewardInfo protoReward)
	{
		GachaAccumulateRewardData gachaAccumulateRewardData = new GachaAccumulateRewardData
		{
			Id = protoReward.Id,
			GroupId = protoReward.GroupId,
			GachaNum = protoReward.GachaNum,
			Status = (EGachaAccumulateRewardStatus)protoReward.Status,
			IsBigReward = protoReward.IsBigReward,
			CycleCount = protoReward.CycleCount,
			CycleRewardedTimes = protoReward.CycleRewardedTimes,
			IsPreView = protoReward.IsPreView,
			NeedAutoOpenTips = protoReward.NeedAutoOpenTips
		};
		MapField<int, int> rewardContent = protoReward.RewardContent;
		if (rewardContent != null)
		{
			foreach (KeyValuePair<int, int> item in rewardContent)
			{
				gachaAccumulateRewardData.RewardContent[item.Key] = item.Value;
			}
		}
		return gachaAccumulateRewardData;
	}

	public bool IfGachaAccumulateNeedAutoOpenTips(int accumulateId)
	{
		if (accumulateId == 0)
		{
			return false;
		}
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)44) as ServerStorageSet;
		ProtoGachaInfo[] gachaInfoArray = GachaModel.Instance.GachaInfoArray;
		foreach (ProtoGachaInfo protoGachaInfo in gachaInfoArray)
		{
			if (protoGachaInfo.GachaAccumulateId == accumulateId && !serverStorageSet.Has(protoGachaInfo.Id))
			{
				return true;
			}
		}
		return false;
	}

	public void SaveGachaAccumulateAutoOpenTips(int accumulateId)
	{
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)44) as ServerStorageSet;
		ProtoGachaInfo[] gachaInfoArray = GachaModel.Instance.GachaInfoArray;
		foreach (ProtoGachaInfo protoGachaInfo in gachaInfoArray)
		{
			if (protoGachaInfo.GachaAccumulateId == accumulateId && !serverStorageSet.Has(protoGachaInfo.Id))
			{
				serverStorageSet.Add(protoGachaInfo.Id);
			}
		}
	}

	public bool IfGachaAccumulateNeedAutoOpenTipsByReward(int accumulateId)
	{
		if (accumulateId == 0)
		{
			return false;
		}
		GachaAccumulateData accumulateData = GetAccumulateData(accumulateId);
		if (accumulateData?.GroupData == null)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		bool result = false;
		foreach (GachaAccumulateRewardData rewardInfo in accumulateData.GroupData.RewardInfos)
		{
			if (rewardInfo.NeedAutoOpenTips && accumulateData.CurGachaNum >= rewardInfo.GachaNum)
			{
				hashSet.Add(rewardInfo.Id);
				if (rewardInfo.Status != EGachaAccumulateRewardStatus.Claimed)
				{
					result = true;
				}
			}
		}
		Dictionary<int, HashSet<int>> dictionary = LocalStorage.GetPlayer<Dictionary<int, HashSet<int>>>(ELocalStoragePlayerKey.GachaAccumulateAutoOpenReward) ?? new Dictionary<int, HashSet<int>>();
		dictionary.TryGetValue(accumulateId, out var value);
		if (hashSet.Count == 0)
		{
			return false;
		}
		if (value != null && hashSet.SetEquals(value))
		{
			return false;
		}
		dictionary[accumulateId] = hashSet;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.GachaAccumulateAutoOpenReward, dictionary);
		return result;
	}

	public static GachaAccumulateModel GetOrCreateInstance()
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
		_Instance = new GachaAccumulateModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GachaAccumulateModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
