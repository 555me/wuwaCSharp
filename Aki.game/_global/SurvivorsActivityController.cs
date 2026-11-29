using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class SurvivorsActivityController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName viewName;

		private void MoveNext()
		{
			bool result;
			try
			{
				SurvivorsActivityData activityData = SurvivorsRogueModel.Instance.ActivityData;
				if (activityData == null)
				{
					result = false;
				}
				else if (viewName == EUiViewName.SurvivorsRogueMainView)
				{
					if (!activityData.GetPreGuideQuestFinishState())
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("SurvivorsEnterUnFinishedPreQuestTips");
						result = false;
					}
					else
					{
						UiManager.Instance.OpenView(EUiViewName.SurvivorsRogueMainView);
						result = true;
					}
				}
				else
				{
					result = false;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static SurvivorsActivityController? _Instance;

	public static SurvivorsActivityController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_SurvivorsActivity";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new SurvivorsActivitySubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new SurvivorsActivityData();
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)20595, (Action<IMessage, CallbackStatus>)OnSurvivorsHandBookUnlockNotify);
		Net.Instance.Register((ENotifyMessageId)26279, (Action<IMessage, CallbackStatus>)OnSurvivorsTaskDataUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)24829, (Action<IMessage, CallbackStatus>)OnSurvivorsChallengeInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)23305, (Action<IMessage, CallbackStatus>)OnSurvivorsTalentUnlockNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)20595);
		Net.Instance.UnRegister((ENotifyMessageId)26279);
		Net.Instance.UnRegister((ENotifyMessageId)24829);
		Net.Instance.UnRegister((ENotifyMessageId)23305);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
		EventSystem.Instance.Add(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
	}

	private void OnSurvivorsHandBookUnlockNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SurvivorsHandBooskUnlockNotify val = (SurvivorsHandBooskUnlockNotify)msg;
		SurvivorsActivityData activityData = SurvivorsRogueModel.Instance.ActivityData;
		if (activityData == null)
		{
			return;
		}
		foreach (int unlockRoleHandBook in val.UnlockRoleHandBooks)
		{
			activityData.RoleMap[unlockRoleHandBook] = true;
		}
		foreach (int unlockWeaponHandBook in val.UnlockWeaponHandBooks)
		{
			activityData.WeaponMap[unlockWeaponHandBook] = true;
		}
		foreach (int unlockItemHandBook in val.UnlockItemHandBooks)
		{
			activityData.ItemMap[unlockItemHandBook] = true;
		}
	}

	private void OnSurvivorsTaskDataUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SurvivorsTaskDataUpdateNotify val = (SurvivorsTaskDataUpdateNotify)msg;
		SurvivorsActivityData activityData = SurvivorsRogueModel.Instance.ActivityData;
		if (activityData == null)
		{
			return;
		}
		if (val.ActivityTaskData != null)
		{
			foreach (ActivityTask activityTask in val.ActivityTaskData.ActivityTasks)
			{
				activityData.RefreshRewardTaskData(activityTask);
			}
		}
		if (activityData.GetRewardRedDotState())
		{
			activityData.RefreshActivityRedDot();
		}
	}

	private void OnSurvivorsChallengeInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SurvivorsChallengeInfoUpdateNotify val = (SurvivorsChallengeInfoUpdateNotify)msg;
		SurvivorsActivityData activityData = SurvivorsRogueModel.Instance.ActivityData;
		if (activityData == null)
		{
			return;
		}
		foreach (SurvivorsChallengeInfo survivorsChallengeInfo in val.SurvivorsChallengeInfos)
		{
			activityData.LevelMap[survivorsChallengeInfo.LevelId] = survivorsChallengeInfo;
		}
		activityData.RefreshActivityRedDot();
	}

	private void OnSurvivorsTalentUnlockNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SurvivorsTalentUnlockNotify val = (SurvivorsTalentUnlockNotify)msg;
		SurvivorsActivityData activityData = SurvivorsRogueModel.Instance.ActivityData;
		if (activityData != null)
		{
			activityData.RefreshTalentTreeNode(val.SkillId, 0);
			EventSystem.Instance.Emit(EEventName.SurvivorsRogueTalentNodeUpdate, val.SkillId);
		}
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason reason)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsRogueModel.Instance.ActivityData?.OnQuestStateChange(questId, state);
	}

	public void RequestGetRewardTask(int[] taskIdList)
	{
		SurvivorsNormalAwardRequest val = SurvivorsNormalAwardRequest.Create();
		val.Configs.Add((IEnumerable<int>)taskIdList);
		Net.Instance.Call((ERequestMessageId)27607, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			SurvivorsNormalAwardResponse val2 = (SurvivorsNormalAwardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)29910);
				}
				else
				{
					SurvivorsActivityData activityData = SurvivorsRogueModel.Instance.ActivityData;
					if (activityData != null)
					{
						int[] array = taskIdList;
						foreach (int rewardTaskDataDone in array)
						{
							activityData.SetRewardTaskDataDone(rewardTaskDataDone);
						}
						activityData.RefreshActivityRedDot();
					}
				}
			}
		}), 0);
	}

	public void RequestGetRewardScore(int[] scoreIdList)
	{
		SurvivorsScoreAwardRequest val = SurvivorsScoreAwardRequest.Create();
		val.Configs.Add((IEnumerable<int>)scoreIdList);
		Net.Instance.Call((ERequestMessageId)22662, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			SurvivorsScoreAwardResponse val2 = (SurvivorsScoreAwardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)20045);
				}
				else
				{
					SurvivorsActivityData activityData = SurvivorsRogueModel.Instance.ActivityData;
					if (activityData != null)
					{
						int[] array = scoreIdList;
						foreach (int milestoneRewardId in array)
						{
							activityData.RefreshGotMilestoneReward(milestoneRewardId);
						}
						activityData.RefreshActivityRedDot();
					}
				}
			}
		}), 0);
	}

	public void SurvivorsTalentLevelUpRequest(int nodeId, Action callback)
	{
		SurvivorsTalentLevelUpRequest val = SurvivorsTalentLevelUpRequest.Create();
		val.SkillId = nodeId;
		Net.Instance.Call((ERequestMessageId)28082, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			SurvivorsTalentLevelUpResponse val2 = (SurvivorsTalentLevelUpResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)27026);
				}
				else
				{
					SurvivorsActivityData activityData = SurvivorsRogueModel.Instance.ActivityData;
					if (activityData != null)
					{
						activityData.RefreshTalentTreeNode(nodeId, val2.Level);
						EventSystem.Instance.Emit(EEventName.SurvivorsRogueTalentNodeUpdate, nodeId);
						callback();
					}
				}
			}
		}), 0);
	}

	public void CheckIsActivityClose()
	{
		SurvivorsActivityData activityData = SurvivorsRogueModel.Instance.ActivityData;
		if (activityData != null && activityData.CheckIfClose())
		{
			ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
		}
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueActivityConfig = SurvivorsRogueModel.Instance.GetRogueActivityConfig();
		if (rogueActivityConfig.HasValue)
		{
			SurvivorsActivityConfig value = rogueActivityConfig.Value;
			if (configId == value.ScoreItemId)
			{
				SurvivorsRogueModel.Instance.ActivityData.RefreshActivityRedDot();
			}
		}
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__18))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		if (SurvivorsRogueModel.Instance.ActivityData == null)
		{
			return false;
		}
		EUiViewName[] array = new EUiViewName[5]
		{
			EUiViewName.SurvivorsRogueMainView,
			EUiViewName.SurvivorsTeamEditView,
			EUiViewName.SurvivorsRogueSettleExternalView,
			EUiViewName.SurvivorsTalentTreeView,
			EUiViewName.SurvivorsHandbookView
		};
		foreach (EUiViewName viewName in array)
		{
			if (UiManager.Instance.IsViewOpen(viewName))
			{
				return true;
			}
		}
		return false;
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.SurvivorsRogueActivityUnlockView);
	}

	public static SurvivorsActivityController GetOrCreateInstance()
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
		_Instance = new SurvivorsActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SurvivorsActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
