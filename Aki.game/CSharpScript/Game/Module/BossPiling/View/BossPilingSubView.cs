using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View;

public class BossPilingSubView : ActivitySubViewBase
{
	private enum EDefine
	{
		CommonActivityInfoItem,
		BtnCircle
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossPilingSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BossPilingSubView bossPilingSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					bossPilingSubView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					bossPilingSubView.CommonInfoPanel.SetData(bossPilingSubView.ActivityBaseData);
					list.Add(bossPilingSubView.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)bossPilingSubView.GetItem(0)).GetOwner()));
					bossPilingSubView.BtnReward = new ButtonItem(bossPilingSubView.GetItem(1));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				bossPilingSubView.CommonInfoPanel.SetClickFunc(bossPilingSubView.OnClickedConfirm);
				bool functionRedDotVisible = BossPilingModel.Instance.GetActivityData().CheckLevelRedDot();
				bossPilingSubView.CommonInfoPanel.SetFunctionRedDotVisible(functionRedDotVisible);
				string textId = (bossPilingSubView.ActivityBaseData.GetPreGuideQuestFinishState() ? "BossPilingActivity_Go" : "JumpToQuestText");
				bossPilingSubView.CommonInfoPanel.SetBtnText(textId);
				bossPilingSubView.BtnReward.SetFunction(bossPilingSubView.OnClickedReward);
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

	protected ButtonItem BtnReward;

	protected ActivitySubViewGeneralInfo CommonInfoPanel;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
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

	protected override void OnRefreshView()
	{
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityBaseData.Id);
		CommonInfoPanel?.OnRefreshView();
		bool functionRedDotVisible = BossPilingModel.Instance.GetActivityData().CheckLevelRedDot();
		CommonInfoPanel.SetFunctionRedDotVisible(functionRedDotVisible);
		BtnReward.SetUiActive(ActivityBaseData?.IsUnLock() ?? false);
		BtnReward.UnBindRedDot();
		BtnReward.BindRedDot(ERedDotName.BossPilingReward);
		List<int> taskNumState = BossPilingModel.Instance.GetActivityData().GetTaskNumState();
		BtnReward.SetText($"{taskNumState[0]}/{taskNumState[1]}");
	}

	protected override void OnBeforeHide()
	{
		BtnReward.UnBindRedDot();
	}

	private void OnClickedReward(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.BossPilingTaskView);
	}

	private void OnClickedConfirm(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.BossPilingQuestClicked, value: true);
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.BossPilingMainView);
			}
		});
	}
}
