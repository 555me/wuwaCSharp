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

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaEntranceTaskTabView : UiTabViewBase
{
	private class EComponentDefine
	{
		public const int PanelHorizon = 0;

		public const int SvList = 1;

		public const int TaskItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshScrollView_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaEntranceTaskTabView _003C_003E4__this;

		public int tabIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaEntranceTaskTabView phantomArenaEntranceTaskTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaEntranceTaskTabView.DataList.Clear();
					phantomArenaEntranceTaskTabView.DataList = PhantomArenaModel.Instance.GetTaskDataByTabId(tabIndex, phantomArenaEntranceTaskTabView.ActivityId);
					UniTask val = phantomArenaEntranceTaskTabView.ScrollView.RefreshByDataAsync(phantomArenaEntranceTaskTabView.DataList, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshScrollView_003Ed__18>(ref val2, ref this);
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
				phantomArenaEntranceTaskTabView.ScrollView.ScrollToGridIndex(0);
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

	protected int ActivityId;

	private GenericLayout<PhantomBattleTaskTabItem, int>? TaskTabLayout;

	private LoopScrollView<PhantomBattleTaskItem, PhantomArenaTaskData>? ScrollView;

	private int CurrentTypeIndex;

	protected List<int> TabTypeList = new List<int>();

	private List<PhantomArenaTaskData> DataList = new List<PhantomArenaTaskData>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		ActivityId = (int)ExtraParams;
		TaskTabLayout = new GenericLayout<PhantomBattleTaskTabItem, int>((UUILayoutBase)(object)GetHorizontalLayout(0), InitTaskItem);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		ScrollView = new LoopScrollView<PhantomBattleTaskItem, PhantomArenaTaskData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnCreateTaskItem);
	}

	protected override void OnBeforeDestroy()
	{
		TaskTabLayout = null;
		ScrollView = null;
	}

	protected override void OnBeforeShow()
	{
		List<int> list = CreateTabItemDataList();
		CurrentTypeIndex = ((list.Count > 0) ? list[0] : 0);
		TaskTabLayout?.RefreshByData(list, () =>
		{
			OnClickTab(CurrentTypeIndex);
		});
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnPhantomArenaTaskAwardUpdate, OnGetRewardUpdate);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaTaskAwardUpdate, (Delegate)new Action<int>(OnGetRewardUpdate));
	}

	private PhantomBattleTaskTabItem InitTaskItem()
	{
		return new PhantomBattleTaskTabItem
		{
			OnClickedCb = OnClickTab,
			ActivityId = ActivityId
		};
	}

	private void OnClickTab(int index)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < TabTypeList.Count; i++)
		{
			TaskTabLayout.GetLayoutItemByIndex(i).SetToggleState(index == TabTypeList[i], bFire: false);
		}
		CurrentTypeIndex = index;
		RefreshScrollView(CurrentTypeIndex);
	}

	private void OnGetRewardUpdate(int activityId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < TabTypeList.Count; i++)
		{
			TaskTabLayout.GetLayoutItemByIndex(i).RefreshRedDot();
		}
		RefreshScrollView(CurrentTypeIndex);
	}

	private PhantomBattleTaskItem OnCreateTaskItem()
	{
		return new PhantomBattleTaskItem();
	}

	private List<int> CreateTabItemDataList()
	{
		TabTypeList = PhantomArenaModel.Instance.GetTaskTabList(ActivityId);
		CurrentTypeIndex = 0;
		return TabTypeList;
	}

	[AsyncStateMachine(typeof(_003CRefreshScrollView_003Ed__18))]
	private UniTask RefreshScrollView(int tabIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshScrollView_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tabIndex = tabIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshScrollView_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
