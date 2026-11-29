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

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class RoadBookTravelTaskView(UiViewInfo uiViewInfo) : UiViewBase(uiViewInfo)
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		public RoadBookTravelTaskView _003C_003E4__this;

		public int selectIndex;

		public bool hasNewUnlock;

		internal void _003CRefresh_003Eb__0(float _)
		{
			_003C_003E4__this.TabSelected(selectIndex);
			if (hasNewUnlock)
			{
				int index = _003C_003E4__this.AreaIndex2DynamicTitleIndex[selectIndex];
				(_003C_003E4__this.AreaLayoutList?.GetScrollItemFromIndex(index))?.PlayUnlockAnim();
			}
			_003C_003E4__this.AreaLayoutList.UnBindLateUpdate();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoadBookTravelTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoadBookTravelTaskView CS_0024_003C_003E8__locals30 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals30.ActivityBaseData = CS_0024_003C_003E8__locals30.OpenParam as ActivityRoadBookData;
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals30.CaptionComponent = new PopupCaptionItem();
					CS_0024_003C_003E8__locals30.CaptionComponent.SetHelpCallBack(CS_0024_003C_003E8__locals30.OnClickHelpBtn);
					list.Add(CS_0024_003C_003E8__locals30.CaptionComponent.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals30.GetItem(0)).GetOwner()));
					CS_0024_003C_003E8__locals30.CaptionComponent.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals30.CloseMe();
					});
					CS_0024_003C_003E8__locals30.PanelReward = new RewardPanel(CS_0024_003C_003E8__locals30.ActivityBaseData);
					list.Add(CS_0024_003C_003E8__locals30.PanelReward.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals30.GetItem(1)).GetOwner()));
					CS_0024_003C_003E8__locals30.AddChild(CS_0024_003C_003E8__locals30.PanelReward);
					CS_0024_003C_003E8__locals30.AreaLayoutList = new DynamicScrollView<AreaLayout, AreaLayoutBaseItem, AreaLayoutItemData>(CS_0024_003C_003E8__locals30.GetUIDynScrollViewComponent(4), CS_0024_003C_003E8__locals30.GetItem(5), new AreaLayoutBaseItem(), CS_0024_003C_003E8__locals30.CreateAreaLayoutItem);
					list.Add(CS_0024_003C_003E8__locals30.AreaLayoutList.Init());
					UUIDynScrollViewComponent uIDynScrollViewComponent = CS_0024_003C_003E8__locals30.GetUIDynScrollViewComponent(4);
					if (uIDynScrollViewComponent != null)
					{
						((UUIScrollViewComponent)uIDynScrollViewComponent).OnScrollValueChange.Bind((Action<FVector2D>)CS_0024_003C_003E8__locals30.OnContentUpdate);
					}
					CS_0024_003C_003E8__locals30.TabLayout = new DynamicScrollView<RoadBookTabDynamicScrollItem, RoadBookTabDynamicItem, RoadBookAreaData>(CS_0024_003C_003E8__locals30.GetUIDynScrollViewComponent(2), CS_0024_003C_003E8__locals30.GetItem(3), new RoadBookTabDynamicItem(), CS_0024_003C_003E8__locals30.CreateTabItem);
					list.Add(CS_0024_003C_003E8__locals30.TabLayout.Init());
					CS_0024_003C_003E8__locals30.LevelSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals30.RootItem);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
				UniTaskExtensions.Forget(CS_0024_003C_003E8__locals30.Refresh());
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
	private struct _003CPlayCloseSequence_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoadBookTravelTaskView _003C_003E4__this;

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
			RoadBookTravelTaskView roadBookTravelTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roadBookTravelTaskView.LevelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>(), blockClick: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseSequence_003Ed__31>(ref val2, ref this);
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
				roadBookTravelTaskView.SetDefault();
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
	private struct _003CPlayStartSequence_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoadBookTravelTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoadBookTravelTaskView roadBookTravelTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roadBookTravelTaskView.InitRefresh = true;
					UniTaskExtensions.Forget(roadBookTravelTaskView.Refresh());
					UniTask val = roadBookTravelTaskView.LevelSequencePlayer.PlaySequenceAsync("Start", new CustomPromise<bool>(), blockClick: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStartSequence_003Ed__30>(ref val2, ref this);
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
				roadBookTravelTaskView.InitRefresh = false;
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
	private struct _003CRefresh_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoadBookTravelTaskView _003C_003E4__this;

		private _003C_003Ec__DisplayClass21_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoadBookTravelTaskView roadBookTravelTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass21_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					List<RoadBookAreaData> list = new List<RoadBookAreaData>();
					List<RoadBookAreaData>.Enumerator enumerator = roadBookTravelTaskView.ActivityBaseData.GetAllAreaData().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RoadBookAreaData current = enumerator.Current;
							if (current.TravelTaskIdSet.Count > 0)
							{
								list.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003C_003E8__1.selectIndex = 0;
					_003C_003E8__1.hasNewUnlock = false;
					for (int i = 0; i < list.Count; i++)
					{
						if (roadBookTravelTaskView.ActivityBaseData.GetAreaNewUnlockState(list[i].AreaId))
						{
							roadBookTravelTaskView.ActivityBaseData.SaveFirstCheckRedDotState(ERoadBookSaveFlag.AreaNewUnlock, list[i].AreaId);
							if (!_003C_003E8__1.hasNewUnlock)
							{
								_003C_003E8__1.selectIndex = i;
								_003C_003E8__1.hasNewUnlock = true;
							}
						}
					}
					roadBookTravelTaskView.TabLayout.RefreshByData(list.ToArray());
					List<AreaLayoutItemData> flatData = roadBookTravelTaskView.GetFlatData(list);
					roadBookTravelTaskView.AreaIndex2DynamicTitleIndex = new List<int>();
					for (int j = 0; j < flatData.Count; j++)
					{
						if (flatData[j].IsTitle)
						{
							roadBookTravelTaskView.AreaIndex2DynamicTitleIndex.Add(j);
						}
					}
					roadBookTravelTaskView.InitViewRelation(flatData);
					roadBookTravelTaskView.AreaLayoutList.RefreshByData(flatData.ToArray());
					UniTask val = roadBookTravelTaskView.AreaLayoutList.WaitForInit();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__21>(ref val2, ref this);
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
				roadBookTravelTaskView.SelectedTabIndex = _003C_003E8__1.selectIndex;
				float scrollProgress = ((_003C_003E8__1.selectIndex == 0) ? 0f : ((float)(_003C_003E8__1.selectIndex + 1) / (float)(roadBookTravelTaskView.TabAnchorOffset.Count - 1)));
				((UUIScrollViewComponent)roadBookTravelTaskView.GetUIDynScrollViewComponent(2)).SetScrollProgress(scrollProgress);
				roadBookTravelTaskView.SelectTab(_003C_003E8__1.selectIndex, bOn: true, bFireEvent: false);
				roadBookTravelTaskView.AreaLayoutList.BindLateUpdate((float _) =>
				{
					_003C_003E8__1._003C_003E4__this.TabSelected(_003C_003E8__1.selectIndex);
					if (_003C_003E8__1.hasNewUnlock)
					{
						int index = _003C_003E8__1._003C_003E4__this.AreaIndex2DynamicTitleIndex[_003C_003E8__1.selectIndex];
						(_003C_003E8__1._003C_003E4__this.AreaLayoutList?.GetScrollItemFromIndex(index))?.PlayUnlockAnim();
					}
					_003C_003E8__1._003C_003E4__this.AreaLayoutList.UnBindLateUpdate();
				});
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private PopupCaptionItem? CaptionComponent;

	private ActivityRoadBookData ActivityBaseData;

	protected DynamicScrollView<AreaLayout, AreaLayoutBaseItem, AreaLayoutItemData>? AreaLayoutList;

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected DynamicScrollView<RoadBookTabDynamicScrollItem, RoadBookTabDynamicItem, RoadBookAreaData>? TabLayout;

	private RewardPanel? PanelReward;

	private readonly List<float> TabAnchorOffset = new List<float>();

	private int SelectedTabIndex = -1;

	private bool InitRefresh;

	private float MissionViewHeight;

	private List<int> AreaIndex2DynamicTitleIndex = new List<int>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIDynScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIDynScrollViewComponent)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>();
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoadBookTaskRefresh, (Action)RefreshCurrent);
		EventSystem.Instance.Add(EEventName.RoadBookTaskNavigationNext, (Action)OnRoadBookTaskNavigationNext);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoadBookTaskRefresh, (Action)RefreshCurrent);
		EventSystem.Instance.Remove(EEventName.RoadBookTaskNavigationNext, (Action)OnRoadBookTaskNavigationNext);
	}

	private AreaLayout CreateAreaLayoutItem(AreaLayoutItemData data, UUIItem uiItem, int index)
	{
		return new AreaLayout(ActivityBaseData);
	}

	private RoadBookTabDynamicScrollItem CreateTabItem(RoadBookAreaData data, UUIItem uiItem, int index)
	{
		RoadBookTabDynamicScrollItem roadBookTabDynamicScrollItem = new RoadBookTabDynamicScrollItem(ActivityBaseData);
		roadBookTabDynamicScrollItem.BindSelectedCallBack(TabSelectedCallBack);
		roadBookTabDynamicScrollItem.BindIsSelectedOn(IsSelectedOn);
		return roadBookTabDynamicScrollItem;
	}

	protected override void OnStart()
	{
	}

	protected void OnRoadBookTaskNavigationNext()
	{
		UUIItem val = AreaLayoutList.GetScrollItemFromIndex(SelectedTabIndex)?.GetFirstItem();
		if (val != null)
		{
			UiNavigationNewController.Instance.SetNavigationFocusForView(val);
		}
	}

	protected void RefreshCurrent()
	{
		PanelReward?.Refresh();
		List<RoadBookAreaData> list = new List<RoadBookAreaData>();
		foreach (RoadBookAreaData allAreaDatum in ActivityBaseData.GetAllAreaData())
		{
			if (allAreaDatum.TravelTaskIdSet.Count > 0)
			{
				list.Add(allAreaDatum);
			}
		}
		TabLayout.RefreshByData(list.ToArray());
		List<AreaLayoutItemData> flatData = GetFlatData(list);
		AreaLayoutList.RefreshByData(flatData.ToArray());
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__21))]
	private UniTask Refresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<AreaLayoutItemData> GetFlatData(List<RoadBookAreaData> areaDataList)
	{
		List<AreaLayoutItemData> list = new List<AreaLayoutItemData>();
		foreach (RoadBookAreaData areaData in areaDataList)
		{
			list.Add(new AreaLayoutItemData(isTitle: true, areaData));
			if (!areaData.IsUnlock)
			{
				continue;
			}
			foreach (ActivityTaskData areaTaskData in ActivityBaseData.GetAreaTaskDataList(areaData.AreaId))
			{
				list.Add(new AreaLayoutItemData(isTitle: false, areaData, areaTaskData));
			}
		}
		return list;
	}

	private void InitViewRelation(List<AreaLayoutItemData> flatDataList)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		TabAnchorOffset.Clear();
		float height = ((ULGUIBehaviour)GetUIDynScrollViewComponent(4)).RootUIComp.Get().GetHeight();
		float spacingVertical = GetUIDynScrollViewComponent(4).SpacingVertical;
		float num = 0f;
		float num2 = 0f;
		TabAnchorOffset.Add(-2.1474836E+09f);
		for (int i = 0; i < flatDataList.Count; i++)
		{
			float y = AreaLayoutList.GetItemSizeFromData(flatDataList[i]).Y;
			if (i == flatDataList.Count - 1)
			{
				num += y;
				num2 += y;
			}
			else
			{
				num += y + spacingVertical;
				num2 += y + spacingVertical;
			}
			if (i > 0 && flatDataList[i].IsTitle)
			{
				TabAnchorOffset.Add(num - y);
				num2 = y;
			}
		}
		TabAnchorOffset.Add(2.1474836E+09f);
		if (num2 < height)
		{
			float value = height - num2;
			flatDataList[flatDataList.Count - 1].ExtraHeight = value;
		}
		MissionViewHeight = height;
	}

	private void SelectTab(int index, bool bOn, bool bFireEvent)
	{
		TabLayout.GetScrollItemFromIndex(index)?.SetSelected(bOn, bFireEvent);
	}

	private void OnContentUpdate(FVector2D _)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (InitRefresh)
		{
			return;
		}
		int displayGridStartIndex = TabLayout.GetDisplayGridStartIndex();
		int displayGridEndIndex = TabLayout.GetDisplayGridEndIndex();
		int num = FindTargetTabIndex();
		if (num != -1)
		{
			SelectTab(SelectedTabIndex, bOn: false, bFireEvent: false);
			UUIDynScrollViewComponent uIDynScrollViewComponent = GetUIDynScrollViewComponent(2);
			float anchorOffsetY = ((UUIScrollViewComponent)uIDynScrollViewComponent).ContentUIItem.Get().GetAnchorOffsetY();
			float num2 = anchorOffsetY + ((ULGUIBehaviour)uIDynScrollViewComponent).RootUIComp.Get().Height;
			UUIItem grid = TabLayout.GetGrid(num);
			float anchorOffsetY2 = grid.GetAnchorOffsetY();
			if (num < displayGridStartIndex || num > displayGridEndIndex || 0f - anchorOffsetY2 + grid.GetHeight() > num2 || 0f - anchorOffsetY2 < anchorOffsetY)
			{
				float scrollProgress = ((num == 0) ? 0f : ((float)(num + 1) / (float)(TabAnchorOffset.Count - 1)));
				((UUIScrollViewComponent)uIDynScrollViewComponent).SetScrollProgress(scrollProgress);
			}
			SelectedTabIndex = num;
			SelectTab(SelectedTabIndex, bOn: true, bFireEvent: false);
		}
	}

	private int FindTargetTabIndex()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		float anchorOffsetY = ((UUIScrollViewComponent)GetUIDynScrollViewComponent(4)).ContentUIItem.Get().GetAnchorOffsetY();
		if (TabAnchorOffset[SelectedTabIndex] < anchorOffsetY + MissionViewHeight && TabAnchorOffset[SelectedTabIndex + 1] > anchorOffsetY)
		{
			return -1;
		}
		int result = -1;
		if (((anchorOffsetY > TabAnchorOffset[SelectedTabIndex] || true) ? 1 : 0) > (false ? 1 : 0))
		{
			for (int i = SelectedTabIndex + 1; i < TabAnchorOffset.Count; i++)
			{
				if (TabAnchorOffset[i] <= anchorOffsetY + MissionViewHeight && anchorOffsetY < TabAnchorOffset[i + 1])
				{
					result = i;
					break;
				}
			}
		}
		else
		{
			for (int num = SelectedTabIndex - 1; num >= 0; num--)
			{
				if (TabAnchorOffset[num] <= anchorOffsetY + MissionViewHeight && anchorOffsetY < TabAnchorOffset[num + 1])
				{
					result = num;
					break;
				}
			}
		}
		return result;
	}

	private void TabSelectedCallBack(RoadBookAreaData tabData, int index)
	{
		if (index != SelectedTabIndex)
		{
			SelectTab(SelectedTabIndex, bOn: false, bFireEvent: false);
		}
		SelectedTabIndex = index;
		((UUIScrollViewComponent)GetUIDynScrollViewComponent(4)).StopMovement();
		TabSelected(index);
	}

	private void TabSelected(int index)
	{
		int num = AreaIndex2DynamicTitleIndex[index];
		GetUIDynScrollViewComponent(4).ScrollToItemIndex(num, true, 0f, false);
	}

	private bool IsSelectedOn(RoadBookAreaData tabData, int index)
	{
		return SelectedTabIndex == index;
	}

	[AsyncStateMachine(typeof(_003CPlayStartSequence_003Ed__30))]
	public UniTask PlayStartSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayStartSequence_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayStartSequence_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCloseSequence_003Ed__31))]
	public UniTask PlayCloseSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseSequence_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseSequence_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetDefault()
	{
		SelectTab(SelectedTabIndex, bOn: false, bFireEvent: false);
		SelectedTabIndex = -1;
	}

	private void OnClickHelpBtn()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		HelpController instance = HelpController.Instance;
		Activity value = ActivityBaseData.LocalConfig.Value;
		instance.OpenHelpById(value.HelpId);
	}
}
