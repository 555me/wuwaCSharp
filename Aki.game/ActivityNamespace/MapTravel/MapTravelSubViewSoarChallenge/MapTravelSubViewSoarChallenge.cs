using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace ActivityNamespace.MapTravel.MapTravelSubViewSoarChallenge;

public class MapTravelSubViewSoarChallenge : UiPanelBase, IMapTravelSubViewInterface
{
	private class EComponentDefine
	{
		public const int TabLayout = 0;

		public const int TabItem = 1;

		public const int Content = 2;

		public const int Item = 3;

		public const int LockItem = 4;

		public const int LockText = 5;

		public const int ButtonGo = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapTravelSubViewSoarChallenge _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapTravelSubViewSoarChallenge mapTravelSubViewSoarChallenge = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					mapTravelSubViewSoarChallenge.LayoutList = new GenericScrollViewNew<SoarChallengeItem, ActivityTaskData>(mapTravelSubViewSoarChallenge.GetScrollViewWithScrollbar(2), mapTravelSubViewSoarChallenge.InitItem);
					mapTravelSubViewSoarChallenge.TabLayout = new DynamicScrollView<SoarChallengeTabDynamicScrollItem, SoarTabDynamicItem, SoarChallengePlayData>(mapTravelSubViewSoarChallenge.GetUIDynScrollViewComponent(0), mapTravelSubViewSoarChallenge.GetItem(1), new SoarTabDynamicItem(), mapTravelSubViewSoarChallenge.CreateTabItem);
					list.Add(mapTravelSubViewSoarChallenge.TabLayout.Init());
					mapTravelSubViewSoarChallenge.LevelSequencePlayer = new LevelSequencePlayer(mapTravelSubViewSoarChallenge.RootItem);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayCloseSequence_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapTravelSubViewSoarChallenge _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapTravelSubViewSoarChallenge mapTravelSubViewSoarChallenge = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mapTravelSubViewSoarChallenge.LevelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>(), blockClick: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseSequence_003Ed__29>(ref val2, ref this);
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
				mapTravelSubViewSoarChallenge.SelectTab(mapTravelSubViewSoarChallenge.SelectedTabIndex, bOn: false, bFireEvent: false);
				mapTravelSubViewSoarChallenge.SelectedTabIndex = -1;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayStartSequence_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapTravelSubViewSoarChallenge _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapTravelSubViewSoarChallenge mapTravelSubViewSoarChallenge = _003C_003E4__this;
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
						goto IL_00e6;
					}
					val2 = mapTravelSubViewSoarChallenge.Refresh();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStartSequence_003Ed__28>(ref val, ref this);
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
				val2 = mapTravelSubViewSoarChallenge.LevelSequencePlayer.PlaySequenceAsync("Start", new CustomPromise<bool>(), blockClick: true);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStartSequence_003Ed__28>(ref val, ref this);
					return;
				}
				goto IL_00e6;
				IL_00e6:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefresh_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapTravelSubViewSoarChallenge _003C_003E4__this;

		private List<SoarChallengePlayData> _003CtabDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapTravelSubViewSoarChallenge mapTravelSubViewSoarChallenge = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CtabDataList_003E5__2 = mapTravelSubViewSoarChallenge.ActivityBaseData.GetAllSoarTabData();
					mapTravelSubViewSoarChallenge.TabLayout.RefreshByData(_003CtabDataList_003E5__2.ToArray());
					UniTask val = mapTravelSubViewSoarChallenge.TabLayout.WaitForInit();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__22>(ref val2, ref this);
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
				int index = 0;
				for (int i = 0; i < _003CtabDataList_003E5__2.Count; i++)
				{
					if (_003CtabDataList_003E5__2[i].IsNew)
					{
						index = i;
						break;
					}
				}
				mapTravelSubViewSoarChallenge.SelectTab(index, bOn: true, bFireEvent: true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtabDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtabDataList_003E5__2 = null;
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

	private GenericScrollViewNew<SoarChallengeItem, ActivityTaskData> LayoutList;

	protected DynamicScrollView<SoarChallengeTabDynamicScrollItem, SoarTabDynamicItem, SoarChallengePlayData> TabLayout;

	protected LevelSequencePlayer LevelSequencePlayer;

	private int SelectedTabIndex = -1;

	public bool NeedDestroySelf { get; set; }

	protected ActivityMapTravelData ActivityBaseData { get; set; }

	public MapTravelSubViewSoarChallenge(ActivityMapTravelData activityBaseData)
	{
		ActivityBaseData = activityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIDynScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(JumpButtonClicked));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.MapTravelSoarRefresh, (Action)OnMapTravelSoarRefresh);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.MapTravelSoarRefresh, (Action)OnMapTravelSoarRefresh);
	}

	private SoarChallengeTabDynamicScrollItem CreateTabItem(SoarChallengePlayData data, UUIItem uiItem, int index)
	{
		SoarChallengeTabDynamicScrollItem soarChallengeTabDynamicScrollItem = new SoarChallengeTabDynamicScrollItem();
		soarChallengeTabDynamicScrollItem.BindSelectedCallBack(TabSelectedCallBack);
		soarChallengeTabDynamicScrollItem.BindIsSelectedOn(IsSelectOn);
		return soarChallengeTabDynamicScrollItem;
	}

	private SoarChallengeItem InitItem()
	{
		SoarChallengeItem soarChallengeItem = new SoarChallengeItem(ActivityBaseData);
		soarChallengeItem.SetClickRewardCb(OnClickRewardCb);
		return soarChallengeItem;
	}

	private void OnClickRewardCb()
	{
		SoarChallengePlayData soarChallengePlayData = ActivityBaseData.GetAllSoarTabData()[SelectedTabIndex];
		List<int> list = new List<int>();
		foreach (ActivityTaskData soarItemData in ActivityBaseData.GetSoarItemDataList(soarChallengePlayData.RewardIds))
		{
			if (soarItemData.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				list.Add(soarItemData.Id);
			}
		}
		ActivityMapTravelController.Instance.RequestMultiTakeSoarChallengeReward(list);
	}

	private void OnMapTravelSoarRefresh()
	{
		SoarChallengePlayData soarChallengePlayData = ActivityBaseData.GetAllSoarTabData()[SelectedTabIndex];
		TabLayout.GetScrollItemFromIndex(SelectedTabIndex).Update(soarChallengePlayData, SelectedTabIndex);
		RefreshContent(soarChallengePlayData);
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__22))]
	protected UniTask Refresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TabSelectedCallBack(SoarChallengePlayData tabData)
	{
		if (SelectedTabIndex >= 0 && tabData.TabIndex != SelectedTabIndex)
		{
			SelectTab(SelectedTabIndex, bOn: false, bFireEvent: false);
		}
		SelectedTabIndex = tabData.TabIndex;
		if (tabData.IsUnlock && !ActivityBaseData.SaveFirstCheckRedDotState(EMapTravelSaveFlag.SoarChallengeNewUnlock, tabData.PlayId))
		{
			TabLayout.GetScrollItemFromIndex(SelectedTabIndex)?.SetItemNewVisible(bVisible: false);
		}
		RefreshContent(tabData);
	}

	private bool IsSelectOn(SoarChallengePlayData tabData)
	{
		return SelectedTabIndex == tabData.TabIndex;
	}

	private void SelectTab(int index, bool bOn, bool bFireEvent)
	{
		TabLayout.GetScrollItemFromIndex(index).SetSelected(bOn, bFireEvent);
	}

	private void JumpButtonClicked()
	{
		SkipTaskManager.RunByConfigId(ActivityBaseData.GetAllSoarTabData()[SelectedTabIndex].JumpId);
	}

	private void RefreshContent(SoarChallengePlayData tabData)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		bool isUnlock = tabData.IsUnlock;
		List<ActivityTaskData> data = (isUnlock ? ActivityBaseData.GetSoarItemDataList(tabData.RewardIds) : new List<ActivityTaskData>());
		LayoutList.RefreshByData(data, null, playGridAnim: true);
		GetItem(4).SetUIActive(!isUnlock);
		if (!isUnlock)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), ActivityBaseData.GetSoarPlayLockTips(tabData.PlayId));
		}
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(isUnlock);
	}

	[AsyncStateMachine(typeof(_003CPlayStartSequence_003Ed__28))]
	public UniTask PlayStartSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayStartSequence_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayStartSequence_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCloseSequence_003Ed__29))]
	public UniTask PlayCloseSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseSequence_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseSequence_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
