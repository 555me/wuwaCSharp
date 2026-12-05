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

public class DangoAbyssCommonRewardView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponent
	{
		public const int BtnClose = 0;

		public const int TabItem1 = 1;

		public const int TabItem2 = 2;

		public const int LoopScroller = 3;

		public const int TabLayout = 4;

		public const int ScrollerItem = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssCommonRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssCommonRewardView dangoAbyssCommonRewardView = _003C_003E4__this;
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
						goto IL_0102;
					}
					dangoAbyssCommonRewardView.TabItem1 = new TabItem();
					dangoAbyssCommonRewardView.TabItem2 = new TabItem();
					val2 = dangoAbyssCommonRewardView.TabItem1.CreateByActorAsync(((UActorComponent)dangoAbyssCommonRewardView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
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
				val2 = dangoAbyssCommonRewardView.TabItem2.CreateByActorAsync(((UActorComponent)dangoAbyssCommonRewardView.GetItem(2)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_0102;
				IL_0102:
				val.GetResult();
				dangoAbyssCommonRewardView.TabItemList.Add(dangoAbyssCommonRewardView.TabItem1);
				dangoAbyssCommonRewardView.TabItemList.Add(dangoAbyssCommonRewardView.TabItem2);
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

	private int CurrentTabId = 1;

	private DangoAbyssRewardViewData? CurrentData;

	protected LoopScrollView<DangoAbyssRewardItem, IActivityRewardData>? LoopScrollView;

	private TabItem? TabItem1;

	private TabItem? TabItem2;

	private readonly List<TabItem> TabItemList = new List<TabItem>();

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnCloseBtnClick));
		BtnBindInfo = list2;
	}

	public override bool GetBgmSwitch()
	{
		return !DangoAbyssModel.Instance.CheckIfInSmallWorldInstance();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnAbyssRewardStateUpdate, (Action)OnAbyssRewardStateUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAbyssRewardStateUpdate, (Action)OnAbyssRewardStateUpdate);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CurrentData = OpenParam as DangoAbyssRewardViewData;
		int[] rewardTypeTabList = CurrentData.Data.GetRewardTypeTabList(2);
		if (rewardTypeTabList.Length != 0)
		{
			CurrentTabId = rewardTypeTabList[0];
		}
		for (int i = 0; i < rewardTypeTabList.Length; i++)
		{
			TabItemList[i].SetActive(visibility: true);
		}
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(3);
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		LoopScrollView = new LoopScrollView<DangoAbyssRewardItem, IActivityRewardData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateLoopItem);
	}

	private void OnAbyssRewardStateUpdate()
	{
		RefreshRewardLayout();
		EventSystem.Instance.Emit(EEventName.RefreshActivityTab, CurrentData.Data.Id);
	}

	private void RefreshRewardLayout()
	{
		foreach (TabItem tabItem in TabItemList)
		{
			tabItem.RefreshRedDot();
		}
		IActivityRewardData[] taskActivityRewardDataList = CurrentData.Data.GetTaskActivityRewardDataList(2, CurrentTabId);
		LoopScrollView.RefreshByData(taskActivityRewardDataList, keepContentPosition: false, null, playGridAnim: true);
	}

	private void RefreshTabLayout()
	{
		int[] rewardTypeTabList = CurrentData.Data.GetRewardTypeTabList(2);
		List<TabData> list = new List<TabData>();
		int num = rewardTypeTabList.Length;
		int[] array = rewardTypeTabList;
		foreach (int tabId in array)
		{
			TabData tabData = new TabData();
			tabData.TabId = tabId;
			tabData.CurrentSelectTabId = CurrentTabId;
			tabData.ClickCallBack = OnClickTab;
			tabData.ActivityData = CurrentData.Data;
			list.Add(tabData);
		}
		for (int j = 0; j < num; j++)
		{
			TabItemList[j].Refresh(list[j], isSelected: false, j);
		}
	}

	private void OnClickTab(int tabId)
	{
		CurrentTabId = tabId;
		RefreshRewardLayout();
		RefreshTabLayout();
	}

	private DangoAbyssRewardItem CreateLoopItem()
	{
		return new DangoAbyssRewardItem();
	}

	protected override void OnBeforeShow()
	{
		CurrentTabId = ((CurrentData.Data.GetRewardTypeTabList(2).Length == 0) ? 1 : CurrentData.Data.GetRewardTypeTabList(2)[0]);
		RefreshRewardLayout();
		RefreshTabLayout();
	}
}
