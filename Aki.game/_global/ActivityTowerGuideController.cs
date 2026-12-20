using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

[Controller(0)]
public class ActivityTowerGuideController : ActivityControllerBase
{
	public int CurrentActivityId;

	private static ActivityTowerGuideController? _Instance;

	public static ActivityTowerGuideController Instance => _Instance;

	public void SetCurrentActivityId(int id)
	{
		CurrentActivityId = id;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_TowerGuide";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewTowerGuide();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivityTowerGuideData();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnTowerRecordUpdate, (Delegate)new Action<int, int>(OnTowerRecordChange));
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnTowerRecordUpdate, (Delegate)new Action<int, int>(OnTowerRecordChange));
	}

	private ActivityTowerGuideData? GetTowerGuideData()
	{
		return ActivityModel.Instance.GetActivityById(CurrentActivityId) as ActivityTowerGuideData;
	}

	private void OnTowerRecordChange(int towerId, int difficultId)
	{
		GetTowerGuideData()?.RefreshRewardState((ETowerDifficultId)difficultId);
	}

	public void RequestTowerReward(ETowerDifficultId id)
	{
		TowerGuideActivityRewardRequest val = TowerGuideActivityRewardRequest.Create();
		val.TowerGuideId = (int)id;
		Net.Instance.Call((ERequestMessageId)28738, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			TowerGuideActivityRewardResponse val2 = (TowerGuideActivityRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16282);
				}
				else
				{
					RequestTowerRewardInfo();
				}
			}
		}), 0);
	}

	public void RequestTowerRewardInfo()
	{
		TowerGuideActivityInfoRequest val = TowerGuideActivityInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)15255, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TowerGuideActivityInfoResponse val2 = (TowerGuideActivityInfoResponse)msg;
			if (val2 != null)
			{
				ActivityTowerGuideData towerGuideData = GetTowerGuideData();
				if (towerGuideData != null)
				{
					foreach (int item in val2.TowerGuideId)
					{
						towerGuideData.SetRewardClaimed(item, isClaimed: true);
					}
				}
			}
		}), 0);
	}

	public static ActivityTowerGuideController GetOrCreateInstance()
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
		_Instance = new ActivityTowerGuideController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityTowerGuideController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
