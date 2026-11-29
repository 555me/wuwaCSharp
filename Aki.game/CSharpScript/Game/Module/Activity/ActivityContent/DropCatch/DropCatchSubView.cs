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

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class DropCatchSubView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchSubView dropCatchSubView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_011b;
					}
					dropCatchSubView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					dropCatchSubView.CommonInfoPanel.SetData(dropCatchSubView.ActivityBaseData);
					AActor owner = ((UActorComponent)dropCatchSubView.GetItem(0)).GetOwner();
					val2 = dropCatchSubView.CommonInfoPanel.CreateThenShowByActorAsync(owner);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				dropCatchSubView.RecommendQuestTipsSubPanel = new RecommendQuestTipsSubPanel();
				val2 = dropCatchSubView.RecommendQuestTipsSubPanel.CreateThenShowByActorAsync(((UActorComponent)dropCatchSubView.GetItem(2)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val, ref this);
					return;
				}
				goto IL_011b;
				IL_011b:
				val.GetResult();
				dropCatchSubView.RecommendQuestTipsSubPanel.BindClickBtnTipsCallBack(dropCatchSubView.OnRecommendBtnClick);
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

	private RecommendQuestTipsSubPanel? RecommendQuestTipsSubPanel;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.DropCatchActivityRewardUpdate, (Action)RefreshProgress);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.DropCatchActivityRewardUpdate, (Action)RefreshProgress);
	}

	protected override void OnRefreshView()
	{
		CommonInfoPanel?.OnRefreshView();
		RefreshProgress();
		RefreshCondition();
		RefreshRecommendQuestTips();
	}

	private void ClickCommonInfo()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (GameModeModel.Instance.IsMulti)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("CoinCatch_MultiBan_Text");
			}
			else
			{
				if (ActivityBaseData?.GetPreGuideQuestFinishState() == true)
				{
					UiManager.Instance.OpenView(EUiViewName.DropCatchLevelSelectView);
				}
				else
				{
					int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
					UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
				}
				EventSystem.Instance.Emit(EEventName.RefreshActivityTab, ActivityBaseData.Id);
			}
		});
	}

	private void OnRecommendBtnClick()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("DropCatchPreQuestId");
		if (QuestNewModel.Instance.GetQuest(intConfig.Value) == null)
		{
			string stringConfig = ConfigCommonParamById.GetStringConfig("DropCatchPreQuestTips");
			ScrollingTipsController.Instance.ShowTipsByTextId(stringConfig);
		}
		UiManager.Instance.OpenView(EUiViewName.QuestView, intConfig);
	}

	private void RefreshRecommendQuestTips()
	{
		bool flag = IsShowPreOpenTips();
		RecommendQuestTipsSubPanel.SetUiActive(flag);
		if (flag)
		{
			string stringConfig = ConfigCommonParamById.GetStringConfig("DropCatchPreQuestTips");
			RecommendQuestTipsSubPanel.SetTipsTxtByTextId(stringConfig);
		}
	}

	private bool IsShowPreOpenTips()
	{
		bool flag = ActivityBaseData.IsUnLock();
		bool flag2 = ActivityBaseData.CanPreOpen();
		return !flag & flag2;
	}

	private void RefreshCondition()
	{
		ActivityFunctionalTypeA? functional = CommonInfoPanel.GetFunctional();
		ActivityFunctionAreaParams parameters = new ActivityFunctionAreaParams
		{
			UnlockBtnTextId = "LongShanStage_Join01",
			UnlockBtnFunction = ClickCommonInfo
		};
		functional.RefreshGeneralPerformance(parameters);
	}

	private void RefreshProgress()
	{
		if (ActivityBaseData is DropCatchActivityData dropCatchActivityData)
		{
			int finishLevelCount = dropCatchActivityData.GetFinishLevelCount();
			int value = DropCatchConfig.Instance.GetDropCatchGameplayByActivityId(dropCatchActivityData.Id)?.Count ?? 0;
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText($"<color=#81e869>{finishLevelCount}</color>/{value}", true);
			}
			bool canReceive = dropCatchActivityData.GetCanReceive();
			CommonInfoPanel?.GetFunctional()?.FunctionButton?.SetRedDotVisible(canReceive);
		}
	}
}
