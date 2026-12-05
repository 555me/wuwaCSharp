using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;

public class ActivityMatchThreeSubView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityMatchThreeSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityMatchThreeSubView activityMatchThreeSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityMatchThreeSubView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					activityMatchThreeSubView.CommonInfoPanel.SetData(activityMatchThreeSubView.ActivityBaseData);
					UniTask val = activityMatchThreeSubView.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)activityMatchThreeSubView.GetItem(0)).GetOwner());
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
				activityMatchThreeSubView.CommonInfoPanel.SetClickFunc(activityMatchThreeSubView.OnClickedGo);
				activityMatchThreeSubView.CommonInfoPanel.SetBtnText("CollectActivity_Button_ahead");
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

	private ActivityMatchThreeData? MatchThreeData;

	protected ActivitySubViewGeneralInfo? CommonInfoPanel;

	protected override void OnSetData()
	{
		MatchThreeData = ActivityBaseData as ActivityMatchThreeData;
	}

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
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnActivityRedDotRefresh);
		EventSystem.Instance.Add<int>(EEventName.OnMatchThreeChallengeStateUpdate, OnChallengeStateUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnActivityRedDotRefresh);
		EventSystem.Instance.Remove<int>(EEventName.OnMatchThreeChallengeStateUpdate, OnChallengeStateUpdate);
	}

	protected override void OnStart()
	{
		RefreshProgress();
		RefreshRedDot();
	}

	protected override void OnRefreshView()
	{
		CommonInfoPanel?.OnRefreshView();
		RefreshProgress();
		RefreshRedDot();
	}

	private void RefreshProgress()
	{
		if (MatchThreeData == null)
		{
			return;
		}
		bool preGuideQuestFinishState = MatchThreeData.GetPreGuideQuestFinishState();
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(preGuideQuestFinishState);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(preGuideQuestFinishState);
		}
		if (preGuideQuestFinishState)
		{
			int completeChallengeCount = MatchThreeData.GetCompleteChallengeCount();
			int displayChallengeCount = MatchThreeData.GetDisplayChallengeCount();
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText($"{completeChallengeCount}/{displayChallengeCount}", true);
			}
		}
	}

	private void RefreshRedDot()
	{
		if (MatchThreeData != null && CommonInfoPanel != null)
		{
			CommonInfoPanel.SetFunctionRedDotVisible(MatchThreeData.GetExDataRedPointShowState());
		}
	}

	private void OnClickedGo(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (GameModeModel.Instance.IsMulti)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ConnectBan");
			}
			else if (MatchThreeData != null)
			{
				if (!MatchThreeData.GetPreGuideQuestFinishState())
				{
					int unFinishPreGuideQuestId = MatchThreeData.GetUnFinishPreGuideQuestId();
					UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
				}
				else
				{
					UiManager.Instance.OpenView(EUiViewName.MatchThreeSelectLevelView);
				}
			}
		});
	}

	private void OnActivityRedDotRefresh(int activityId)
	{
		if (MatchThreeData != null && activityId == MatchThreeData.Id)
		{
			RefreshProgress();
			RefreshRedDot();
		}
	}

	private void OnChallengeStateUpdate(int challengeId)
	{
		RefreshProgress();
		RefreshRedDot();
	}
}
