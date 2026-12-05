using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Reward;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LinkageReward;

public class LinkageRewardActivityController : ActivityControllerBase
{
	private static LinkageRewardActivityController? _Instance;

	public static LinkageRewardActivityController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityCyberWelfare";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new LinkageRewardActivitySubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new LinkageRewardActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public static void ClaimAllRewardsByController(int activityId, int fallbackId, LinkageCheckInType fallbackType, Action? onFinished = null)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		LinkageRewardActivityData activityData = GetActivityData(activityId);
		if (activityData == null)
		{
			GetRewardById(activityId, fallbackId, fallbackType, new int[1] { fallbackId }, (bool _) =>
			{
				onFinished?.Invoke();
			});
			return;
		}
		LinkageCheckInType val = (LinkageCheckInType)1;
		LinkageCheckInType normalType = (LinkageCheckInType)0;
		int[] unlockUnclaimedRewardIds = activityData.GetUnlockUnclaimedRewardIds(val);
		int[] normalIds = activityData.GetUnlockUnclaimedRewardIds(normalType);
		List<RewardItemData> keepPreviewRewards = BuildPreviewRewardItems(unlockUnclaimedRewardIds, val);
		List<RewardItemData> normalPreviewRewards = BuildPreviewRewardItems(normalIds, normalType);
		if (unlockUnclaimedRewardIds.Length != 0 && normalIds.Length != 0)
		{
			List<RewardItemData> mergedRewards = new List<RewardItemData>();
			GetRewardById(activityId, unlockUnclaimedRewardIds[0], val, unlockUnclaimedRewardIds, (bool isKeepSuccess) =>
			{
				//IL_004d: Unknown result type (might be due to invalid IL or missing references)
				if (!isKeepSuccess)
				{
					onFinished?.Invoke();
				}
				else
				{
					mergedRewards.AddRange(keepPreviewRewards);
					GetRewardById(activityId, normalIds[0], normalType, normalIds, (bool isNormalSuccess) =>
					{
						if (isNormalSuccess)
						{
							mergedRewards.AddRange(normalPreviewRewards);
						}
						OpenMergedRewardView(MergeRewardItems(mergedRewards));
						onFinished?.Invoke();
					});
				}
			});
		}
		else if (unlockUnclaimedRewardIds.Length != 0)
		{
			GetRewardById(activityId, unlockUnclaimedRewardIds[0], val, unlockUnclaimedRewardIds, (bool isSuccess) =>
			{
				if (isSuccess)
				{
					OpenMergedRewardView(keepPreviewRewards);
				}
				onFinished?.Invoke();
			});
		}
		else if (normalIds.Length != 0)
		{
			GetRewardById(activityId, normalIds[0], normalType, normalIds, (bool isSuccess) =>
			{
				if (isSuccess)
				{
					OpenMergedRewardView(normalPreviewRewards);
				}
				onFinished?.Invoke();
			});
		}
		else
		{
			GetRewardById(activityId, fallbackId, fallbackType, new int[1] { fallbackId }, (bool _) =>
			{
				onFinished?.Invoke();
			});
		}
	}

	public static void GetRewardById(int activityId, int id, LinkageCheckInType linkageCheckInType, int[]? rewardIds = null, Action<bool>? onResponse = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		LinkageCheckInRewardRequest val = LinkageCheckInRewardRequest.Create();
		int[] taskIds = ((rewardIds != null && rewardIds.Length != 0) ? rewardIds : new int[1] { id });
		val.TaskIds.AddRange((IEnumerable<int>)taskIds);
		val.Type = linkageCheckInType;
		LinkageRewardActivityData activityData = ActivityModel.Instance.GetActivityById(activityId) as LinkageRewardActivityData;
		activityData?.SetRewardsToGotState(taskIds, linkageCheckInType);
		Net.Instance.Call((ERequestMessageId)17237, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Invalid comparison between Unknown and I4
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			LinkageCheckInRewardResponse val2 = (LinkageCheckInRewardResponse)msg;
			bool flag = val2 != null && (int)val2.ErrorCode == 0;
			if (!flag)
			{
				activityData?.RevertOptimisticClaimReward(taskIds, linkageCheckInType);
				if (val2 != null)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19375);
				}
			}
			onResponse?.Invoke(flag);
		}), 0);
	}

	private static LinkageRewardActivityData? GetActivityData(int activityId)
	{
		return ActivityModel.Instance.GetActivityById(activityId) as LinkageRewardActivityData;
	}

	private static List<RewardItemData> BuildPreviewRewardItems(IReadOnlyList<int> rewardIds, LinkageCheckInType linkageType)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, RewardItemData> dictionary = new Dictionary<string, RewardItemData>();
		foreach (int rewardId in rewardIds)
		{
			Nullable byId = LinkageRewardActivityConfig.Instance.GetById(rewardId);
			if (!byId.HasValue)
			{
				continue;
			}
			LinkageReward value;
			int num;
			if ((int)linkageType != 1)
			{
				value = byId.Value;
				num = value.DropId;
			}
			else
			{
				value = byId.Value;
				if (value.KeepDropId <= 0)
				{
					value = byId.Value;
					num = value.DropId;
				}
				else
				{
					value = byId.Value;
					num = value.KeepDropId;
				}
			}
			int num2 = num;
			if (num2 <= 0)
			{
				continue;
			}
			foreach (TItem dropPackagePreviewItem in RewardConfig.Instance.GetDropPackagePreviewItemList(num2))
			{
				int itemId = dropPackagePreviewItem.ItemData.ItemId;
				int incId = dropPackagePreviewItem.ItemData.IncId;
				string key = $"{itemId}";
				if (dictionary.TryGetValue(key, out var value2))
				{
					value2.Count += dropPackagePreviewItem.Count;
				}
				else
				{
					dictionary[key] = new RewardItemData(itemId, dropPackagePreviewItem.Count, incId);
				}
			}
		}
		return new List<RewardItemData>(dictionary.Values);
	}

	private static void OpenMergedRewardView(List<RewardItemData> rewardItems)
	{
		if (rewardItems.Count > 0)
		{
			ItemRewardController.Instance.OpenCommonRewardView(1009, rewardItems);
		}
	}

	private static List<RewardItemData> MergeRewardItems(IReadOnlyList<RewardItemData> rewardItems)
	{
		Dictionary<int, RewardItemData> dictionary = new Dictionary<int, RewardItemData>();
		foreach (RewardItemData rewardItem in rewardItems)
		{
			int configId = rewardItem.ConfigId;
			if (dictionary.TryGetValue(configId, out var value))
			{
				value.Count += rewardItem.Count;
			}
			else
			{
				dictionary[configId] = new RewardItemData(configId, rewardItem.Count, rewardItem.UniqueId);
			}
		}
		return new List<RewardItemData>(dictionary.Values);
	}

	public static LinkageRewardActivityController GetOrCreateInstance()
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
		_Instance = new LinkageRewardActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LinkageRewardActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
