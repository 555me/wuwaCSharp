using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Activity;

public class ActivitySubViewKurotato : ActivitySubViewBase
{
	private enum EComponents
	{
		CommonActionInfo,
		LimitedTimeRewardBtn,
		NormalRewardBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewKurotato _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewKurotato activitySubViewKurotato = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activitySubViewKurotato.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					activitySubViewKurotato.CommonInfoPanel.SetData(activitySubViewKurotato.ActivityBaseData);
					activitySubViewKurotato.CommonInfoPanel.SetClickFunc(activitySubViewKurotato.OnEnterBtnClick);
					activitySubViewKurotato.LimitedTimeRewardBtn = new KurotatoLimitTimeRewardButton();
					activitySubViewKurotato.NormalRewardBtn = new KurotatoNormalRewardButton();
					activitySubViewKurotato.LimitedTimeRewardBtn.ClickCallback = activitySubViewKurotato.OnLimitedTimeRewardBtnClick;
					activitySubViewKurotato.NormalRewardBtn.ClickCallback = activitySubViewKurotato.OnNormalRewardBtnClick;
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						activitySubViewKurotato.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)activitySubViewKurotato.GetItem(0)).GetOwner()),
						activitySubViewKurotato.LimitedTimeRewardBtn.CreateThenShowByActorAsync(((UActorComponent)activitySubViewKurotato.GetItem(1)).GetOwner()),
						activitySubViewKurotato.NormalRewardBtn.CreateThenShowByActorAsync(((UActorComponent)activitySubViewKurotato.GetItem(2)).GetOwner())
					});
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
				activitySubViewKurotato.LimitedTimeRewardBtn.SetLimitTimeTextShow(isShow: true);
				activitySubViewKurotato.NormalRewardBtn.SetLimitTimeTextShow(isShow: false);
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

	protected KurotatoLimitTimeRewardButton? LimitedTimeRewardBtn;

	protected KurotatoNormalRewardButton? NormalRewardBtn;

	protected new KurotatoActivityData? ActivityBaseData => base.ActivityBaseData as KurotatoActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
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
		OnRefreshView();
		NormalRewardBtn?.BindRedDot();
		LimitedTimeRewardBtn?.BindRedDot();
		bool flag = ActivityBaseData.IsUnLock();
		bool flag2 = ActivityBaseData.CheckIfInLimitTime();
		GetItem(1).SetUIActive(flag & flag2);
		GetItem(2).SetUIActive(flag);
	}

	protected override void OnBeforeHide()
	{
		NormalRewardBtn?.UnBindRedDot();
		LimitedTimeRewardBtn?.UnBindRedDot();
	}

	protected override void OnTimer(float gap)
	{
		RefreshBottomTimeText();
	}

	protected override void OnRefreshView()
	{
		CommonInfoPanel?.OnRefreshView();
		CommonInfoPanel?.SetFunctionRedDotVisible(GetFunctionRedDotState());
		if (ActivityBaseData.GetUnFinishPreGuideQuestId() > 0)
		{
			CommonInfoPanel.SetBtnText("Kurotato_Task_Go_To");
		}
		else
		{
			CommonInfoPanel.SetBtnText("Kurotato_Go_To");
		}
		var (curNum, totalNum) = ActivityBaseData.GetNormalRewardProgress();
		NormalRewardBtn.SetProgressNumText(curNum, totalNum);
		var (curNum2, totalNum2) = ActivityBaseData.GetLimitedTimeRewardProgress();
		LimitedTimeRewardBtn.SetProgressNumText(curNum2, totalNum2);
	}

	private void RefreshBottomTimeText()
	{
		bool flag = ActivityBaseData.CheckIfInLimitTime();
		bool flag2 = ActivityBaseData.IsUnLock();
		GetItem(1).SetUIActive(flag2 & flag);
		if (flag)
		{
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityBaseData.EndRewardTime, "{0}");
			LimitedTimeRewardBtn.SetLimitTimeText(remainTimeText ?? "");
		}
	}

	private bool GetFunctionRedDotState()
	{
		return ActivityBaseData.IsActHaveRedDot();
	}

	private void OnEnterBtnClick(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (GameModeModel.Instance.IsMulti)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MowingTowerMultiTips");
			}
			else if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.KurotatoMainView, ActivityBaseData);
			}
		});
	}

	private void OnLimitedTimeRewardBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.KurotatoLimitedTimeRewardView);
	}

	private void OnNormalRewardBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.KurotatoNormalRewardView);
	}
}
