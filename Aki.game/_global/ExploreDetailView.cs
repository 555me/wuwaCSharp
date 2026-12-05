using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ExploreDetailView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildType
	{
		PopupCaptionItem,
		TagDynamicScrollViewItem,
		TabSourceItem,
		AreaContentItem,
		ExploreProgressScrollView,
		ExploreProgressContentItem,
		SkipButton
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreDetailView exploreDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					exploreDetailView.TabLoopScroll = new DynamicScrollView<ExploreAreaParentItem, ExploreAreaDynamicItem, ExploreAreaViewData>(exploreDetailView.GetUIDynScrollViewComponent(1), exploreDetailView.GetItem(2), new ExploreAreaDynamicItem(), exploreDetailView.OnCreateTabItem);
					UniTask val = exploreDetailView.TabLoopScroll.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private PopupCaptionItem? PopupCaptionItem;

	private ExploreAreaItem? SelectedAreaItem;

	private DynamicScrollView<ExploreAreaParentItem, ExploreAreaDynamicItem, ExploreAreaViewData>? TabLoopScroll;

	private GenericScrollView<ExploreProgressItem>? GenericScrollView;

	private int SelectedAreaIndex = -1;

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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickSkipButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		PopupCaptionItem = new PopupCaptionItem(GetItem(0));
		PopupCaptionItem.SetCloseCallBack(OnCloseButtonClicked);
		GenericScrollView = new GenericScrollView<ExploreProgressItem>(GetScrollViewWithScrollbar(4), OnCreateExploreProgressItem);
		RefreshSelectedCountryIdAndAreaId(AreaModel.Instance.GetAreaCountryId().GetValueOrDefault());
		RefreshTabScrollView();
		if (SelectedAreaItem == null)
		{
			RefreshExploreProgressScrollView();
		}
	}

	protected override void OnBeforeDestroy()
	{
		PopupCaptionItem?.Destroy();
		PopupCaptionItem = null;
		TabLoopScroll?.ClearChildren();
		TabLoopScroll = null;
		GenericScrollView?.ClearChildren();
		GenericScrollView = null;
	}

	private ILayoutItem<ExploreProgressItem>? OnCreateExploreProgressItem(object rawData, UUIItem uiItem, int index)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		ExploreAreaItemData data = rawData as ExploreAreaItemData;
		ExploreProgressItem exploreProgressItem = new ExploreProgressItem();
		UniTaskExtensions.ContinueWith(exploreProgressItem.CreateByActorAsync(((UActorComponent)uiItem).GetOwner()), (Action)(() =>
		{
			exploreProgressItem.Refresh(data);
			exploreProgressItem.SetUiActive(visibility: true);
		}));
		return new LayoutItem<ExploreProgressItem>
		{
			Key = index,
			Value = exploreProgressItem
		};
	}

	private void OnCloseButtonClicked()
	{
		UiManager.Instance.CloseView(EUiViewName.ExploreDetailView);
	}

	private void OnClickSkipButton()
	{
		if (FunctionModel.Instance.IsOpen(10057))
		{
			UiManager.Instance.CloseView(EUiViewName.ExploreDetailView);
			SkipTaskManager.Run(ESkipName.SkipToWorldMapView, 8, 3);
		}
		else
		{
			GenericPromptController.Instance.ShowPromptByCode("ExploreProgressRewardNotOpen");
		}
	}

	private ExploreAreaParentItem OnCreateTabItem(ExploreAreaViewData data, UUIItem uiItem, int index)
	{
		ExploreAreaParentItem exploreAreaParentItem = new ExploreAreaParentItem();
		exploreAreaParentItem.BindOnCountrySelected(OnCountrySelected);
		exploreAreaParentItem.BindOnAreaSelected(OnAreaSelected);
		if (index == SelectedAreaIndex)
		{
			SelectedAreaItem = exploreAreaParentItem.ExploreAreaItem;
			SelectedAreaIndex = -1;
		}
		return exploreAreaParentItem;
	}

	private void OnCountrySelected(ExploreCountryItem exploreCountryItem, ExploreAreaViewData data, EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		int countryId = data.CountryId;
		if ((int)state == 1)
		{
			RefreshSelectedCountryIdAndAreaId(countryId);
			RefreshTabScrollView();
			return;
		}
		ExploreProgressModel instance = ExploreProgressModel.Instance;
		instance.SelectedCountryId = 0;
		instance.SelectedAreaId = 0;
		RefreshTabScrollView();
	}

	private void OnAreaSelected(ExploreAreaItem exploreAreaItem, ExploreAreaViewData data, bool bSelected)
	{
		if (bSelected)
		{
			SelectedArea(data.AreaId, exploreAreaItem);
			RefreshExploreProgressScrollView();
			PlaySequence("Switch");
		}
	}

	private void SelectedArea(int areaId, ExploreAreaItem? exploreAreaItem = null)
	{
		if (exploreAreaItem != null)
		{
			SelectedAreaItem?.SetSelected(bSelected: false);
			SelectedAreaItem = exploreAreaItem;
			exploreAreaItem.SetSelected(bSelected: true);
			ExploreProgressModel.Instance.SelectedAreaId = areaId;
		}
	}

	private void RefreshSelectedCountryIdAndAreaId(int countryId)
	{
		ExploreProgressModel instance = ExploreProgressModel.Instance;
		if (countryId <= 0)
		{
			instance.SelectedCountryId = 1;
			ExploreAreaData exploreAreaData = instance.GetExploreCountryData(countryId).GetExploreAreaDataList()[0];
			instance.SelectedAreaId = exploreAreaData.AreaId;
		}
		instance.SelectedCountryId = countryId;
		instance.SelectedAreaId = MapUtil.GetWorldMapLevelOneAreaId();
	}

	private void RefreshTabScrollView()
	{
		List<ExploreAreaViewData> list = new List<ExploreAreaViewData>();
		int exploreAreaViewDataList = GetExploreAreaViewDataList(list);
		if (((exploreAreaViewDataList >= 0 && exploreAreaViewDataList < list.Count) ? list[exploreAreaViewDataList] : null) == null)
		{
			SelectedAreaItem = null;
			return;
		}
		TabLoopScroll.RefreshByData(list.ToArray());
		SelectedAreaIndex = exploreAreaViewDataList;
	}

	private int GetExploreAreaViewDataList(List<ExploreAreaViewData> exploreAreaViewDataList)
	{
		ExploreProgressModel instance = ExploreProgressModel.Instance;
		IReadOnlyDictionary<int, ExploreCountryData> exploreCountryDataMap = ExploreProgressModel.Instance.GetExploreCountryDataMap();
		int result = 0;
		foreach (ExploreCountryData value in exploreCountryDataMap.Values)
		{
			if (value.GetAreaSize() <= 0)
			{
				continue;
			}
			int countryId = value.CountryId;
			ExploreAreaViewData exploreAreaViewData = new ExploreAreaViewData();
			exploreAreaViewData.RefreshCountry(countryId, value.GetNameId(), isLock: false);
			exploreAreaViewDataList.Add(exploreAreaViewData);
			if (countryId != instance.SelectedCountryId)
			{
				continue;
			}
			List<ExploreAreaData> exploreAreaDataList = value.GetExploreAreaDataList();
			exploreAreaDataList.Sort((ExploreAreaData a, ExploreAreaData b) =>
			{
				int sortIndex = a.GetSortIndex();
				int sortIndex2 = b.GetSortIndex();
				if (sortIndex == 0 || sortIndex2 == 0)
				{
					return a.AreaId.CompareTo(b.AreaId);
				}
				return (sortIndex != sortIndex2) ? sortIndex.CompareTo(sortIndex2) : a.AreaId.CompareTo(b.AreaId);
			});
			foreach (ExploreAreaData item in exploreAreaDataList)
			{
				if (item.GetAllExploreAreaItemData().Count > 0)
				{
					int areaId = item.AreaId;
					ExploreAreaViewData exploreAreaViewData2 = new ExploreAreaViewData();
					exploreAreaViewData2.RefreshArea(areaId, item.GetNameId(), item.GetProgress());
					exploreAreaViewDataList.Add(exploreAreaViewData2);
					if (instance.SelectedAreaId == areaId)
					{
						result = exploreAreaViewDataList.Count - 1;
					}
				}
			}
		}
		return result;
	}

	private void RefreshExploreProgressScrollView()
	{
		ExploreProgressModel instance = ExploreProgressModel.Instance;
		int selectedAreaId = instance.SelectedAreaId;
		ExploreAreaData exploreAreaData = instance.GetExploreAreaData(selectedAreaId);
		if (exploreAreaData != null)
		{
			GenericScrollView.RefreshByData(exploreAreaData.GetAllExploreAreaItemData());
		}
	}
}
