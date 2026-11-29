using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.FarmGold;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FarmGoldSubView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int InfoItem = 0;

		public const int RewardButton = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FarmGoldSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FarmGoldSubView CS_0024_003C_003E8__locals13 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals13.InfoComponent = new ActivitySubViewGeneralInfo();
					CS_0024_003C_003E8__locals13.InfoComponent.SetData(CS_0024_003C_003E8__locals13.ActivityBaseData);
					CS_0024_003C_003E8__locals13.InfoComponent.SetClickFunc(CS_0024_003C_003E8__locals13.FunctionExecute);
					CS_0024_003C_003E8__locals13.InfoComponent.SetRewardButtonFunction(CS_0024_003C_003E8__locals13.OnClickBtnReward);
					UniTask val = CS_0024_003C_003E8__locals13.InfoComponent.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals13.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals13.RewardButtonItem = new ButtonItem(CS_0024_003C_003E8__locals13.GetItem(1));
				CS_0024_003C_003E8__locals13.RewardButtonItem.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals13.OnClickRewardButtonItem();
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

	private FarmGoldData? FarmGoldDataField;

	private ActivitySubViewGeneralInfo? InfoComponent;

	private ButtonItem? RewardButtonItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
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

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add<int>(EEventName.FarmGoldRefreshRewardRedDot, OnFarmGoldOrCommonRedDot);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnFarmGoldOrCommonRedDot);
		EventSystem.Instance.Add<IActivityRewardViewData>(EEventName.RefreshCommonActivityRewardPopUpView, OnRefreshRewardPopUp);
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		EventSystem.Instance.Remove<int>(EEventName.FarmGoldRefreshRewardRedDot, OnFarmGoldOrCommonRedDot);
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnFarmGoldOrCommonRedDot);
		EventSystem.Instance.Remove<IActivityRewardViewData>(EEventName.RefreshCommonActivityRewardPopUpView, OnRefreshRewardPopUp);
	}

	private void OnFarmGoldOrCommonRedDot(int id)
	{
		RefreshRedDot();
	}

	private void OnClickRewardButtonItem()
	{
		OnClickBtnReward();
	}

	private void OnClickBtnReward()
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityRewardPopUpView, FarmGoldDataField.GetRewardPopUpViewData(), (bool success, int viewId) =>
		{
			UiManager.Instance.GetViewByName(EUiViewName.CommonActivityView)?.AddChildViewById(viewId);
		});
	}

	protected override void OnStart()
	{
		FarmGoldDataField = ActivityBaseData as FarmGoldData;
	}

	protected override void OnBeforeShow()
	{
		UnBindFarmGoldRedDot();
		RewardButtonItem?.BindRedDot(ERedDotName.FarmGoldReward, ActivityBaseData?.Id ?? 0);
	}

	protected override void OnRefreshView()
	{
		RefreshGoBtnText();
		RefreshRewardButtonText();
		RefreshRedDot();
	}

	private void RefreshGoBtnText()
	{
		if (ActivityBaseData.GetUnFinishPreGuideQuestId() > 0)
		{
			InfoComponent.SetBtnText("Activity_103300004_GoGuideQuest");
		}
		else
		{
			InfoComponent.SetBtnText("PrefabTextItem_2701983798_Text");
		}
	}

	private void RefreshRewardButtonText()
	{
		(int, int)? tuple = FarmGoldDataField?.GetAllRewardClaimedAndTotalNum();
		if (tuple.HasValue)
		{
			RewardButtonItem?.SetText($"{tuple.Value.Item1}/{tuple.Value.Item2}");
		}
	}

	private void FunctionExecute(ActivityBaseData? data)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
			if (unFinishPreGuideQuestId > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				FarmGoldMapMark farmGoldMarkByActivityId = FarmGoldConfig.Instance.GetFarmGoldMarkByActivityId(ActivityBaseData.Id);
				int entranceId = farmGoldMarkByActivityId.EntranceId;
				if (entranceId > 0)
				{
					UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.EnterEntrance(entranceId));
				}
			}
		});
	}

	private void RefreshRedDot()
	{
		bool flag = FarmGoldDataField.EntranceRedDot();
		bool preGuideQuestFinishState = FarmGoldDataField.GetPreGuideQuestFinishState();
		InfoComponent.SetFunctionRedDotVisible(preGuideQuestFinishState & flag);
	}

	private void OnRefreshRewardPopUp(IActivityRewardViewData data)
	{
		if (FarmGoldDataField != null)
		{
			RefreshRewardButtonText();
		}
	}

	protected override void OnBeforeHide()
	{
		UnBindFarmGoldRedDot();
	}

	private void UnBindFarmGoldRedDot()
	{
		RewardButtonItem?.UnBindRedDot();
	}
}
