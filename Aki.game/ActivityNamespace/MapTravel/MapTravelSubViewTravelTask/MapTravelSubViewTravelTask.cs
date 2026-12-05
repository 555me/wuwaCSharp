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

namespace ActivityNamespace.MapTravel.MapTravelSubViewTravelTask;

public class MapTravelSubViewTravelTask : UiPanelBase, IMapTravelSubViewInterface
{
	private class EComponentDefine
	{
		public const int PanelTop = 0;

		public const int TabLayout = 1;

		public const int TabItem = 2;

		public const int ContentLayout = 3;

		public const int ContentItem = 4;

		public const int OccupiedItem = 5;

		public const int Content = 6;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass24_0
	{
		public MapTravelSubViewTravelTask _003C_003E4__this;

		public int selectIndex;

		internal void _003CRefresh_003Eb__1(float _)
		{
			_003C_003E4__this.TabSelected(selectIndex);
			_003C_003E4__this.AreaLayoutList.UnBindLateUpdate();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapTravelSubViewTravelTask _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapTravelSubViewTravelTask mapTravelSubViewTravelTask = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					mapTravelSubViewTravelTask.PanelReward = new RewardPanel(mapTravelSubViewTravelTask.ActivityBaseData);
					list.Add(mapTravelSubViewTravelTask.PanelReward.CreateByActorAsync(((UActorComponent)mapTravelSubViewTravelTask.GetItem(0)).GetOwner()));
					mapTravelSubViewTravelTask.AddChild(mapTravelSubViewTravelTask.PanelReward);
					mapTravelSubViewTravelTask.AreaLayoutList = new GenericScrollViewNew<AreaLayout, MapTravelAreaData>(mapTravelSubViewTravelTask.GetScrollViewWithScrollbar(3), mapTravelSubViewTravelTask.InitItem);
					mapTravelSubViewTravelTask.AreaLayoutList.BindScrollValueChange(mapTravelSubViewTravelTask.OnContentUpdate);
					mapTravelSubViewTravelTask.TabLayout = new DynamicScrollView<MapTravelTabDynamicScrollItem, MapTravelTabDynamicItem, MapTravelAreaData>(mapTravelSubViewTravelTask.GetUIDynScrollViewComponent(1), mapTravelSubViewTravelTask.GetItem(2), new MapTravelTabDynamicItem(), mapTravelSubViewTravelTask.CreateTabItem);
					list.Add(mapTravelSubViewTravelTask.TabLayout.Init());
					mapTravelSubViewTravelTask.LevelSequencePlayer = new LevelSequencePlayer(mapTravelSubViewTravelTask.RootItem);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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
	private struct _003CPlayCloseSequence_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapTravelSubViewTravelTask _003C_003E4__this;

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
			MapTravelSubViewTravelTask mapTravelSubViewTravelTask = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mapTravelSubViewTravelTask.LevelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>(), blockClick: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseSequence_003Ed__32>(ref val2, ref this);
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
				mapTravelSubViewTravelTask.SetDefault();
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
	private struct _003CPlayStartSequence_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapTravelSubViewTravelTask _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapTravelSubViewTravelTask mapTravelSubViewTravelTask = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mapTravelSubViewTravelTask.InitRefresh = true;
					mapTravelSubViewTravelTask.Refresh();
					UniTask val = mapTravelSubViewTravelTask.LevelSequencePlayer.PlaySequenceAsync("Start", new CustomPromise<bool>(), blockClick: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStartSequence_003Ed__31>(ref val2, ref this);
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
				mapTravelSubViewTravelTask.InitRefresh = false;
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
	private struct _003CRefresh_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapTravelSubViewTravelTask _003C_003E4__this;

		private _003C_003Ec__DisplayClass24_0 _003C_003E8__1;

		private List<MapTravelAreaData> _003CareaDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapTravelSubViewTravelTask mapTravelSubViewTravelTask = _003C_003E4__this;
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
						goto IL_01ee;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass24_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003CareaDataList_003E5__2 = mapTravelSubViewTravelTask.ActivityBaseData.GetAllAreaData().FindAll((MapTravelAreaData data) => data.TravelTaskIdSet.Count > 0);
					_003C_003E8__1.selectIndex = 0;
					for (int num2 = 0; num2 < _003CareaDataList_003E5__2.Count; num2++)
					{
						if (mapTravelSubViewTravelTask.ActivityBaseData.GetAreaNewUnlockState(_003CareaDataList_003E5__2[num2].AreaId))
						{
							_003C_003E8__1.selectIndex = num2;
							break;
						}
					}
					mapTravelSubViewTravelTask.TabLayout.RefreshByData(_003CareaDataList_003E5__2.ToArray());
					val2 = mapTravelSubViewTravelTask.AreaLayoutList.RefreshByDataAsync(_003CareaDataList_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__24>(ref val, ref this);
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
				List<UniTask> list = new List<UniTask>();
				List<AreaLayout>.Enumerator enumerator = mapTravelSubViewTravelTask.AreaLayoutList.GetScrollItemList().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						AreaLayout current = enumerator.Current;
						list.Add(current.WaitRefreshDone());
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__24>(ref val, ref this);
					return;
				}
				goto IL_01ee;
				IL_01ee:
				val.GetResult();
				mapTravelSubViewTravelTask.InitViewRelation(_003CareaDataList_003E5__2);
				mapTravelSubViewTravelTask.SelectedTabIndex = _003C_003E8__1.selectIndex;
				float scrollProgress = ((_003C_003E8__1.selectIndex == 0) ? 0f : ((float)(_003C_003E8__1.selectIndex + 1) / (float)(mapTravelSubViewTravelTask.TabAnchorOffset.Count - 1)));
				((UUIScrollViewComponent)mapTravelSubViewTravelTask.GetUIDynScrollViewComponent(1)).SetScrollProgress(scrollProgress);
				mapTravelSubViewTravelTask.SelectTab(_003C_003E8__1.selectIndex, bOn: true, bFireEvent: false);
				mapTravelSubViewTravelTask.AreaLayoutList.BindLateUpdate((float _) =>
				{
					_003C_003E8__1._003C_003E4__this.TabSelected(_003C_003E8__1.selectIndex);
					_003C_003E8__1._003C_003E4__this.AreaLayoutList.UnBindLateUpdate();
				});
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CareaDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CareaDataList_003E5__2 = null;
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

	private const int LAYOUT_PADDING = 20;

	protected ActivityMapTravelData ActivityBaseData;

	private GenericScrollViewNew<AreaLayout, MapTravelAreaData>? AreaLayoutList;

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected DynamicScrollView<MapTravelTabDynamicScrollItem, MapTravelTabDynamicItem, MapTravelAreaData>? TabLayout;

	private RewardPanel? PanelReward;

	private readonly List<int> TabAnchorOffset = new List<int>();

	private int SelectedTabIndex = -1;

	private bool InitRefresh;

	public bool NeedDestroySelf { get; set; }

	public MapTravelSubViewTravelTask(ActivityMapTravelData ActivityBaseData)
	{
		this.ActivityBaseData = ActivityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIDynScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.MapTravelTaskRefresh, (Action)RefreshCurrent);
		EventSystem.Instance.Add(EEventName.MapTravelTaskNavigationNext, (Action)OnMapTravelTaskNavigationNext);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.MapTravelTaskRefresh, (Action)RefreshCurrent);
		EventSystem.Instance.Remove(EEventName.MapTravelTaskNavigationNext, (Action)OnMapTravelTaskNavigationNext);
	}

	private AreaLayout InitItem()
	{
		return new AreaLayout(ActivityBaseData);
	}

	private MapTravelTabDynamicScrollItem CreateTabItem(MapTravelAreaData data, UUIItem uiItem, int index)
	{
		MapTravelTabDynamicScrollItem mapTravelTabDynamicScrollItem = new MapTravelTabDynamicScrollItem(ActivityBaseData);
		mapTravelTabDynamicScrollItem.BindSelectedCallBack(TabSelectedCallBack);
		mapTravelTabDynamicScrollItem.BindIsSelectedOn(IsSelectedOn);
		return mapTravelTabDynamicScrollItem;
	}

	protected override void OnStart()
	{
	}

	protected void OnMapTravelTaskNavigationNext()
	{
		UUIItem firstItem = AreaLayoutList.GetScrollItemByIndex(SelectedTabIndex).GetFirstItem();
		if (firstItem != null)
		{
			UiNavigationNewController.Instance.SetNavigationFocusForView(firstItem);
		}
	}

	protected void RefreshCurrent()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		PanelReward?.Refresh();
		List<MapTravelAreaData> list = ActivityBaseData.GetAllAreaData().FindAll((MapTravelAreaData data) => data.TravelTaskIdSet.Count > 0);
		TabLayout.RefreshByData(list.ToArray(), keepContentPosition: true);
		AreaLayoutList.RefreshByDataAsync(list, playGridAnim: true);
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__24))]
	private UniTask Refresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitViewRelation(List<MapTravelAreaData> areaDataList)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		TabAnchorOffset.Clear();
		float height = ((ULGUIBehaviour)GetScrollViewWithScrollbar(3)).RootUIComp.Get().GetHeight();
		List<AreaLayout> scrollItemList = AreaLayoutList.GetScrollItemList();
		float num = 0f;
		float num2 = 0f;
		TabAnchorOffset.Add(-2147483647);
		for (int i = 0; i < scrollItemList.Count; i++)
		{
			if (i == scrollItemList.Count - 1)
			{
				num += scrollItemList[i].GetRootItem().GetHeight();
				num2 = scrollItemList[i].GetRootItem().GetHeight();
			}
			else
			{
				num += scrollItemList[i].GetRootItem().GetHeight() + 20f;
				TabAnchorOffset.Add((int)num);
			}
		}
		TabAnchorOffset.Add(int.MaxValue);
		if (num2 >= height)
		{
			float height2 = num2 % height;
			GetItem(5).SetHeight(height2);
		}
		else
		{
			float height3 = height - num2;
			GetItem(5).SetHeight(height3);
		}
		GetItem(5).SetHierarchyIndex(areaDataList.Count + 1);
	}

	private void SelectTab(int index, bool bOn, bool bFireEvent)
	{
		TabLayout.GetScrollItemFromIndex(index)?.SetSelected(bOn, bFireEvent);
	}

	private void OnContentUpdate(FVector2D _)
	{
		if (InitRefresh)
		{
			return;
		}
		float anchorOffsetY = GetItem(6).GetAnchorOffsetY();
		int displayGridStartIndex = TabLayout.GetDisplayGridStartIndex();
		int displayGridEndIndex = TabLayout.GetDisplayGridEndIndex();
		for (int i = 0; i < TabAnchorOffset.Count - 1; i++)
		{
			if (!((float)TabAnchorOffset[i] <= anchorOffsetY) || !(anchorOffsetY < (float)TabAnchorOffset[i + 1]))
			{
				continue;
			}
			if (i != SelectedTabIndex)
			{
				SelectTab(SelectedTabIndex, bOn: false, bFireEvent: false);
				if (i < displayGridStartIndex || i > displayGridEndIndex)
				{
					float scrollProgress = ((i == 0) ? 0f : ((float)(i + 1) / (float)(TabAnchorOffset.Count - 1)));
					((UUIScrollViewComponent)GetUIDynScrollViewComponent(1)).SetScrollProgress(scrollProgress);
				}
				SelectedTabIndex = i;
				SelectTab(SelectedTabIndex, bOn: true, bFireEvent: false);
			}
			break;
		}
	}

	private void TabSelectedCallBack(MapTravelAreaData tabData, int index)
	{
		if (index != SelectedTabIndex)
		{
			SelectTab(SelectedTabIndex, bOn: false, bFireEvent: false);
		}
		SelectedTabIndex = index;
		((UUIScrollViewComponent)GetScrollViewWithScrollbar(3)).StopMovement();
		TabSelected(index);
	}

	private void TabSelected(int index)
	{
		int num = Math.Max(TabAnchorOffset[index], 0);
		GetItem(6).SetAnchorOffsetY((float)num);
	}

	private bool IsSelectedOn(MapTravelAreaData tabData, int index)
	{
		return SelectedTabIndex == index;
	}

	[AsyncStateMachine(typeof(_003CPlayStartSequence_003Ed__31))]
	public UniTask PlayStartSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayStartSequence_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayStartSequence_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCloseSequence_003Ed__32))]
	public UniTask PlayCloseSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseSequence_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseSequence_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetDefault()
	{
		SelectTab(SelectedTabIndex, bOn: false, bFireEvent: false);
		SelectedTabIndex = -1;
	}
}
