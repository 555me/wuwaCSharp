using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class ActivitySolarSpeedSubView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int ActivityTitleItem = 0;

		public const int ActivityDescItem = 1;

		public const int ActivityRewardItem = 2;

		public const int ActivityFunctionItem = 3;

		public const int RewardButton = 4;

		public const int RedDotItem = 5;

		public const int RewardRoot = 6;

		public const int RewardValueText = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySolarSpeedSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySolarSpeedSubView activitySolarSpeedSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = activitySolarSpeedSubView.GetItem(0);
					activitySolarSpeedSubView.TitleComponent = new ActivityTitleTypeA();
					UUIItem item2 = activitySolarSpeedSubView.GetItem(1);
					activitySolarSpeedSubView.DescriptionComponent = new ActivityDescriptionTypeA();
					UUIItem item3 = activitySolarSpeedSubView.GetItem(2);
					activitySolarSpeedSubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					UUIItem item4 = activitySolarSpeedSubView.GetItem(3);
					activitySolarSpeedSubView.FunctionalComponent = new ActivityFunctionalTypeA(activitySolarSpeedSubView.ActivityBaseData);
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						activitySolarSpeedSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()),
						activitySolarSpeedSubView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()),
						activitySolarSpeedSubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()),
						activitySolarSpeedSubView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	private Func<bool>? RewardRedDotStateGetter;

	private Func<bool>? ConfirmRedDotStateGetter;

	private Func<string>? RewardProgressGetter;

	private string RewardProgressTextId;

	private string RewardProgressTotal;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(HandleOnClickReward));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityBaseData.LocalConfig;
		ISolarSpeedActivitySubViewData solarSpeedActivitySubViewData = SolarSpeedModel.Instance.BuildActivitySubViewData();
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		ActivityTitleTypeA? titleComponent = TitleComponent;
		object obj;
		Activity val;
		if (!localConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj = val.DescTheme;
		}
		titleComponent.SetSubTitleVisible(!StringUtils.IsEmpty((string)obj));
		object obj2;
		if (!localConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj2 = val.DescTheme;
		}
		if (obj2 != null)
		{
			ActivityTitleTypeA? titleComponent2 = TitleComponent;
			val = localConfig.Value;
			titleComponent2.SetSubTitleByTextId(val.DescTheme);
		}
		RefreshTimerText();
		ActivityDescriptionTypeA? descriptionComponent = DescriptionComponent;
		object obj3;
		if (!localConfig.HasValue)
		{
			obj3 = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj3 = val.Desc;
		}
		descriptionComponent.SetContentVisible(!StringUtils.IsEmpty((string)obj3));
		object obj4;
		if (!localConfig.HasValue)
		{
			obj4 = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj4 = val.Desc;
		}
		if (obj4 != null)
		{
			ActivityDescriptionTypeA? descriptionComponent2 = DescriptionComponent;
			val = localConfig.Value;
			descriptionComponent2.SetContentByTextId(val.Desc);
		}
		List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
		RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
		RewardListComponent.RefreshItemLayout(previewReward);
		RewardListComponent.SetTitleByTextId(solarSpeedActivitySubViewData.RewardTextId);
		bool flag = ActivityBaseData.IsUnLock();
		FunctionalComponent.SetPanelConditionVisible(!flag);
		FunctionalComponent.FunctionButton.SetActive(flag);
		if (flag)
		{
			FunctionalComponent.FunctionButton.SetFunction(HandleOnClickConfirm);
			FunctionalComponent.FunctionButton.SetLocalTextNew(solarSpeedActivitySubViewData.ButtonTextId);
		}
		else
		{
			FunctionalComponent.SetPerformanceConditionLock(ActivityBaseData.ConditionGroupId, ActivityBaseData.Id);
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		RewardProgressGetter = solarSpeedActivitySubViewData.RewardProgressCurrentGetter;
		RewardProgressTextId = solarSpeedActivitySubViewData.RewardProgressTextId;
		RewardProgressTotal = solarSpeedActivitySubViewData.RewardProgressTotal;
		if (flag)
		{
			string text = ((RewardProgressGetter == null) ? "0" : RewardProgressGetter());
			LguiUtil.Instance.TrySetLocalTextNew(GetText(7), solarSpeedActivitySubViewData.RewardProgressTextId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { text, solarSpeedActivitySubViewData.RewardProgressTotal }));
		}
		RewardRedDotStateGetter = solarSpeedActivitySubViewData.RewardRedDotStateGetter;
		if (RewardRedDotStateGetter != null)
		{
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(RewardRedDotStateGetter());
			}
		}
		ConfirmRedDotStateGetter = solarSpeedActivitySubViewData.ConfirmRedDotStateGetter;
		if (ConfirmRedDotStateGetter != null)
		{
			FunctionalComponent?.SetFunctionRedDotVisible(ConfirmRedDotStateGetter());
		}
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
	}

	protected override void OnAfterHide()
	{
		base.OnAfterHide();
	}

	protected override void OnRefreshView()
	{
		EventSystem.Instance.Emit(EEventName.SolarSpeedSubViewOnRefreshView);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSpeedRewarded, (Action)HandleSolarSpeedRewarded);
		EventSystem.Instance.Add<int>(EEventName.OnChallengeInstanceRedDot, HandleOnChallengeInstanceRedDot);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, HandleRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSpeedRewarded, (Action)HandleSolarSpeedRewarded);
		EventSystem.Instance.Remove(EEventName.OnChallengeInstanceRedDot, (Delegate)new _003C_003Ef__AnonymousDelegate2<int>(HandleOnChallengeInstanceRedDot));
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(HandleRefreshCommonActivityRedDot));
	}

	protected override void OnTimer(float delta)
	{
		RefreshTimerText();
	}

	private void RefreshTimerText()
	{
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	private void HandleOnClickConfirm()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			ActivitySolarSpeedController.Instance.HandleConfirmClickInActivitySubView();
		});
	}

	private void HandleOnClickReward()
	{
		ActivitySolarSpeedController.Instance.HandleOnClickRewardInActivitySubView();
	}

	private void HandleSolarSpeedRewarded()
	{
		if (RewardRedDotStateGetter != null)
		{
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(RewardRedDotStateGetter());
			}
		}
		if (RewardProgressGetter != null)
		{
			LguiUtil.Instance.TrySetLocalTextNew(GetText(7), RewardProgressTextId, new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				RewardProgressGetter(),
				RewardProgressTotal
			}));
		}
	}

	private void HandleOnChallengeInstanceRedDot(int i = 0)
	{
		if (ConfirmRedDotStateGetter != null)
		{
			FunctionalComponent?.SetFunctionRedDotVisible(ConfirmRedDotStateGetter());
		}
	}

	private void HandleRefreshCommonActivityRedDot(int activityId)
	{
		if (activityId == SolarSpeedModel.Instance.CurrentActivityId && ConfirmRedDotStateGetter != null)
		{
			FunctionalComponent?.SetFunctionRedDotVisible(ConfirmRedDotStateGetter());
		}
	}
}
