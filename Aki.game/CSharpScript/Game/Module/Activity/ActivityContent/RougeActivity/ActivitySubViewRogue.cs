using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;

public class ActivitySubViewRogue : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideSelfAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private void MoveNext()
		{
			try
			{
				RedDotController.Instance.UnBindRedDot(ERedDotName.RoguelikeAchievement);
				RedDotController.Instance.UnBindRedDot(ERedDotName.RoguelikeShop);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewRogue _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewRogue activitySubViewRogue = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item2;
				UUIItem item3;
				UUIItem item4;
				UUIItem item5;
				switch (num)
				{
				default:
				{
					UUIItem item = activitySubViewRogue.GetItem(0);
					activitySubViewRogue.TitleComponent = new ActivityTitleTypeA();
					val2 = activitySubViewRogue.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0125;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a9;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0238;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02c6;
					}
					IL_01a9:
					val.GetResult();
					item2 = activitySubViewRogue.GetItem(3);
					activitySubViewRogue.FunctionalComponent = new ActivityFunctionalTypeA(activitySubViewRogue.ActivityBaseData as ActivityRogueData);
					val2 = activitySubViewRogue.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0238;
					IL_00a3:
					val.GetResult();
					item3 = activitySubViewRogue.GetItem(1);
					activitySubViewRogue.DescriptionComponent = new ActivityDescriptionTypeA();
					val2 = activitySubViewRogue.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0125;
					IL_02c6:
					val.GetResult();
					break;
					IL_0125:
					val.GetResult();
					item4 = activitySubViewRogue.GetItem(2);
					activitySubViewRogue.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					val2 = activitySubViewRogue.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_01a9;
					IL_0238:
					val.GetResult();
					item5 = activitySubViewRogue.GetItem(10);
					if (RoguelikeModel.Instance.HasBlackFlowerDrop())
					{
						activitySubViewRogue.BlackFlowerComponent = new RoguelikeBlackFlowerItem();
						val2 = activitySubViewRogue.BlackFlowerComponent.CreateThenShowByActorAsync(((UActorComponent)item5).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
							return;
						}
						goto IL_02c6;
					}
					item5.SetUIActive(false);
					break;
				}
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

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private ActivityFunctionalTypeA? FunctionalComponent;

	private RoguelikeBlackFlowerItem? BlackFlowerComponent;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnBtnAchievement)),
			(5, new Action(OnBtnShop))
		};
	}

	protected void OnBtnAchievement()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityRogueController.Instance.GetCurrentActivityData().GetRogueActivityState() == ERogueActivityState.Close)
		{
			ScrollingTipsController.Instance.ShowTipsById("Rogue_Function_End_Tip");
			return;
		}
		RogueSeasonData val = (ActivityBaseData as ActivityRogueData)?.SeasonData;
		if (val != null)
		{
			RogueSeason value = RoguelikeConfig.Instance.GetRogueSeasonConfigById(val.SeasonId).Value;
			if (value.Achievement != 0)
			{
				UiManager.Instance.OpenView(EUiViewName.RoguelikeAchievementView);
			}
		}
	}

	protected void OnBtnShop()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		ActivityRogueData currentActivityData = ActivityRogueController.Instance.GetCurrentActivityData();
		if (currentActivityData.GetRogueActivityState() == ERogueActivityState.Close)
		{
			ScrollingTipsController.Instance.ShowTipsById("Rogue_Function_End_Tip");
			return;
		}
		RogueSeasonData val = currentActivityData?.SeasonData;
		if (val != null)
		{
			Nullable rogueSeasonConfigById = RoguelikeConfig.Instance.GetRogueSeasonConfigById(val.SeasonId);
			RogueSeason value = rogueSeasonConfigById.Value;
			if (value.ShopId != 0)
			{
				PayShopViewData payShopViewData = new PayShopViewData();
				List<int> list = new List<int>();
				value = rogueSeasonConfigById.Value;
				list.Add(value.ShopId);
				payShopViewData.ShowShopIdList = list;
				value = rogueSeasonConfigById.Value;
				payShopViewData.PayShopId = (PayShopDefine.EPayShopTabType)value.ShopId;
				RoguelikeModel.Instance.RecordRoguelikeShopRedDot();
				PayShopController.Instance.OpenPayShopView(payShopViewData);
			}
		}
	}

	protected override void OnSetData()
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = (ActivityBaseData as ActivityRogueData).LocalConfig;
		Nullable extraConfig = (ActivityBaseData as ActivityRogueData).GetExtraConfig();
		if (localConfig.HasValue && extraConfig.HasValue)
		{
			Activity value = localConfig.Value;
			string descTheme = value.DescTheme;
			bool flag = !StringUtils.IsEmpty(descTheme);
			TitleComponent.SetSubTitleVisible(flag);
			if (flag)
			{
				TitleComponent.SetSubTitleByTextId(descTheme);
			}
			TitleComponent.SetActivityBaseData(ActivityBaseData as ActivityRogueData);
			TitleComponent.SetTitleByText((ActivityBaseData as ActivityRogueData).GetTitle());
			value = localConfig.Value;
			string desc = value.Desc;
			DescriptionComponent.SetContentByTextId(desc);
			List<TItem> previewReward = (ActivityBaseData as ActivityRogueData).GetPreviewReward();
			RewardListComponent.SetTitleByTextId("CollectActivity_reward");
			RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
			RewardListComponent.RefreshItemLayout(previewReward);
			FunctionalComponent.FunctionButton.SetFunction(FunctionExecute);
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("CollectActivity_Button_ahead", (string)null);
			FunctionalComponent.FunctionButton.SetText(localTextNew);
			OnRefreshView();
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideSelfAsync_003Ed__11))]
	protected override UniTask OnBeforeHideSelfAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideSelfAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideSelfAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshView()
	{
		RefreshCondition();
		RefreshTimerText();
		RefreshRedDot();
		RedDotController.Instance.BindRedDot(ERedDotName.RoguelikeAchievement, GetItem(6));
		RedDotController.Instance.BindRedDot(ERedDotName.RoguelikeShop, GetItem(7), (bool newState, int _) =>
		{
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(newState);
			}
		});
		bool preGuideQuestFinishState = (ActivityBaseData as ActivityRogueData).GetPreGuideQuestFinishState();
		GetItem(8).SetUIActive(preGuideQuestFinishState);
		GetItem(9).SetUIActive(preGuideQuestFinishState);
	}

	protected override void OnTimer(float gap)
	{
		RefreshCondition();
		RefreshTimerText();
		RefreshRedDot();
	}

	private void RefreshRedDot()
	{
		FunctionalComponent?.SetFunctionRedDotVisible((ActivityBaseData as ActivityRogueData).RedPointShowState);
	}

	private void RefreshTimerText()
	{
		string item = GetTimeVisibleAndRemainTime().Item2;
		TitleComponent.SetTimeTextByText(item);
	}

	private void FunctionExecute()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			bool preGuideQuestFinishState = (ActivityBaseData as ActivityRogueData).GetPreGuideQuestFinishState();
			ERogueActivityState rogueActivityState = (ActivityBaseData as ActivityRogueData).GetRogueActivityState();
			if (!preGuideQuestFinishState && rogueActivityState == ERogueActivityState.Open)
			{
				int unFinishPreGuideQuestId = (ActivityBaseData as ActivityRogueData).GetUnFinishPreGuideQuestId();
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				ActivityRogueController.Instance.ActivityFunctionExecute((ActivityBaseData as ActivityRogueData).Id);
			}
			(ActivityBaseData as ActivityRogueData).FunctionBtnRedDot = false;
		});
	}

	private void RefreshCondition()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable extraConfig = (ActivityBaseData as ActivityRogueData).GetExtraConfig();
		if (extraConfig.HasValue)
		{
			bool flag = (ActivityBaseData as ActivityRogueData).IsUnLock();
			RogueActivity value = extraConfig.Value;
			bool flag2 = value.FunctionType == 0;
			if (!flag)
			{
				FunctionalComponent.FunctionButton?.SetUiActive(visibility: false);
				FunctionalComponent.SetPerformanceConditionLock((ActivityBaseData as ActivityRogueData).ConditionGroupId, (ActivityBaseData as ActivityRogueData).Id);
				return;
			}
			if (flag2)
			{
				FunctionalComponent.FunctionButton?.SetUiActive(visibility: false);
				FunctionalComponent.SetPanelConditionVisible(bVisible: false);
				return;
			}
			ERogueActivityState rogueActivityState = (ActivityBaseData as ActivityRogueData).GetRogueActivityState();
			FunctionalComponent.FunctionButton?.SetUiActive(rogueActivityState != ERogueActivityState.Close);
			FunctionalComponent.SetPanelConditionVisible(rogueActivityState == ERogueActivityState.Close);
			FunctionalComponent.SetLockTextByTextId("Rogue_Function_End_Tip");
		}
	}
}
