using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.FlagChallenge;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FlagChallenge;

public class ActivityFlagChallengeSubView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityFlagChallengeSubView _003C_003E4__this;

		private int _003CactivityId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityFlagChallengeSubView activityFlagChallengeSubView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003CactivityId_003E5__2 = activityFlagChallengeSubView.ActivityBaseData.Id;
					activityFlagChallengeSubView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					activityFlagChallengeSubView.CommonInfoPanel.SetData(activityFlagChallengeSubView.ActivityBaseData);
					activityFlagChallengeSubView.CommonInfoPanel.SetClickFunc(activityFlagChallengeSubView.OnCommonInfoClick);
					val2 = activityFlagChallengeSubView.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)activityFlagChallengeSubView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_00ce;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ce;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0165;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0165:
					val.GetResult();
					activityFlagChallengeSubView.NewLevelTipsSubPanel = new RecommendQuestTipsSubPanel();
					val2 = activityFlagChallengeSubView.NewLevelTipsSubPanel.CreateByActorAsync(((UActorComponent)activityFlagChallengeSubView.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					break;
					IL_00ce:
					val.GetResult();
					activityFlagChallengeSubView.CommonInfoPanel.SetBtnText("Morale_32_Activity_EnterButt");
					activityFlagChallengeSubView.RewardEntrance = new FlagChallengeActivityRewardEntranceItem(_003CactivityId_003E5__2);
					val2 = activityFlagChallengeSubView.RewardEntrance.CreateThenShowByActorAsync(((UActorComponent)activityFlagChallengeSubView.GetItem(8)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0165;
				}
				val.GetResult();
				activityFlagChallengeSubView.NewLevelTipsSubPanel.SetTipsTxtByTextId("Morale_32_Activity_NewLevelv");
				activityFlagChallengeSubView.NewLevelTipsSubPanel.SetBtnActive(active: false);
				activityFlagChallengeSubView.GetItem(4).SetUIActive(false);
				activityFlagChallengeSubView.GetItem(3).SetUIActive(false);
				activityFlagChallengeSubView.RemainTimeFormatText = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	private ActivitySubViewGeneralInfo CommonInfoPanel;

	private FlagChallengeActivityRewardEntranceItem RewardEntrance;

	private RecommendQuestTipsSubPanel NewLevelTipsSubPanel;

	private string RemainTimeFormatText = "";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIArtText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshView()
	{
		GetText(2).ShowTextNew("Morale_32_Activity_DifficultTip");
		UpdateGuideQuestState();
		UpdateLevelInfo();
		UpdateNewLevelTips();
		UpdateRemainTime();
		UpdateRedDot();
	}

	protected override void OnTimer(float gap)
	{
		UpdateRemainTime();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnFlagChallengeLevelNewlyUnlock, (Delegate)new Action<int>(OnLevelNewlyUnlock));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnFlagChallengeLevelNewlyUnlock, (Delegate)new Action<int>(OnLevelNewlyUnlock));
	}

	private void OnCommonInfoClick(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			ActivityController.Instance.OpenActivityContentView(ActivityBaseData);
		});
	}

	private void UpdateLevelInfo()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		int id = ActivityBaseData.Id;
		int fixedLevel = FlagChallengeModel.Instance.GetFixedLevel(id);
		GetArtText(7).SetText(fixedLevel.ToString());
		FlagChallengeLevel levelConfig = FlagChallengeModel.Instance.GetFlagChallengeData(id).GetLevelData(FlagChallengeModel.Instance.GetRecommendLevel(id).Value).LevelConfig;
		GetText(6).ShowTextNew(levelConfig.Name);
	}

	private void UpdateGuideQuestState()
	{
		ActivityFunctionalTypeA functional = CommonInfoPanel.GetFunctional();
		if (!ActivityBaseData.IsUnLock())
		{
			functional.FunctionButton?.SetUiActive(visibility: false);
			functional.SetPerformanceConditionLock(ActivityBaseData.ConditionGroupId, ActivityBaseData.Id);
			return;
		}
		bool preGuideQuestFinishState = ActivityBaseData.GetPreGuideQuestFinishState();
		functional?.SetPanelConditionVisible(bVisible: false);
		if (preGuideQuestFinishState)
		{
			CommonInfoPanel.SetBtnText("Morale_32_Activity_EnterButt");
			return;
		}
		CommonInfoPanel.SetBtnText("Morale_title_36");
		string preShowGuideQuestName = ActivityBaseData.GetPreShowGuideQuestName();
		functional?.FunctionButton?.SetUiActive(visibility: true);
		functional?.SetPanelConditionVisible(bVisible: true);
		functional?.SetLockSpriteVisible(bVisible: false);
		functional?.SetLockConditionButtonVisible(bVisible: false);
		functional?.SetLockTextByTextId("Morale_title_35", preShowGuideQuestName);
	}

	private void UpdateNewLevelTips()
	{
		bool active = IsShowNewLevelTips();
		NewLevelTipsSubPanel.SetActive(active);
	}

	private bool IsShowNewLevelTips()
	{
		ActivityBaseData activityBaseData = ActivityBaseData;
		if (!activityBaseData.IsUnLock())
		{
			return false;
		}
		if (!activityBaseData.GetPreGuideQuestFinishState())
		{
			return false;
		}
		return FlagChallengeModel.Instance.GetFlagChallengeData(activityBaseData.Id).HasLevelNewlyUnlocked();
	}

	private void UpdateRemainTime()
	{
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityBaseData.EndShowTime, RemainTimeFormatText);
		UUIText? text = GetText(9);
		if (text != null)
		{
			text.SetText(remainTimeText, true);
		}
	}

	private void UpdateRedDot()
	{
		(CommonInfoPanel?.GetFunctional())?.SetFunctionRedDotVisible(IsShowNewLevelTips());
	}

	private void OnLevelNewlyUnlock(int levelId)
	{
		UpdateNewLevelTips();
		UpdateRedDot();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "Chaqi_ConfirmBtn")
		{
			UUIItem functionalButtonItem = CommonInfoPanel.GetFunctionalButtonItem();
			if (functionalButtonItem == null)
			{
				return null;
			}
			return new UUIItem[2] { functionalButtonItem, functionalButtonItem };
		}
		return null;
	}
}
