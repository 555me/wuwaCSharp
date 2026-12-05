using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RegressBpRewardTabView : UiTabViewBase, IRegressBpTabView
{
	private class EComponents
	{
		public const int SpriteLock = 0;

		public const int RewardScroll = 1;

		public const int Item = 2;

		public const int StageRewardItem = 3;

		public const int BtnPay = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RegressBpRewardTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RegressBpRewardTabView CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILoopScrollViewComponent? loopScrollViewComponent = CS_0024_003C_003E8__locals9.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals9.GetItem(2)).GetOwner();
					CS_0024_003C_003E8__locals9.LoopScrollView = new LoopScrollView<RegressBpRewardItem, ActivityRegressTaskScoreRewardGridData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CS_0024_003C_003E8__locals9.OnCreateRewardItem);
					CS_0024_003C_003E8__locals9.StageRewardView = new RegressBpRewardItem();
					UniTask val = CS_0024_003C_003E8__locals9.StageRewardView.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals9.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals9.LoopScrollView.BindOnScrollValueChanged((FVector2D _) =>
				{
					CS_0024_003C_003E8__locals9.OnScrollViewScrollValueChanged();
				});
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

	private LoopScrollView<RegressBpRewardItem, ActivityRegressTaskScoreRewardGridData>? LoopScrollView;

	private RegressBpRewardItem? StageRewardView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(OnClickBtnPay)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshView(playAnim: true);
	}

	public void RefreshBtnClaimVisible(UUIItem uiItem)
	{
		uiItem.SetUIActive(ActivityRegressModel.Instance.ActivityData.CheckRegressScoreRewardReached());
	}

	public void OnClickBtnClaimAll()
	{
		ActivityRegressController.Instance.RequestAllTaskScoreRewards();
	}

	private RegressBpRewardItem OnCreateRewardItem()
	{
		return new RegressBpRewardItem();
	}

	public void RefreshView(bool playAnim = false)
	{
		if (LoopScrollView != null)
		{
			List<ActivityRegressTaskScoreRewardGridData> regressMainTaskScoreRewardGridDataArr = ActivityRegressModel.Instance.GetRegressMainTaskScoreRewardGridDataArr();
			regressMainTaskScoreRewardGridDataArr.Sort((ActivityRegressTaskScoreRewardGridData a, ActivityRegressTaskScoreRewardGridData b) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				RegressBonusReward value = a.Config.Value;
				int needScore = value.NeedScore;
				value = b.Config.Value;
				return needScore - value.NeedScore;
			});
			LoopScrollView.RefreshByData(regressMainTaskScoreRewardGridDataArr, keepContentPosition: false, null, playAnim);
			RefreshStageReward(forceRefresh: true);
			((UUIItem)GetSprite(0)).SetUIActive(!ActivityRegressModel.Instance.ActivityData.IsPayRewardUnlock());
			((UUISelectableComponent)GetButton(4)).SetSelfInteractive(!ActivityRegressModel.Instance.ActivityData.IsPayRewardUnlock());
		}
	}

	private void OnScrollViewScrollValueChanged()
	{
		RefreshStageReward();
	}

	private void RefreshStageReward(bool forceRefresh = false)
	{
		int endGridIndex = LoopScrollView.EndGridIndex;
		int num = (int)(Math.Ceiling((double)endGridIndex / 10.0) * 10.0 - 1.0);
		ActivityRegressTaskScoreRewardGridData activityRegressTaskScoreRewardGridData = LoopScrollView.TryGetCachedData(num);
		if (activityRegressTaskScoreRewardGridData == null)
		{
			num = endGridIndex;
			activityRegressTaskScoreRewardGridData = LoopScrollView.TryGetCachedData(num);
		}
		if (StageRewardView.GridIndex != num || forceRefresh)
		{
			StageRewardView.GridIndex = num;
			StageRewardView.Refresh(activityRegressTaskScoreRewardGridData, isSelected: false, StageRewardView.GridIndex);
		}
	}

	private void OnClickBtnPay()
	{
		ActivityRegressModel.Instance.ActivityData.SetBpPayButtonRedDotChecked();
		UiManager.Instance.OpenView(EUiViewName.RegressBpPayView, null, (bool success, int viewId) =>
		{
			UiManager.Instance.GetViewByName(EUiViewName.ActivityRegressMainView)?.AddChildViewById(viewId);
		});
	}
}
