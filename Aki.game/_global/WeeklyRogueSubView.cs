using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeeklyRogueSubView : ActivitySubViewBase
{
	private enum EComponents
	{
		TitleItem,
		DescriptionItem,
		RewardListItem,
		FunctionArea,
		BtnScore,
		ScoreRedDotItem,
		TxtScore,
		TextureBg
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueSubView weeklyRogueSubView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item2;
				UUIItem item3;
				UUIItem item4;
				switch (num)
				{
				default:
				{
					UUIItem item = weeklyRogueSubView.GetItem(0);
					weeklyRogueSubView.TitleComponent = new ActivityTitleTypeA();
					val2 = weeklyRogueSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_009f;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0121;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a5;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0121:
					val.GetResult();
					item2 = weeklyRogueSubView.GetItem(2);
					weeklyRogueSubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					val2 = weeklyRogueSubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_01a5;
					IL_009f:
					val.GetResult();
					item3 = weeklyRogueSubView.GetItem(1);
					weeklyRogueSubView.DescriptionComponent = new ActivityDescriptionTypeA();
					val2 = weeklyRogueSubView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0121;
					IL_01a5:
					val.GetResult();
					item4 = weeklyRogueSubView.GetItem(3);
					weeklyRogueSubView.FunctionalComponent = new ActivityFunctionalTypeA(weeklyRogueSubView.ActivityBaseData);
					val2 = weeklyRogueSubView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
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

	protected new WeeklyRogueData? ActivityBaseData => base.ActivityBaseData as WeeklyRogueData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUITexture))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityBaseData.LocalConfig;
		if (localConfig.HasValue)
		{
			Activity value = localConfig.Value;
			string descTheme = value.DescTheme;
			bool flag = !StringUtils.IsEmpty(descTheme);
			TitleComponent.SetSubTitleVisible(flag);
			if (flag)
			{
				TitleComponent.SetSubTitleByTextId(descTheme);
			}
			TitleComponent.SetActivityBaseData(ActivityBaseData);
			TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
			value = localConfig.Value;
			string desc = value.Desc;
			DescriptionComponent.SetContentByTextId(desc);
			List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
			RewardListComponent.SetTitleByTextId("CollectActivity_reward");
			RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
			RewardListComponent.RefreshItemLayout(previewReward);
			FunctionalComponent.FunctionButton.SetFunction(FunctionExecute);
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("CollectActivity_Button_ahead", (string)null);
			FunctionalComponent.FunctionButton.SetText(localTextNew);
			Nullable val = ActivityBaseData?.GetCycleConfig();
			RogueWeeklyCycle value2 = val.Value;
			SetTextureByPath(value2.ViewBackground, GetTexture(7));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(6);
			object[] array = new object[2]
			{
				ActivityBaseData.Score.ToString(),
				null
			};
			value2 = val.Value;
			array[1] = value2.MaxScore;
			instance.SetLocalTextNew(text, "PrefabTextItem_1382682910_Text", new _003C_003Ez__ReadOnlyArray<object>(array));
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			OnRefreshView();
		}
	}

	protected override void OnRefreshView()
	{
		RefreshTimerText();
		RefreshRedDot();
		RefreshCondition();
		RefreshScore();
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	private void RefreshRedDot()
	{
		bool flag = ActivityBaseData.HasNewCycle();
		if (flag)
		{
			FunctionalComponent.SetPanelTipByTextId("WeRougeCycleUpdateBubbleText");
		}
		FunctionalComponent.SetPanelTipVisible(flag);
		FunctionalComponent.SetFunctionRedDotVisible(flag);
	}

	private void RefreshTimerText()
	{
		ICountDown val = ActivityBaseData?.GetCycleCountDownData();
		if (val != null)
		{
			string timeTextByText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("WeeklyRogue_Activity_Time", (string)null), new string[1] { val.CountDownText });
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	private void RefreshCondition()
	{
		if (!ActivityBaseData.IsUnLock())
		{
			FunctionalComponent.SetPanelTipVisible(bVisible: false);
			FunctionalComponent.FunctionButton?.SetUiActive(visibility: false);
			FunctionalComponent.SetPerformanceConditionLock(ActivityBaseData.ConditionGroupId, ActivityBaseData.Id);
		}
		else
		{
			FunctionalComponent.FunctionButton?.SetUiActive(visibility: true);
			FunctionalComponent.SetPanelConditionVisible(bVisible: false);
		}
	}

	private void RefreshScore()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityBaseData?.GetCycleConfig();
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(6);
		object[] array = new object[2]
		{
			ActivityBaseData.Score.ToString(),
			null
		};
		RogueWeeklyCycle value = val.Value;
		array[1] = value.MaxScore;
		instance.SetLocalTextNew(text, "PrefabTextItem_1382682910_Text", new _003C_003Ez__ReadOnlyArray<object>(array));
	}

	private void FunctionExecute()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (ActivityBaseData?.GetPreGuideQuestFinishState() == false)
			{
				int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
				if (unFinishPreGuideQuestId > 0)
				{
					UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
				}
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.WeeklyRogueActivityView, EWeeklyRogueOpenWay.UI);
			}
		});
	}
}
