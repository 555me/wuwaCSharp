using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FightPhotoRewardView : UiViewBase
{
	private enum EComponents
	{
		ItemCaption,
		LayoutTab,
		ItemTab,
		ScrollReward,
		ItemReward,
		AnimController
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotoRewardView _003C_003E4__this;

		private List<PhotoFightRewardTab> _003CtabList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoRewardView fightPhotoRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					fightPhotoRewardView.ActivityData = fightPhotoRewardView.OpenParam as FightPhotoActivityData;
					PopupCaptionItem popupCaptionItem = new PopupCaptionItem(fightPhotoRewardView.GetItem(0));
					popupCaptionItem.SetTitle(fightPhotoRewardView.ActivityData.GetTitle());
					popupCaptionItem.SetHelpBtnActive(state: false);
					popupCaptionItem.SetCloseCallBack(fightPhotoRewardView.OnCloseBtnClick);
					fightPhotoRewardView.TabLayout = new GenericLayout<FightPhotoTaskTabItem, PhotoFightRewardTab>((UUILayoutBase)(object)fightPhotoRewardView.GetVerticalLayout(1), fightPhotoRewardView.CreateTabItem);
					fightPhotoRewardView.TaskLayout = new GenericScrollViewNew<FightPhotoTaskItem, FightPhotoTaskData>(fightPhotoRewardView.GetScrollViewWithScrollbar(3), fightPhotoRewardView.CreateTaskItem);
					_003CtabList_003E5__2 = fightPhotoRewardView.ActivityData.GetFightPhotoTaskTabList();
					UniTask val = fightPhotoRewardView.TabLayout.RefreshByDataAsync(_003CtabList_003E5__2, playGridAnim: true);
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
				PhotoFightRewardTab val3 = _003CtabList_003E5__2[0];
				fightPhotoRewardView.OnTabClickCallBack(val3.TabId);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtabList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtabList_003E5__2 = null;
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

	private FightPhotoActivityData? ActivityData;

	private int CurrentTabId;

	private GenericLayout<FightPhotoTaskTabItem, PhotoFightRewardTab> TabLayout;

	private GenericScrollViewNew<FightPhotoTaskItem, FightPhotoTaskData> TaskLayout;

	public FightPhotoRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIInturnAnimController))
		};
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	private void OnRefreshCommonActivityRedDot(int activityId)
	{
		if (activityId == ActivityData.Id)
		{
			TabLayout.RefreshWithoutDataSync();
			RefreshTaskLayout(isPlayAnim: true);
		}
	}

	private void RefreshTaskLayout(bool isPlayAnim = false)
	{
		TaskLayout.RefreshByData(ActivityData.GetTaskDataList(CurrentTabId), () =>
		{
			TaskLayout.LateScrollTo(TaskLayout.GetItemByIndex(0));
		}, isPlayAnim);
	}

	private FightPhotoTaskTabItem CreateTabItem()
	{
		return new FightPhotoTaskTabItem
		{
			activityData = ActivityData,
			OnToggleClickCallBack = OnTabClickCallBack
		};
	}

	private void OnTabClickCallBack(int tabId)
	{
		CurrentTabId = tabId;
		TabLayout.SelectGridProxyByKey(tabId);
		PlaySequence("Switch");
		RefreshTaskLayout();
	}

	private FightPhotoTaskItem CreateTaskItem()
	{
		return new FightPhotoTaskItem
		{
			OnRewardBtnClick = OnRewardBtnClick
		};
	}

	private void OnRewardBtnClick()
	{
		ActivityData.RequestTaskReward(CurrentTabId);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "ListAnim")
		{
			UUIInturnAnimController? uiInturnAnimController = GetUiInturnAnimController(5);
			if (uiInturnAnimController != null)
			{
				uiInturnAnimController.Play("", -1, false);
			}
		}
	}
}
