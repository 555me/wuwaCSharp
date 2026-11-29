using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

public class ActivityEncircleController : ActivityControllerBase
{
	public int ActivityId;

	private static ActivityEncircleController? _Instance;

	public static ActivityEncircleController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)16326, (Action<IMessage, CallbackStatus>)OnEncircleChallengeUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)16326);
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityEncircleMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityEncircleSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new ActivityEncircleData();
	}

	public ActivityEncircleData? GetEncircleData()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)79);
		ActivityEncircleData result = null;
		if (currentActivitiesByType.Count != 0)
		{
			result = currentActivitiesByType[0] as ActivityEncircleData;
		}
		return result;
	}

	public RewardData<IEncircleRewardInfo> BuildRewardData(List<RewardItemData> rewardItemDataList)
	{
		int currentChallengeId = EncirclePlayLevelController.Instance.GetCurrentChallengeId();
		ActivityEncircleData encircleData = GetEncircleData();
		return new RewardData<IEncircleRewardInfo>(new EncircleRewardInfo
		{
			IsSuccess = true,
			Score = EncirclePlayLevelController.Instance.GetTotalRound(),
			RecordScore = (encircleData?.GetChallengeRecord(currentChallengeId) ?? 0),
			CommonItems = rewardItemDataList,
			Type = ERewardInfoType.Explore,
			ViewName = EUiViewName.EncircleResultView
		});
	}

	public bool GetRedPointShow()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int activityId = ActivityId;
		IReadOnlyList<EncircleChallengeGroup> encircleGroups = ActivityEncircleConfig.Instance.GetEncircleGroups(activityId);
		if (encircleGroups == null)
		{
			return false;
		}
		ActivityEncircleData encircleData = GetEncircleData();
		if (encircleData == null)
		{
			return false;
		}
		foreach (EncircleChallengeGroup item in encircleGroups)
		{
			EncircleChallengeGroup current = item;
			if (encircleData.CheckGroupRedPointShow(current.Id))
			{
				return true;
			}
		}
		return false;
	}

	public void SendCompleteRequest(EncircleChallengeCompleteRequest request, Action callback)
	{
		Net.Instance.Call((ERequestMessageId)27940, (IMessage)(object)request, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			EncircleChallengeCompleteResponse val = (EncircleChallengeCompleteResponse)msg;
			if (val != null)
			{
				if ((int)val.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 20251);
				}
				callback();
			}
		}), 0);
	}

	public static void SendEnterRequest(EncircleChallengeStartRequest request, Action callback)
	{
		Net.Instance.Call((ERequestMessageId)23864, (IMessage)(object)request, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			EncircleChallengeStartResponse val = (EncircleChallengeStartResponse)msg;
			if (val != null)
			{
				if ((int)val.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 20251);
				}
				callback();
			}
		}), 0);
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	private void OnEncircleChallengeUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (EncircleChallengePb challenge in ((EncircleChallengeUpdateNotify)msg).Challenges)
		{
			GetEncircleData().UpdateChallengeInfo(challenge);
		}
	}

	public static ActivityEncircleController GetOrCreateInstance()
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
		_Instance = new ActivityEncircleController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityEncircleController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
