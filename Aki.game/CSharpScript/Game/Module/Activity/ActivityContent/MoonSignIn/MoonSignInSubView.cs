using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;

public class MoonSignInSubView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int TitleItem = 0;

		public const int DescItem = 1;

		public const int RewardItem = 2;

		public const int FunctionalAreaItem = 3;

		public const int RewardBtn = 4;

		public const int RewardBtnText = 5;

		public const int RewardRedDotItem = 6;

		public const int MaleSpine = 7;

		public const int FemaleSpine = 8;

		public const int MaleItem = 9;

		public const int FemaleItem = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoonSignInSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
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
			MoonSignInSubView moonSignInSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = moonSignInSubView.GetItem(0);
					moonSignInSubView.TitleComponent = new ActivityTitleTypeA();
					UUIItem item2 = moonSignInSubView.GetItem(1);
					moonSignInSubView.DescriptionComponent = new ActivityDescriptionTypeA();
					UUIItem item3 = moonSignInSubView.GetItem(2);
					moonSignInSubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					UUIItem item4 = moonSignInSubView.GetItem(3);
					moonSignInSubView.FunctionalComponent = new ActivityFunctionalTypeA(moonSignInSubView.ActivityBaseData);
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						moonSignInSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()),
						moonSignInSubView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()),
						moonSignInSubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()),
						moonSignInSubView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				moonSignInSubView.RewardListComponent.InitGridLayout(moonSignInSubView.RewardListComponent.InitCommonGridItem);
				moonSignInSubView.FunctionalComponent.FunctionButton.SetFunction(moonSignInSubView.FunctionExecute);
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

	protected override void OnRegisterComponent()
	{
		int num = 11;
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
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (8, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickRewardBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		GetItem(9).SetUIActive(flag);
		GetItem(10).SetUIActive(!flag);
		if (flag)
		{
			GetSpine(7).SetAnimation(0, "Idle", true);
		}
		else
		{
			GetSpine(8).SetAnimation(0, "Idle", true);
		}
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	protected override void OnRefreshView()
	{
		EventSystem.Instance.Emit(EEventName.SetActivityViewCurrency, (IReadOnlyList<int>)new _003C_003Ez__ReadOnlySingleElementList<int>((ActivityBaseData as MoonSignInData).UseItemId));
		Nullable localConfig = ActivityBaseData.LocalConfig;
		if (localConfig.HasValue)
		{
			RefreshDesc();
			RefreshTitle();
			RefreshReward();
			RefreshState();
			RefreshRewardBtnText();
			RefreshRewardBtnRedDotState();
		}
	}

	private void RefreshDesc()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Activity value = ActivityBaseData.LocalConfig.Value;
		string descTheme = value.DescTheme;
		string desc = value.Desc;
		bool flag = !StringUtils.IsEmpty(descTheme);
		TitleComponent.SetSubTitleVisible(flag);
		if (flag)
		{
			TitleComponent.SetSubTitleByTextId(descTheme);
		}
		DescriptionComponent.SetContentByTextId(desc);
	}

	private void RefreshTitle()
	{
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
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

	private void RefreshReward()
	{
		List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
		RewardListComponent.RefreshItemLayout(previewReward);
	}

	private void RefreshState()
	{
		bool flag = ActivityBaseData.IsUnLock();
		FunctionalComponent.SetPanelConditionVisible(!flag);
		if (!flag)
		{
			FunctionalComponent.SetPerformanceConditionLock(ActivityBaseData.ConditionGroupId, ActivityBaseData.Id);
		}
		FunctionalComponent.FunctionButton.SetUiActive(flag);
	}

	private void RefreshRewardBtnText()
	{
		MoonSignInData data = MoonSignInController.Instance.GetData();
		if (data != null)
		{
			GetText(5).SetText(data.GetMoonPhaseProgress(), true);
		}
	}

	private void RefreshRewardBtnRedDotState()
	{
		MoonSignInData data = MoonSignInController.Instance.GetData();
		if (data != null)
		{
			GetItem(6).SetUIActive(data.GetCanGetMoonGrandReward());
			FunctionalComponent.SetFunctionRedDotVisible(data.GetAnyRedDot());
		}
	}

	private void FunctionExecute()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.MoonSignInMainView);
			}
		});
	}

	private void OnClickRewardBtn()
	{
		if (!ActivityBaseData.GetPreGuideQuestFinishState())
		{
			int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
			UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.MoonSignInRewardView);
		}
	}
}
