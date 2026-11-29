using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpData : ActivityBaseData
{
	public readonly List<TotalTopUpRewardData> RewardDataList = new List<TotalTopUpRewardData>();

	public readonly Dictionary<int, TotalTopUpRewardData> RewardDataMap = new Dictionary<int, TotalTopUpRewardData>();

	public readonly TotalTopUpProgressData ProgressData = new TotalTopUpProgressData();

	public readonly Dictionary<int, int> GoodsScoreMap = new Dictionary<int, int>();

	public readonly Dictionary<int, int> RechargeItemMap = new Dictionary<int, int>();

	public TotalTopUpPageViewModel PageViewModel = new TotalTopUpPageViewModel();

	public Nullable ViewConfig;

	public bool HasRequestedScoreInfo;

	public override bool RedPointShowState
	{
		get
		{
			foreach (TotalTopUpRewardData rewardData in RewardDataList)
			{
				if (rewardData.State == ETotalTopUpRewardState.CanClaim)
				{
					return true;
				}
			}
			return false;
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		TotalTopUpActivityInfo val = ((data != null) ? data.TotalTopUpActivityInfo : null);
		if (val != null)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Score", val.Score);
			buffer[1] = ("Json", val);
			TotalTopUpUtil.Debug("活动数据Phrase", buffer);
			ProgressData.SetScore(val.Score);
			UpdateReward((IEnumerable<TotalTopUpRewardInfo>)val.TotalTopUpRewardInfos);
			EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, Id);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public void InitData(TotalTopUpActivityInfo info, int activityId)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<TotalTopUpRewardInfo> val = ((info != null) ? info.TotalTopUpRewardInfos : null);
		ProgressData.Reset();
		RewardDataMap.Clear();
		RewardDataList.Clear();
		for (int i = 0; i < val.Count; i++)
		{
			TotalTopUpRewardInfo val2 = val[i];
			TotalTopUpRewardData totalTopUpRewardData = new TotalTopUpRewardData();
			Nullable rewardConfigById = TotalTopUpConfig.Instance.GetRewardConfigById(val2.Id);
			totalTopUpRewardData.Id = val2.Id;
			totalTopUpRewardData.Score = val2.Score;
			totalTopUpRewardData.State = (ETotalTopUpRewardState)val2.Status;
			MapField<int, int> rewardContent = val2.RewardContent;
			totalTopUpRewardData.ItemMap.Clear();
			if (rewardContent != null)
			{
				foreach (KeyValuePair<int, int> item2 in rewardContent)
				{
					totalTopUpRewardData.ItemMap[item2.Key] = item2.Value;
				}
			}
			object obj;
			TotalTopUpReward val3;
			if (!rewardConfigById.HasValue)
			{
				obj = null;
			}
			else
			{
				val3 = rewardConfigById.GetValueOrDefault();
				obj = val3.GetPreviewButtonRegistryArray();
			}
			if (obj == null)
			{
				obj = Array.Empty<int>();
			}
			int[] array = (int[])obj;
			totalTopUpRewardData.PreviewButtonRegistry.Clear();
			int[] array2 = array;
			foreach (int item in array2)
			{
				totalTopUpRewardData.PreviewButtonRegistry.Add(item);
			}
			List<int> list = SortRewardItemIds(totalTopUpRewardData.ItemMap, array);
			totalTopUpRewardData.ItemIdList.Clear();
			foreach (int item3 in list)
			{
				totalTopUpRewardData.ItemIdList.Add(item3);
			}
			int num = (totalTopUpRewardData.FirstItemId = ((totalTopUpRewardData.ItemIdList.Count > 0) ? totalTopUpRewardData.ItemIdList[0] : 0));
			totalTopUpRewardData.FirstItemCount = ((num != 0) ? (totalTopUpRewardData.ItemMap.TryGetValue(num, out var value) ? value : 0) : 0);
			int num2;
			if (!rewardConfigById.HasValue)
			{
				num2 = 0;
			}
			else
			{
				val3 = rewardConfigById.Value;
				num2 = val3.PreviewFunction;
			}
			switch ((ETotalTopUpPreviewFunction)num2)
			{
			case ETotalTopUpPreviewFunction.RolePreview:
			case ETotalTopUpPreviewFunction.Role37:
				totalTopUpRewardData.TotalTopUpRolePackageData = TotalTopUpRolePackageData.TryParsePackageData(totalTopUpRewardData.FirstItemId);
				break;
			case ETotalTopUpPreviewFunction.WeaponPreview:
			case ETotalTopUpPreviewFunction.Weapon37:
				totalTopUpRewardData.TotalTopUpWeaponPackageData = TotalTopUpWeaponPackageData.TryParseWeaponPackageData(totalTopUpRewardData.FirstItemId);
				break;
			}
			RewardDataList.Add(totalTopUpRewardData);
			RewardDataMap[totalTopUpRewardData.Id] = totalTopUpRewardData;
		}
		RewardDataList.Sort((TotalTopUpRewardData a, TotalTopUpRewardData b) => a.Score - b.Score);
		TotalTopUpRewardData totalTopUpRewardData2 = ((RewardDataList.Count > 0) ? RewardDataList[0] : null);
		if (totalTopUpRewardData2 == null || totalTopUpRewardData2.Score != 0)
		{
			TotalTopUpUtil.Error("First reward is not appropriate", default(ReadOnlySpan<(string, object)>));
		}
		for (int num3 = 1; num3 < RewardDataList.Count; num3++)
		{
			int score = RewardDataList[num3].Score;
			ProgressData.PushLevel(score);
		}
		ProgressData.SortLevel();
		ProgressData.SetScore(info.Score);
		PageViewModel.InitData(this, activityId);
		ViewConfig = TotalTopUpConfig.Instance.GetViewConfigByActivityId(activityId);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void UpdateReward(IEnumerable<TotalTopUpRewardInfo> rewardInfoList)
	{
		TotalTopUpUtil.Debug("更新奖励状态", default(ReadOnlySpan<(string, object)>));
		foreach (TotalTopUpRewardInfo rewardInfo in rewardInfoList)
		{
			if (!RewardDataMap.TryGetValue(rewardInfo.Id, out TotalTopUpRewardData value))
			{
				TotalTopUpUtil.Error("更新领奖时，奖励数据不存在", ("RewardId", (object)rewardInfo.Id));
			}
			else
			{
				value.State = (ETotalTopUpRewardState)rewardInfo.Status;
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void UpdateGoodsScore(IEnumerable<TotalTopUpScoreInfo> infoList)
	{
		GoodsScoreMap.Clear();
		RechargeItemMap.Clear();
		foreach (TotalTopUpScoreInfo info in infoList)
		{
			if (info.Type == 0)
			{
				RechargeItemMap[info.GoodsId] = info.Score;
			}
			else
			{
				GoodsScoreMap[info.GoodsId] = info.Score;
			}
		}
		List<string> list = new List<string>();
		foreach (int key in GoodsScoreMap.Keys)
		{
			GoodsScoreMap.TryGetValue(key, out var value);
			list.Add("[" + key + ":" + value + "]");
		}
		TotalTopUpUtil.Debug("更新GoodsScoreMap", ("Content", (object)string.Join(",", list)));
		List<string> list2 = new List<string>();
		foreach (int key2 in RechargeItemMap.Keys)
		{
			RechargeItemMap.TryGetValue(key2, out var value2);
			list2.Add("[" + key2 + ":" + value2 + "]");
		}
		TotalTopUpUtil.Debug("更新RechargeItemMap", ("Content", (object)string.Join(",", list2)));
	}

	private static List<int> SortRewardItemIds(Dictionary<int, int> itemMap, int[] order)
	{
		List<int> list = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int num in order)
		{
			if (itemMap.ContainsKey(num) && !hashSet.Contains(num))
			{
				list.Add(num);
				hashSet.Add(num);
			}
		}
		List<int> list2 = new List<int>();
		foreach (int key in itemMap.Keys)
		{
			if (!hashSet.Contains(key))
			{
				list2.Add(key);
			}
		}
		list2.Sort((int a, int b) => a - b);
		foreach (int item in list2)
		{
			list.Add(item);
		}
		return list;
	}
}
