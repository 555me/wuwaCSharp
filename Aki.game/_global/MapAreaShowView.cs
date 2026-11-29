using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MapAreaShowView : UiViewBase
{
	private enum EChildType
	{
		TitleItem,
		LoopScrollView,
		ScrollViewItem,
		TwoTabRoot,
		TwoTabScrollView,
		TwoTabItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCommonOneTab_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapAreaShowView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapAreaShowView mapAreaShowView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mapAreaShowView.Interval = ConfigCommonParamById.GetIntConfig("panel_interval_time").GetValueOrDefault();
					CommonTabComponentData<MapAreaShowCountryItem> data = new CommonTabComponentData<MapAreaShowCountryItem>(mapAreaShowView.ProxyCreate, mapAreaShowView.ToggleCallBack, mapAreaShowView.GetCommonTitleData);
					mapAreaShowView.TabComponent = new TabComponentWithCaptionItem<MapAreaShowCountryItem>(mapAreaShowView.GetItem(0), data, mapAreaShowView.OnClickCloseButton);
					mapAreaShowView.TabComponent.SetCanChange(mapAreaShowView.CanToggleChange);
					int count = mapAreaShowView.OneTabDataList.Count;
					List<CommonTabItemData> array = mapAreaShowView.TabComponent.CreateTabItemDataByLength(count);
					UniTask val = mapAreaShowView.TabComponent.RefreshTabItemAsync(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCommonOneTab_003Ed__20>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapAreaShowView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapAreaShowView mapAreaShowView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AreaConfig instance = AreaConfig.Instance;
					List<ExploreCountryData> list = new List<ExploreCountryData>();
					IEnumerator<ExploreCountryData> enumerator = ExploreProgressModel.Instance.GetExploreCountryDataList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ExploreCountryData current = enumerator.Current;
							bool flag = false;
							List<ExploreStateData>.Enumerator enumerator2 = current.GetStateDataList().GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									List<ExploreAreaData>.Enumerator enumerator3 = enumerator2.Current.ExploreAreaDataList.GetEnumerator();
									try
									{
										while (enumerator3.MoveNext())
										{
											ExploreAreaData current2 = enumerator3.Current;
											Nullable areaInfo = instance.GetAreaInfo(current2.AreaId);
											if (areaInfo.HasValue)
											{
												Area valueOrDefault = areaInfo.GetValueOrDefault();
												if (valueOrDefault.IsDisableInExplore)
												{
													continue;
												}
											}
											flag = true;
											break;
										}
									}
									finally
									{
										if (num < 0)
										{
											((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
										}
									}
									if (flag)
									{
										break;
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								}
							}
							if (flag)
							{
								list.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					list.Sort((ExploreCountryData a, ExploreCountryData b) => (a.SortIndex != b.SortIndex) ? (a.SortIndex - b.SortIndex) : (a.CountryId - b.CountryId));
					mapAreaShowView.OneTabDataList = list;
					UniTask val = mapAreaShowView.InitCommonOneTab();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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

	private IReadOnlyList<ExploreCountryData> OneTabDataList;

	private TabComponentWithCaptionItem<MapAreaShowCountryItem> TabComponent;

	private int CurSelectOneTabIndex;

	private int Interval;

	private double? LastClickTime;

	protected LoopScrollView<MapAreaShowItem, ExploreAreaData>? AreaScroll;

	private TabComponent<MapAreaShowTabItem>? TwoTabGroup;

	private IReadOnlyList<ExploreStateData>? TwoTabDataList;

	private int CurSelectTwoTabIndex;

	private MapAreaShowViewParams? DataParam;

	private int PendingDefaultStateId;

	public MapAreaShowView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TabComponent.SetHelpButtonShowState(state: false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MapAreaShowClickArea, (Delegate)new Action<int>(EventMapAreaShowClickArea));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MapAreaShowClickArea, (Delegate)new Action<int>(EventMapAreaShowClickArea));
	}

	protected override void OnBeforeShow()
	{
		DataParam = OpenParam as MapAreaShowViewParams;
		int key = DataParam?.AreaId ?? MapUtil.GetWorldMapLevelOneAreaId();
		IWorldMapNavigate valueOrDefault = MapConfig.Instance.WorldMapNavigateAreaMap.GetValueOrDefault(key);
		int num = DataParam?.CountryId ?? valueOrDefault?.CountryId ?? 0;
		PendingDefaultStateId = (valueOrDefault?.StateId).GetValueOrDefault();
		_ = DataParam;
		int index = 0;
		for (int i = 0; i < OneTabDataList.Count; i++)
		{
			if (OneTabDataList[i].CountryId == num)
			{
				index = i;
				break;
			}
		}
		TabComponent.SelectToggleByIndex(index, bIgnored: true);
	}

	protected override void OnBeforeDestroy()
	{
		if (TwoTabGroup != null)
		{
			TwoTabGroup.Destroy();
			TwoTabGroup = null;
		}
	}

	[AsyncStateMachine(typeof(_003CInitCommonOneTab_003Ed__20))]
	protected UniTask InitCommonOneTab()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCommonOneTab_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCommonOneTab_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private MapAreaShowCountryItem ProxyCreate(UUIItem? item, int? index)
	{
		return new MapAreaShowCountryItem();
	}

	private void ToggleCallBack(int index)
	{
		LastClickTime = Time.Instance.Now;
		CurSelectOneTabIndex = index;
		RefreshTwoTab();
	}

	private CommonTabData GetCommonTitleData(int index)
	{
		ExploreCountryData exploreCountryData = OneTabDataList[index];
		return new CommonTabData(exploreCountryData.Icon, new CommonTabTitleData(exploreCountryData.TitleId, exploreCountryData));
	}

	private void OnClickCloseButton()
	{
		CloseMe();
	}

	private bool CanToggleChange(int index, bool? forceSwitch)
	{
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		if (!LastClickTime.HasValue || Time.Instance.Now - LastClickTime.Value >= (double)Interval)
		{
			return true;
		}
		return false;
	}

	private void RefreshTwoTab()
	{
		if (TwoTabGroup == null)
		{
			TwoTabGroup = new TabComponent<MapAreaShowTabItem>(GetItem(3), TabItemProxyCreate, ToggleTwoTabCallBack, GetItem(5));
		}
		List<ExploreStateData> list = new List<ExploreStateData>(OneTabDataList[CurSelectOneTabIndex].GetStateDataList());
		list.Sort((ExploreStateData a, ExploreStateData b) => (a.SortIndex != b.SortIndex) ? (a.SortIndex - b.SortIndex) : (a.StateId - b.StateId));
		TwoTabDataList = list;
		int count = TwoTabDataList.Count;
		TwoTabGroup.RefreshTabItemByLength(count, RefreshTwoTabFinish);
	}

	private void RefreshTwoTabFinish()
	{
		int index = 0;
		if (PendingDefaultStateId != 0)
		{
			int num = -1;
			for (int i = 0; i < (TwoTabDataList?.Count ?? 0); i++)
			{
				if (TwoTabDataList[i].StateId == PendingDefaultStateId)
				{
					num = i;
					break;
				}
			}
			if (num >= 0)
			{
				index = num;
			}
			PendingDefaultStateId = 0;
		}
		Dictionary<int, MapAreaShowTabItem> tabItemMap = TwoTabGroup.GetTabItemMap();
		bool uIActive = false;
		foreach (KeyValuePair<int, MapAreaShowTabItem> item in tabItemMap)
		{
			int key = item.Key;
			item.Value.UpdateView(TwoTabDataList?[key]);
			if (!TwoTabDataList[key].IsNoneState)
			{
				uIActive = true;
			}
		}
		TwoTabGroup.SelectToggleByIndex(index, bIgnored: true);
		GetItem(3).SetUIActive(uIActive);
	}

	private MapAreaShowTabItem TabItemProxyCreate(UUIItem? item, int? index)
	{
		return new MapAreaShowTabItem();
	}

	private void ToggleTwoTabCallBack(int index)
	{
		CurSelectTwoTabIndex = index;
		RefreshArea();
	}

	private void RefreshArea()
	{
		RefreshLoopScrollView();
	}

	protected void RefreshLoopScrollView()
	{
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(1);
		if (AreaScroll == null)
		{
			AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
			AreaScroll = new LoopScrollView<MapAreaShowItem, ExploreAreaData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitHandBookQuestItem, isAsync: true);
		}
		List<ExploreAreaData> data = TwoTabDataList?[CurSelectTwoTabIndex].ExploreAreaDataList;
		AreaScroll.RefreshByData(data, keepContentPosition: false, () =>
		{
		}, playGridAnim: true);
	}

	private MapAreaShowItem InitHandBookQuestItem()
	{
		return new MapAreaShowItem();
	}

	private void EventMapAreaShowClickArea(int areaId)
	{
		DataParam?.OnClickArea?.Invoke(areaId);
	}
}
