using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CumulativeShopTaskView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CumulativeShopTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CumulativeShopTaskView CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = CS_0024_003C_003E8__locals5.GetItem(0);
					CS_0024_003C_003E8__locals5.CaptionItem = new PopupCaptionItem();
					UniTask val = CS_0024_003C_003E8__locals5.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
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
				CS_0024_003C_003E8__locals5.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals5.CloseMe();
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

	private GenericScrollViewNew<CumulativeShopTaskTabItem, int>? TabScrollView;

	private LoopScrollView<CumulativeShopTaskItem, int>? TaskLoopScrollView;

	private UUIExtendToggle? LastSelectToggle;

	private PopupCaptionItem? CaptionItem;

	private int CurrentSelectTabIndex;

	public CumulativeShopTaskView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(4, typeof(UUIScrollViewWithScrollbarComponent))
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

	protected override void OnStart()
	{
		TabScrollView = new GenericScrollViewNew<CumulativeShopTaskTabItem, int>(GetScrollViewWithScrollbar(4), InitTabItem);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		TaskLoopScrollView = new LoopScrollView<CumulativeShopTaskItem, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitTaskItem);
		CaptionItem.SetTitleLocalText("Activity_105100001_QuestList_Desc");
	}

	protected override void OnBeforeShow()
	{
		CumulativeShopController.Instance.ConsumptiveActivityInfoRequest();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.CumulativeShopTaskRefresh, (Delegate)new Action<int>(OnCumulativeShopTaskRefresh));
		EventSystem.Instance.Add(EEventName.CumulativeShopTaskViewDataRefresh, (Action)CumulativeShopTaskViewDataRefresh);
		EventSystem.Instance.Add(EEventName.OnActivityUpdate, (Action)OnActivityUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.CumulativeShopTaskRefresh, (Delegate)new Action<int>(OnCumulativeShopTaskRefresh));
		EventSystem.Instance.Remove(EEventName.CumulativeShopTaskViewDataRefresh, (Action)CumulativeShopTaskViewDataRefresh);
		EventSystem.Instance.Remove(EEventName.OnActivityUpdate, (Action)OnActivityUpdate);
	}

	private CumulativeShopTaskTabItem InitTabItem()
	{
		return new CumulativeShopTaskTabItem
		{
			OnClickBack = OnClickTabBack
		};
	}

	private CumulativeShopTaskItem InitTaskItem()
	{
		return new CumulativeShopTaskItem();
	}

	private void OnClickTabBack(int tabIndex, UUIExtendToggle toggle)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? lastSelectToggle = LastSelectToggle;
		if (lastSelectToggle != null)
		{
			lastSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		LastSelectToggle = toggle;
		CurrentSelectTabIndex = tabIndex;
		List<int> tabTaskList = CumulativeShopController.Instance.GetCumulativeShopData().GetTabTaskList(tabIndex);
		TaskLoopScrollView.RefreshByData(tabTaskList ?? new List<int>());
		UUIInturnAnimController uiAnimController = TaskLoopScrollView.GetUiAnimController();
		if (uiAnimController != null)
		{
			uiAnimController.Play("", -1, false);
		}
	}

	private void CumulativeShopTaskRefresh()
	{
		List<int> tabTaskList = CumulativeShopController.Instance.GetCumulativeShopData().GetTabTaskList(CurrentSelectTabIndex);
		TaskLoopScrollView.RefreshByData(tabTaskList ?? new List<int>());
		UUIInturnAnimController uiAnimController = TaskLoopScrollView.GetUiAnimController();
		if (uiAnimController != null)
		{
			uiAnimController.Play("", -1, false);
		}
	}

	private void OnCumulativeShopTaskRefresh(int tabIndex)
	{
		CumulativeShopTaskRefresh();
	}

	private void OnActivityUpdate()
	{
		CumulativeShopData cumulativeShopData = CumulativeShopController.Instance.GetCumulativeShopData();
		if (cumulativeShopData == null || !cumulativeShopData.CheckIfInOpenTime())
		{
			ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
		}
	}

	private void CumulativeShopTaskViewDataRefresh()
	{
		List<int> taskTabList = new List<int>(CumulativeShopController.Instance.GetCumulativeShopData().TaskTabMap.Keys);
		taskTabList.Sort((int a, int b) => a - b);
		TabScrollView.RefreshByData(taskTabList, () =>
		{
			CumulativeShopData cumulativeShopData = CumulativeShopController.Instance.GetCumulativeShopData();
			bool flag = false;
			for (int i = 0; i < taskTabList.Count; i++)
			{
				int tabIndex = taskTabList[i];
				if (cumulativeShopData.GetTaskTabRedDot(tabIndex))
				{
					TabScrollView.SelectGridProxy(i);
					if (CurrentSelectTabIndex - 1 == i)
					{
						CumulativeShopTaskRefresh();
					}
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				TabScrollView.SelectGridProxy(Math.Max(CurrentSelectTabIndex - 1, 0), fireEvent: true);
				CumulativeShopTaskRefresh();
			}
		});
	}
}
