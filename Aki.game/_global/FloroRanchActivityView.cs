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

public class FloroRanchActivityView : ActivitySubViewBase
{
	private class EComponents
	{
		public const int CommonActionInfo = 0;

		public const int ItemLimitRewardBtn = 1;

		public const int ItemPermanentRewardBtn = 2;

		public const int Spine = 3;

		public const int ItemRecommendQuest = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchActivityView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchActivityView floroRanchActivityView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					floroRanchActivityView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					floroRanchActivityView.CommonInfoPanel.SetData(floroRanchActivityView.ActivityData);
					list.Add(floroRanchActivityView.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)floroRanchActivityView.GetItem(0)).GetOwner()));
					UUIItem item = floroRanchActivityView.GetItem(4);
					floroRanchActivityView.RecommendQuestTipsSubPanel = new RecommendQuestTipsSubPanel();
					list.Add(floroRanchActivityView.RecommendQuestTipsSubPanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					floroRanchActivityView.RecommendQuestTipsSubPanel.BindClickBtnTipsCallBack(floroRanchActivityView.OnRecommendBtnClick);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				floroRanchActivityView.CommonInfoPanel?.SetBtnText("LongShanStage_Join01");
				floroRanchActivityView.CommonInfoPanel?.SetClickFunc(floroRanchActivityView.OnConfirmBtnClick);
				floroRanchActivityView.CommonInfoPanel?.HideRemainTime();
				floroRanchActivityView.LimitRewardBtn = new ButtonItem(floroRanchActivityView.GetItem(1));
				floroRanchActivityView.LimitRewardBtn.SetFunction(floroRanchActivityView.OnLimitRewardBtnClick);
				UUIItem? item2 = floroRanchActivityView.GetItem(1);
				if (item2 != null)
				{
					item2.SetUIActive(floroRanchActivityView.ActivityData.IsInLimitTime());
				}
				floroRanchActivityView.PermanentRewardBtn = new ButtonItem(floroRanchActivityView.GetItem(2));
				floroRanchActivityView.PermanentRewardBtn.SetFunction(floroRanchActivityView.OnPermanentRewardBtnClick);
				floroRanchActivityView.GetSpine(3).AnimationComplete.Add((Action<UTrackEntry>)floroRanchActivityView.OnAnimationComplete);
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

	protected FloroRanchActivityData ActivityData;

	protected ActivitySubViewGeneralInfo? CommonInfoPanel;

	private RecommendQuestTipsSubPanel? RecommendQuestTipsSubPanel;

	private ButtonItem? LimitRewardBtn;

	private ButtonItem? PermanentRewardBtn;

	private TimerHandle? TimerHandle;

	protected override void OnSetData()
	{
		ActivityData = (FloroRanchActivityData)ActivityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		span[num2] = (3, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnBeforeShow()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		RefreshTimeText();
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			RefreshTimeText();
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnRefreshView()
	{
		RefreshCondition();
		CommonInfoPanel?.SetFunctionRedDotVisible(ActivityData.CheckRedDot());
		PermanentRewardBtn?.SetRedDotVisible(ActivityData.IsPermanentTaskHasRedDot());
		LimitRewardBtn?.SetRedDotVisible(ActivityData.IsLimitTaskHasRedDot());
		string permanentRewardProgress = ActivityData.GetPermanentRewardProgress();
		PermanentRewardBtn?.SetText(permanentRewardProgress);
		RefreshRecommendQuestTips();
		USpineSkeletonAnimationComponent? spine = GetSpine(3);
		if (spine != null)
		{
			spine.SetAnimation(0, "star", false);
		}
	}

	private void RefreshTimeText()
	{
		if (!ActivityData.IsInLimitTime() && TimerHandle != null)
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(ActivityData.IsInLimitTime());
			}
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityData.GetLimitTimeActivityEndTime(), "{0}");
		LimitRewardBtn?.SetText(remainTimeText);
	}

	private void RefreshCondition()
	{
		ActivityFunctionalTypeA? functional = CommonInfoPanel.GetFunctional();
		ActivityFunctionAreaParams parameters = new ActivityFunctionAreaParams
		{
			UnlockBtnTextId = "LongShanStage_Join01",
			UnlockBtnFunction = OnConfirmBtnClick
		};
		functional.RefreshGeneralPerformance(parameters);
	}

	private void RefreshRecommendQuestTips()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !ActivityData.IsRecommendQuestFinished();
		RecommendQuestTipsSubPanel.SetUiActive(flag);
		if (flag)
		{
			FloroRanchActivity floroRanchParamConfig = ActivityData.GetFloroRanchParamConfig();
			string recommendQuestLabel = floroRanchParamConfig.RecommendQuestLabel;
			RecommendQuestTipsSubPanel.SetTipsTxtByTextId(recommendQuestLabel);
		}
	}

	protected override void OnBeforeHide()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		USpineSkeletonAnimationComponent? spine = GetSpine(3);
		if (spine != null)
		{
			spine.AnimationComplete.Remove((Action<UTrackEntry>)OnAnimationComplete);
		}
	}

	private void OnConfirmBtnClick(ActivityBaseData? data)
	{
		OnConfirmBtnClick();
	}

	private void OnConfirmBtnClick()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (GameModeModel.Instance.IsMulti)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ConnectBan");
			}
			else if (ActivityData.GetIsReadComic())
			{
				UiManager.Instance.OpenView(EUiViewName.FloroRanchMainView, ActivityData);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.FloroRanchComicView);
			}
		});
	}

	private void OnLimitRewardBtnClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.FloroRanchLimitRewardView);
	}

	private void OnPermanentRewardBtnClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.FloroRanchPermanentRewardView);
	}

	private void OnRecommendBtnClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DirectTrainRecommendQuest);
		Action value = () =>
		{
			int? recommendQuestLinkId = ActivityData.GetRecommendQuestLinkId();
			UiManager.Instance.OpenView(EUiViewName.QuestView, recommendQuestLinkId);
		};
		confirmBoxDataNew.FunctionMap[2] = value;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnAnimationComplete(UTrackEntry? entry)
	{
		if (entry != null && entry.getAnimationName() == "star")
		{
			USpineSkeletonAnimationComponent? spine = GetSpine(3);
			if (spine != null)
			{
				spine.SetAnimation(0, "idle", true);
			}
		}
	}
}
