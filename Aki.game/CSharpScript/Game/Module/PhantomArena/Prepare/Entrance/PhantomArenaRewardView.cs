using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaRewardView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponent
	{
		public const int ItemCaption = 0;

		public const int ScrollLayoutTask = 1;

		public const int ItemTask = 2;

		public const int LayoutTab = 3;

		public const int TextTip = 4;

		public const int BtnReward = 5;

		public const int BtnDetail = 6;

		public const int TextTime = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaRewardView phantomArenaRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaRewardView.ActivityId = (int)phantomArenaRewardView.OpenParam;
					PopupCaptionItem popupCaptionItem = new PopupCaptionItem(phantomArenaRewardView.GetItem(0));
					popupCaptionItem.SetHelpBtnActive(state: false);
					popupCaptionItem.SetCloseCallBack(phantomArenaRewardView.OnCloseBtnClick);
					phantomArenaRewardView.TabLayout = new GenericLayout<PhantomBattleTaskTabItem, int>((UUILayoutBase)(object)phantomArenaRewardView.GetHorizontalLayout(3), phantomArenaRewardView.CreateTaskTabItem);
					phantomArenaRewardView.TaskLayout = new GenericScrollViewNew<PhantomBattleTaskItem, PhantomArenaTaskData>(phantomArenaRewardView.GetScrollViewWithScrollbar(1), phantomArenaRewardView.CreateTaskItem);
					phantomArenaRewardView.TabTypeList = PhantomArenaModel.Instance.GetTaskTabList(phantomArenaRewardView.ActivityId);
					UniTask val = phantomArenaRewardView.TabLayout.RefreshByDataAsync(phantomArenaRewardView.TabTypeList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
				phantomArenaRewardView.CurrentTypeIndex = phantomArenaRewardView.TabTypeList[0];
				phantomArenaRewardView.OnClickTab(phantomArenaRewardView.CurrentTypeIndex);
				UUIText? text = phantomArenaRewardView.GetText(7);
				if (text != null)
				{
					((UUIItem)text).SetUIActive(false);
				}
				phantomArenaRewardView.RefreshLeftButton();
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

	private int ActivityId;

	private GenericLayout<PhantomBattleTaskTabItem, int> TabLayout;

	private GenericScrollViewNew<PhantomBattleTaskItem, PhantomArenaTaskData> TaskLayout;

	private int CurrentTypeIndex;

	protected List<int> TabTypeList = new List<int>();

	private List<PhantomArenaTaskData> DataList = new List<PhantomArenaTaskData>();

	private ActivityTask? SpecialTask;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(OnDetailBtnClick)),
			(5, new Action(OnRewardBtnClick))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnPhantomArenaTaskAwardUpdate, OnGetRewardUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaTaskAwardUpdate, (Delegate)new Action<int>(OnGetRewardUpdate));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshLeftButton()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		SpecialTask = PhantomArenaModel.Instance.GetSpecialTask(ActivityId);
		if (SpecialTask != null)
		{
			UUIButtonComponent? button = GetButton(6);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive((int)SpecialTask.Status != 1);
			}
			UUIButtonComponent? button2 = GetButton(5);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive((int)SpecialTask.Status == 1);
			}
			Nullable taskConfigById = PhantomArenaConfig.Instance.GetTaskConfigById(SpecialTask.Id);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(4);
			PhantomBattleTask value = taskConfigById.Value;
			instance.SetLocalTextNew(text, value.Desc);
		}
	}

	private void RefreshScrollView(int tabIndex)
	{
		DataList.Clear();
		DataList = PhantomArenaModel.Instance.GetTaskDataByTabId(tabIndex, ActivityId);
		TaskLayout.RefreshByData(DataList, () =>
		{
			TaskLayout.ScrollToTop(0);
		}, playGridAnim: true);
	}

	private PhantomBattleTaskTabItem CreateTaskTabItem()
	{
		return new PhantomBattleTaskTabItem
		{
			OnClickedCb = OnClickTab,
			ActivityId = ActivityId
		};
	}

	private void OnClickTab(int index)
	{
		for (int i = 0; i < TabTypeList.Count; i++)
		{
			TabLayout.GetLayoutItemByIndex(i).SetToggleState(index == TabTypeList[i], bFire: false);
		}
		CurrentTypeIndex = index;
		RefreshScrollView(CurrentTypeIndex);
	}

	private void OnGetRewardUpdate(int activityId)
	{
		for (int i = 0; i < TabTypeList.Count; i++)
		{
			TabLayout.GetLayoutItemByIndex(i).RefreshRedDot();
		}
		RefreshScrollView(CurrentTypeIndex);
		RefreshLeftButton();
	}

	private PhantomBattleTaskItem CreateTaskItem()
	{
		return new PhantomBattleTaskItem();
	}

	private void OnDetailBtnClick()
	{
		int rewardItemId = PhantomArenaModel.Instance.GetRewardItemId(ActivityId);
		ItemController.Instance.OpenItemTipsByItemId(rewardItemId);
	}

	private void OnRewardBtnClick()
	{
		if (SpecialTask != null)
		{
			PhantomArenaController.Instance.TaskRewardRequest(SpecialTask.Id);
		}
		else
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)72, "特殊奖励不存在", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
