using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryActivityView : ActivitySubViewBase
{
	private enum EComponent
	{
		CommonActionInfo,
		ItemLimitRewardBtn,
		ItemPermanentRewardBtn,
		MaleSpine,
		FemaleSpine,
		MaleItem,
		FemaleItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryActivityView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryActivityView CS_0024_003C_003E8__locals19 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals19.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					CS_0024_003C_003E8__locals19.CommonInfoPanel.SetData(CS_0024_003C_003E8__locals19.ActivityBaseData);
					UniTask val = CS_0024_003C_003E8__locals19.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals19.CommonInfoPanel.SetBtnText("LongShanStage_Join01");
				CS_0024_003C_003E8__locals19.CommonInfoPanel.SetClickFunc((ActivityBaseData? _) =>
				{
					CS_0024_003C_003E8__locals19.OnConfirmBtnClick();
				});
				CS_0024_003C_003E8__locals19.CommonInfoPanel.HideRemainTime();
				CS_0024_003C_003E8__locals19.LimitRewardBtn = new ButtonItem(CS_0024_003C_003E8__locals19.GetItem(1));
				CS_0024_003C_003E8__locals19.LimitRewardBtn.SetFunction(CS_0024_003C_003E8__locals19.OnLimitRewardBtnClick);
				UUIItem? item = CS_0024_003C_003E8__locals19.GetItem(1);
				if (item != null)
				{
					item.SetUIActive(CS_0024_003C_003E8__locals19.ActivityBaseData.CheckIfInLimitTime());
				}
				CS_0024_003C_003E8__locals19.PermanentRewardBtn = new ButtonItem(CS_0024_003C_003E8__locals19.GetItem(2));
				CS_0024_003C_003E8__locals19.PermanentRewardBtn.SetFunction(CS_0024_003C_003E8__locals19.OnPermanentRewardBtnClick);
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

	protected ActivitySubViewGeneralInfo? CommonInfoPanel;

	private ButtonItem? LimitRewardBtn;

	private ButtonItem? PermanentRewardBtn;

	protected new HonamiStoryActivityData? ActivityBaseData => base.ActivityBaseData as HonamiStoryActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 7;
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
		span[num2] = (4, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		SwitchGenderItem();
	}

	protected override void OnRefreshView()
	{
		RefreshPermanentScore();
		RefreshCondition();
		CommonInfoPanel.SetFunctionRedDotVisible(ActivityBaseData.CheckAllFunctionRedDot());
		PermanentRewardBtn.SetRedDotVisible(ActivityBaseData.IsPermanentTaskHasRedDot());
		LimitRewardBtn.SetRedDotVisible(ActivityBaseData.IsLimitTaskHasRedDot());
	}

	protected override void OnTimer(float _)
	{
		RefreshTimeText();
	}

	private void RefreshTimeText()
	{
		bool uIActive = ActivityBaseData.CheckIfInLimitTime();
		GetItem(1).SetUIActive(uIActive);
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityBaseData.EndRewardTime, "{0}");
		LimitRewardBtn?.SetText(remainTimeText);
	}

	private void SwitchGenderItem()
	{
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		GetItem(5).SetUIActive(flag);
		GetItem(6).SetUIActive(!flag);
		GetSpine(3).SetAutoPlay(false);
		GetSpine(4).SetAutoPlay(false);
		if (flag)
		{
			GetSpine(3).SetAutoPlay(true);
		}
		else
		{
			GetSpine(4).SetAutoPlay(true);
		}
	}

	private void RefreshPermanentScore()
	{
		int count = ActivityBaseData.GetPermanentTaskIdsByState(EActivityTaskState.FinishedAndClaimed).Count;
		int permanentTaskTotalNum = ActivityBaseData.GetPermanentTaskTotalNum();
		PermanentRewardBtn.SetText(count + "/" + permanentTaskTotalNum);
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

	private void OnConfirmBtnClick()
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
				int markId = ActivityBaseData.MarkId;
				WorldMapViewOpenParams data = new WorldMapViewOpenParams
				{
					MarkId = markId,
					MarkType = EMarkType.SmallTeleport
				};
				WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
			}
		});
	}

	private void OnLimitRewardBtnClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.HonamiStoryLimitTaskView);
	}

	private void OnPermanentRewardBtnClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.HonamiStoryPermanentTaskView);
	}
}
