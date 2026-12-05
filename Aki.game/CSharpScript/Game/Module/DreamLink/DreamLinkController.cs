using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace CSharpScript.Game.Module.DreamLink;

[Controller(0)]
public class DreamLinkController : ActivityControllerBase
{
	private static DreamLinkController? _Instance;

	public static DreamLinkController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		DreamLinkData dreamLinkData = data as DreamLinkData;
		if (!dreamLinkData.IsDreamLinkFunctionUnlock(0))
		{
			int unFinishPreGuideQuestId = dreamLinkData.GetUnFinishPreGuideQuestId();
			dreamLinkData.SaveQuestRedDotState();
			UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
		}
		else
		{
			dreamLinkData.GetActivityConfig();
			UiManager.Instance.OpenView(EUiViewName.DreamLinkMainView, 1);
		}
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiView_DreamLandActivity";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new DreamLinkActivitySubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new DreamLinkData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public DreamLinkData? GetCurrentActivityData()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)26);
		DreamLinkData result = null;
		foreach (ActivityBaseData item in currentActivitiesByType)
		{
			result = item as DreamLinkData;
		}
		return result;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.DreamLinkDungeonView, OpenViewCheck, "DreamLinkDungeonView.Check");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.DreamLinkWhiteCatView, OpenViewCheck, "DreamLinkWhiteCatView.Check");
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.DreamLinkDungeonView, OpenViewCheck);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.DreamLinkWhiteCatView, OpenViewCheck);
	}

	private bool OpenViewCheck(EUiViewName viewName, object openParam)
	{
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsById("DreamLink_MultiModeNotSupport");
			return false;
		}
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)27640, (Action<IMessage, CallbackStatus>)OnRogueWhiteCatDataUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)28734, (Action<IMessage, CallbackStatus>)OnRogueWhiteCatLimitedUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)29192, (Action<IMessage, CallbackStatus>)OnRogueLevelPlayNotify);
		Net.Instance.Register((ENotifyMessageId)19729, (Action<IMessage, CallbackStatus>)OnRogueBossLinkSettleNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)27640);
		Net.Instance.UnRegister((ENotifyMessageId)28734);
		Net.Instance.UnRegister((ENotifyMessageId)29192);
		Net.Instance.UnRegister((ENotifyMessageId)19729);
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason arg3)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		DreamLinkData currentActivityData = GetCurrentActivityData();
		if (currentActivityData != null)
		{
			Activity value = currentActivityData.LocalConfig.Value;
			if (Array.IndexOf(value.PreShowGuideQuest(), questId) >= 0)
			{
				currentActivityData.RefreshActivityRedDotState();
			}
		}
	}

	private void OnRogueBossLinkSettleNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueBossLinkSettleNotify param = (RogueBossLinkSettleNotify)msg;
		UiManager.Instance.OpenView(EUiViewName.DreamLinkWhiteCatSettleView, param);
	}

	private void OnRogueWhiteCatDataUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueWhiteCatDataUpdateNotify data = (RogueWhiteCatDataUpdateNotify)msg;
		GetCurrentActivityData()?.UpdateData(data);
	}

	private void OnRogueWhiteCatLimitedUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueWhiteCatLimitedUpdateNotify val = (RogueWhiteCatLimitedUpdateNotify)msg;
		DreamLinkData currentActivityData = GetCurrentActivityData();
		if (currentActivityData != null)
		{
			currentActivityData.RefreshAllLimitTimeReward((IEnumerable<RogueLimitedAward>)val.RogueLimitedAwards);
			currentActivityData.RefreshLimitRewardPerformance();
		}
	}

	private void OnRogueLevelPlayNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueLevelPlayNotify val = (RogueLevelPlayNotify)msg;
		if (GetCurrentActivityData() != null)
		{
			RewardExploreConfirmButtonData rewardExploreConfirmButtonData = new RewardExploreConfirmButtonData
			{
				ButtonTextId = "ConfirmBox_45_ButtonText_1",
				DescriptionTextId = null,
				IsTimeDownCloseView = false,
				IsClickedCloseView = true
			};
			RewardExploreRecordData exploreRecordInfo = new RewardExploreRecordData
			{
				TitleTextId = "WorldRun_Settlement",
				Record = TimeUtil.Instance.GetTimeString(Math.Max(val.UseTime, 0)),
				IsNewRecord = val.IsNewRecord
			};
			ItemRewardController instance = ItemRewardController.Instance;
			bool isSuccess = val.IsSuccess;
			int num = 1;
			List<IRewardExploreConfirmButton> list = new List<IRewardExploreConfirmButton>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<IRewardExploreConfirmButton> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = rewardExploreConfirmButtonData;
			instance.OpenExploreRewardView(3020, isSuccess, null, exploreRecordInfo, null, list);
		}
	}

	public override bool GetActivityMapMarkState(int markId)
	{
		return GetCurrentActivityData()?.IsDreamLinkRunMarkShow(markId) ?? false;
	}

	public void RoguelikeSetDungeonProgressRequest(int progress)
	{
		RogueWhiteCatRecordRequest val = RogueWhiteCatRecordRequest.Create();
		val.Value = progress;
		val.ActivityId = GetCurrentActivityData().Id;
		Net.Instance.Call((ERequestMessageId)23990, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			RogueWhiteCatRecordResponse val2 = (RogueWhiteCatRecordResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23990);
			}
			else
			{
				GetCurrentActivityData().DungeonProgressRecord = progress;
			}
		}), 0);
	}

	public void RoguelikeRoleInstStartRequest(int dungeonIndex)
	{
		if (RoleController.Instance.IsInRoleTrial())
		{
			GenericPromptController.Instance.ShowPromptByCode("TrialRoleDungeonsLimit");
			return;
		}
		if (SceneTeamModel.Instance.IsPhantomTeam)
		{
			ScrollingTipsController.Instance.ShowTipsById("PhantomFormationEnterInstanceTip");
			return;
		}
		DreamLinkData currentActivityData = GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		RoguelikeRoleInstStartRequest val = RoguelikeRoleInstStartRequest.Create();
		val.Index = dungeonIndex;
		val.ActivityId = currentActivityData.Id;
		Net.Instance.Call((ERequestMessageId)27659, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			RoguelikeRoleInstStartResponse val2 = (RoguelikeRoleInstStartResponse)msg;
			if (val2 == null)
			{
				Log.Instance.Error((ELogModule)249, (ELogAuthor)35, "RoleInstStartRequest response is undefined", default(ReadOnlySpan<(string, object)>));
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27659);
			}
		}), 0);
	}

	public void RunTaskRewardRequest(int id)
	{
		DreamLinkData dreamLinkData = GetCurrentActivityData();
		if (dreamLinkData == null)
		{
			return;
		}
		RoguelikeWriteCatLevelPlayRewardRequest val = RoguelikeWriteCatLevelPlayRewardRequest.Create();
		val.Index = id;
		val.ActivityId = dreamLinkData.Id;
		Net.Instance.Call((ERequestMessageId)25589, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoguelikeWriteCatLevelPlayRewardResponse val2 = (RoguelikeWriteCatLevelPlayRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25589);
				}
				else
				{
					dreamLinkData.SetRunTaskDone(id);
					dreamLinkData.RefreshRewardPerformance();
				}
			}
		}), 0);
	}

	public void MultiEnergyRewardRequest(int[] ids)
	{
		DreamLinkData dreamLinkData = GetCurrentActivityData();
		if (dreamLinkData == null)
		{
			return;
		}
		MulRoguelikeWriteCatRewardRequest val = MulRoguelikeWriteCatRewardRequest.Create();
		val.Index.AddRange((IEnumerable<int>)ids);
		val.ActivityId = dreamLinkData.Id;
		Net.Instance.Call((ERequestMessageId)24493, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MulRoguelikeWriteCatRewardResponse val2 = (MulRoguelikeWriteCatRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24493);
				}
				else
				{
					int[] array = ids;
					foreach (int id in array)
					{
						dreamLinkData.RefreshEnergyRewardData(id, EActivityTaskState.FinishedAndClaimed);
					}
					dreamLinkData.RefreshRewardPerformance();
				}
			}
		}), 0);
	}

	public void LimitTimeRewardRequest(int id)
	{
		DreamLinkData dreamLinkData = GetCurrentActivityData();
		if (dreamLinkData == null)
		{
			return;
		}
		RogueWhiteCatLimitedRewardRequest val = RogueWhiteCatLimitedRewardRequest.Create();
		val.Index = id;
		Net.Instance.Call((ERequestMessageId)29426, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RogueWhiteCatLimitedRewardResponse val2 = (RogueWhiteCatLimitedRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29426);
				}
				else
				{
					dreamLinkData.RefreshLimitTimeRewardData(id, EActivityTaskState.FinishedAndClaimed);
					dreamLinkData.RefreshLimitRewardPerformance();
				}
			}
		}), 0);
	}

	public void BossRewardRequest(int id)
	{
		DreamLinkData dreamLinkData = GetCurrentActivityData();
		if (dreamLinkData == null)
		{
			return;
		}
		RoguelikeWriteCatBossRewardRequest val = RoguelikeWriteCatBossRewardRequest.Create();
		val.Index = id;
		val.ActivityId = dreamLinkData.Id;
		Net.Instance.Call((ERequestMessageId)19415, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RoguelikeWriteCatBossRewardResponse val2 = (RoguelikeWriteCatBossRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19415);
				}
				else
				{
					dreamLinkData.RefreshBossRewardData(id, EActivityTaskState.FinishedAndClaimed);
					dreamLinkData.RefreshRewardPerformance();
				}
			}
		}), 0);
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityUnlockTipDreamLinkView);
	}

	public static DreamLinkController GetOrCreateInstance()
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
		_Instance = new DreamLinkController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DreamLinkController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
