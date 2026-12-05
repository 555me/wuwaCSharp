using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.InputView;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AchievementDetailView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		CaptionItem,
		AchievementGroupScroller,
		SearchingItem,
		GroupTitleItem,
		GroupDataItem,
		SearchItem,
		AchievementGroupTemplate,
		SearchInput,
		LeftSearchTip,
		RightSearchTip,
		CategoryProgressText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AchievementDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AchievementDetailView achievementDetailView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				CommonTabComponentData<CommonTabItem> data;
				switch (num)
				{
				default:
					achievementDetailView.AchievementGroupSmallDynItem = new AchievementGroupSmallDynItem();
					achievementDetailView.AchievementGroupScroller = new DynamicScrollView<AchievementGroupSmallItem, AchievementGroupSmallDynItem, AchievementGroupData>(achievementDetailView.GetUIDynScrollViewComponent(1), achievementDetailView.GetItem(6), achievementDetailView.AchievementGroupSmallDynItem, achievementDetailView.OnSmallItemCreate);
					val2 = achievementDetailView.AchievementGroupScroller.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00b7;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b7;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a3;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_012d:
					val.GetResult();
					achievementDetailView.AchievementSearchItem = new AchievementSearchItem(achievementDetailView.GetItem(5));
					val2 = achievementDetailView.AchievementSearchItem.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_01a3;
					IL_00b7:
					val.GetResult();
					achievementDetailView.AchievementGroupDataItem = new AchievementGroupDataItem(achievementDetailView.GetItem(4));
					val2 = achievementDetailView.AchievementGroupDataItem.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_012d;
					IL_01a3:
					val.GetResult();
					achievementDetailView.AchievementCategoryDataList = AchievementModel.Instance.GetAchievementCategoryArray();
					data = new CommonTabComponentData<CommonTabItem>(achievementDetailView.TabItemProxyCreate, achievementDetailView.ToggleCallBack, achievementDetailView.GetCommonData);
					achievementDetailView.CaptionItem = new TabComponentWithCaptionItem<CommonTabItem>(achievementDetailView.GetItem(0), data, achievementDetailView.OnClickBackBtn);
					val2 = achievementDetailView.RefreshTabRedPoint();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
				}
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
	private struct _003CRefreshTabRedPoint_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AchievementDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AchievementDetailView achievementDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<AchievementCategoryData> achievementCategoryDataList = achievementDetailView.AchievementCategoryDataList;
					List<CommonTabItemData> list = achievementDetailView.CaptionItem.CreateTabItemDataByLength(achievementCategoryDataList.Count);
					for (int i = 0; i < achievementCategoryDataList.Count; i++)
					{
						list[i].RedDotName = ERedDotName.AchievementCategory;
						list[i].RedDotUid = achievementCategoryDataList[i].GetId();
					}
					UniTask val = achievementDetailView.CaptionItem.RefreshTabItemAsync(list, resetSelect: false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabRedPoint_003Ed__12>(ref val2, ref this);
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

	private TabComponentWithCaptionItem<CommonTabItem>? CaptionItem;

	private AchievementSearchItem? AchievementSearchItem;

	private AchievementGroupDataItem? AchievementGroupDataItem;

	private AchievementGroupTitleItem? AchievementGroupTitleItem;

	private AchievementGroupSmallDynItem? AchievementGroupSmallDynItem;

	private CommonSearchComponent? SearchComponent;

	private List<AchievementCategoryData> AchievementCategoryDataList = new List<AchievementCategoryData>();

	private DynamicScrollView<AchievementGroupSmallItem, AchievementGroupSmallDynItem, AchievementGroupData>? AchievementGroupScroller;

	protected override void OnRegisterComponent()
	{
		int num = 11;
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
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshTabRedPoint_003Ed__12))]
	private UniTask RefreshTabRedPoint()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabRedPoint_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabRedPoint_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		AchievementGroupData selectGroupData = AchievementModel.Instance.CurrentSelectGroup;
		int index = AchievementModel.Instance.GetAchievementCategoryGroups(AchievementModel.Instance.CurrentSelectCategory.GetId()).FindIndex((AchievementGroupData groupData) => groupData == selectGroupData);
		ScrollToSelectGroup(index);
		AchievementCategoryData currentSelectCategory = AchievementModel.Instance.CurrentSelectCategory;
		if (currentSelectCategory != null)
		{
			int achievementCategoryIndex = AchievementModel.Instance.GetAchievementCategoryIndex(currentSelectCategory);
			if (achievementCategoryIndex >= 0)
			{
				CaptionItem?.SelectToggleByIndex(achievementCategoryIndex, bIgnored: true);
			}
		}
	}

	protected override void OnStart()
	{
		AchievementGroupTitleItem = new AchievementGroupTitleItem();
		AchievementGroupTitleItem.Initialize(GetItem(3));
		SearchComponent = new CommonSearchComponent(GetItem(7), SearchResult, ResetSearch);
	}

	private CommonTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
		AchievementCategoryData achievementCategoryData = AchievementCategoryDataList[index];
		AchievementModel.Instance.CurrentSelectCategory = achievementCategoryData;
		AchievementModel.Instance.AchievementSearchState = false;
		List<AchievementGroupData> achievementCategoryGroups = AchievementModel.Instance.GetAchievementCategoryGroups(achievementCategoryData.GetId());
		if (achievementCategoryGroups.Count > 0)
		{
			AchievementGroupData currentSelectGroup = AchievementModel.Instance.CurrentSelectGroup;
			int num = achievementCategoryGroups.IndexOf(currentSelectGroup);
			AchievementGroupData currentSelectGroup2 = ((num >= 0) ? achievementCategoryGroups[num] : achievementCategoryGroups[0]);
			AchievementModel.Instance.CurrentSelectGroup = currentSelectGroup2;
			GetText(10).SetText(achievementCategoryData.GetAchievementCategoryProgress(), true);
			ResetSearchComponent();
			RefreshViewTypeSearchType();
			RefreshGroupScroller();
			RefreshSearchingItem();
		}
	}

	private void ScrollToSelectGroup(int index)
	{
		if (index >= 0)
		{
			AchievementGroupScroller.LateScrollTo(index);
		}
	}

	private CommonTabData GetCommonData(int index)
	{
		AchievementCategoryData achievementCategoryData = AchievementCategoryDataList[index];
		return new CommonTabData(achievementCategoryData.GetSprite(), new CommonTabTitleData(achievementCategoryData.GetOrignalTitle()));
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnAchievementGroupChange, (Action)OnAchievementGroupChange);
		EventSystem.Instance.Add(EEventName.OnAchievementDataNotify, (Action)OnAchievementDataNotify);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAchievementGroupChange, (Action)OnAchievementGroupChange);
		EventSystem.Instance.Remove(EEventName.OnAchievementDataNotify, (Action)OnAchievementDataNotify);
	}

	protected override void OnBeforeDestroy()
	{
		if (CaptionItem != null)
		{
			CaptionItem.Destroy();
			CaptionItem = null;
		}
		if (AchievementGroupTitleItem != null)
		{
			AchievementGroupTitleItem.Destroy();
			AchievementGroupTitleItem = null;
		}
		if (AchievementGroupDataItem != null)
		{
			AchievementGroupDataItem.Destroy();
			AchievementGroupDataItem = null;
		}
		if (AchievementSearchItem != null)
		{
			AchievementSearchItem.Destroy();
			AchievementSearchItem = null;
		}
		if (AchievementGroupScroller != null)
		{
			AchievementGroupScroller.ClearChildren();
		}
		if (AchievementGroupSmallDynItem != null)
		{
			AchievementGroupSmallDynItem.ClearItem();
			AchievementGroupSmallDynItem = null;
		}
		SearchComponent.Destroy();
	}

	private void OnAchievementGroupChange()
	{
		RefreshViewTypeSearchType();
	}

	private void OnAchievementDataNotify()
	{
		AchievementModel.Instance.RefreshSearchResult();
		RefreshViewTypeSearchType();
	}

	private void SearchResult(string content)
	{
		AchievementModel.Instance.CurrentSearchText = content;
		AchievementModel.Instance.RefreshSearchResult();
		AchievementModel.Instance.AchievementSearchState = !StringUtils.IsEmpty(content);
		RefreshViewTypeSearchType();
		RefreshSearchingItem();
		EventSystem.Instance.Emit(EEventName.OnGetAchievementSearchTextChange);
	}

	private void ResetSearch()
	{
		bool achievementSearchState = AchievementModel.Instance.AchievementSearchState;
		AchievementModel.Instance.AchievementSearchState = false;
		AchievementModel.Instance.CurrentSearchText = "";
		if (achievementSearchState != AchievementModel.Instance.AchievementSearchState)
		{
			RefreshViewTypeSearchType();
			RefreshGroupScroller();
		}
		RefreshSearchingItem();
		EventSystem.Instance.Emit(EEventName.OnGetAchievementSearchTextChange);
	}

	private void ResetSearchComponent()
	{
		SearchComponent?.ResetSearch(isFire: true);
	}

	private void RefreshGroupScroller()
	{
		AchievementModel instance = AchievementModel.Instance;
		List<AchievementGroupData> achievementCategoryGroups = instance.GetAchievementCategoryGroups(instance.CurrentSelectCategory.GetId());
		AchievementGroupScroller.RefreshByData(achievementCategoryGroups.ToArray());
	}

	private void RefreshSearchingItem()
	{
		bool achievementSearchState = AchievementModel.Instance.AchievementSearchState;
		bool searchResultIfNull = AchievementModel.Instance.GetSearchResultIfNull();
		GetItem(2).SetUIActive(achievementSearchState && !searchResultIfNull);
	}

	private void RefreshViewTypeSearchType()
	{
		bool achievementSearchState = AchievementModel.Instance.AchievementSearchState;
		AchievementGroupTitleItem.SetActive(!achievementSearchState);
		AchievementGroupDataItem.SetActive(!achievementSearchState);
		AchievementSearchItem.SetActive(achievementSearchState);
		((ULGUIBehaviour)GetUIDynScrollViewComponent(1)).GetRootComponent().SetUIActive(!achievementSearchState);
		if (!achievementSearchState)
		{
			if (AchievementModel.Instance.CurrentSelectGroup != null)
			{
				AchievementGroupTitleItem.Update(AchievementModel.Instance.CurrentSelectGroup);
				AchievementGroupDataItem.Update(AchievementModel.Instance.CurrentSelectGroup);
			}
			else
			{
				AchievementGroupTitleItem.SetActive(visibility: false);
			}
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(9);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		else
		{
			bool searchResultIfNull = AchievementModel.Instance.GetSearchResultIfNull();
			UUIItem? item3 = GetItem(8);
			if (item3 != null)
			{
				item3.SetUIActive(!searchResultIfNull);
			}
			UUIItem? item4 = GetItem(9);
			if (item4 != null)
			{
				item4.SetUIActive(searchResultIfNull);
			}
			AchievementSearchItem.Update();
		}
	}

	private AchievementGroupSmallItem OnSmallItemCreate(AchievementGroupData data, UUIItem uiItem, int index)
	{
		return new AchievementGroupSmallItem();
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}
}
