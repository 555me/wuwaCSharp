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

namespace CSharpScript.Game.Module.Activity;

public class GuQinActivitySubView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int UiItemComActivityInfo = 0;

		public const int PnlProgress = 1;

		public const int TextProgress = 2;

		public const int PreOpenTipsItem = 3;

		public const int PnlUnlockTips = 4;

		public const int TextUnlockTips = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuQinActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuQinActivitySubView guQinActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					guQinActivitySubView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					guQinActivitySubView.CommonInfoPanel.SetData(guQinActivitySubView.ActivityBaseData);
					guQinActivitySubView.RecommendQuestTipsSubPanel = new RecommendQuestTipsSubPanel();
					guQinActivitySubView.RecommendQuestTipsSubPanel.BindClickBtnTipsCallBack(guQinActivitySubView.OnRecommendBtnClick);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						guQinActivitySubView.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)guQinActivitySubView.GetItem(0)).GetOwner()),
						guQinActivitySubView.RecommendQuestTipsSubPanel.CreateThenShowByActorAsync(((UActorComponent)guQinActivitySubView.GetItem(3)).GetOwner())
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
				guQinActivitySubView.CommonInfoPanel.GetFunctional().FunctionButton.SetExtraFunction(guQinActivitySubView.ExtraButtonFunction);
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

	private ActivitySubViewGeneralInfo? CommonInfoPanel;

	private RecommendQuestTipsSubPanel? RecommendQuestTipsSubPanel;

	protected new GuQinActivityData ActivityBaseData => (GuQinActivityData)base.ActivityBaseData;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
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

	protected override void OnRefreshView()
	{
		RefreshCondition();
		bool functionRedDotVisible = ActivityBaseData.HasRedDot() || ActivityBaseData.GetButtonRedPointShowState();
		CommonInfoPanel?.SetFunctionRedDotVisible(functionRedDotVisible);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(ActivityBaseData.HasNewQuestRedDot());
		}
		bool uIActive = ActivityBaseData.IsUnLock();
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive);
		}
		(int, int) progress = ActivityBaseData.GetProgress();
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"{progress.Item1}/{progress.Item2}", true);
		}
		RefreshRecommendQuestTips();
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
			if (GameModeModel.Instance.IsMulti)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ConnectBan");
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.GuQinActivityMainView, ActivityBaseData);
			}
		});
	}

	private void RefreshRecommendQuestTips()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !ActivityBaseData.IsRecommendQuestFinished();
		RecommendQuestTipsSubPanel.SetUiActive(flag);
		if (flag)
		{
			GuQinActivityParam guQinActivityParamConfig = ActivityBaseData.GetGuQinActivityParamConfig();
			string recommendQuestLabel = guQinActivityParamConfig.RecommendQuestLabel;
			RecommendQuestTipsSubPanel.SetTipsTxtByTextId(recommendQuestLabel);
		}
	}

	private void OnRecommendBtnClick()
	{
		int? recommendQuestLinkId = ActivityBaseData.GetRecommendQuestLinkId();
		if (!recommendQuestLinkId.HasValue || QuestNewModel.Instance.GetQuest(recommendQuestLinkId.Value) == null)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GuQinActivity_QuestNotAcceptedTips");
		}
		UiManager.Instance.OpenView(EUiViewName.QuestView, recommendQuestLinkId);
	}

	private void ExtraButtonFunction()
	{
		if (!ActivityBaseData.SaveFirstCheckRedDotState(EGuQinActivityCheckSaveFlag.PreOpen))
		{
			OnRefreshView();
		}
	}
}
