using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlHandBookItemTabView : UiTabViewBase
{
	private enum ETabViewComponent
	{
		ItemTabContent,
		ItemTabTogItem,
		ItemMultiScrollView,
		ScrollTitleItem,
		ScrollNormalItem,
		TxtTotalGet,
		FilterItem,
		ItemDetailTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlHandBookItemTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlHandBookItemTabView dangoBrawlHandBookItemTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlHandBookItemTabView.InitAllHandBookMap();
					dangoBrawlHandBookItemTabView.FilterItem = new DangoBrawlHandBookFilterItem();
					dangoBrawlHandBookItemTabView.ItemTips = new DangoBrawlHandBookItemTips();
					UUIHorizontalLayout? horizontalLayout = dangoBrawlHandBookItemTabView.GetHorizontalLayout(0);
					Func<DangoBrawlHandBookItemTabItem> gridProxyCreateFunction = dangoBrawlHandBookItemTabView.InitItemTypeTabItem;
					AActor owner = ((UActorComponent)dangoBrawlHandBookItemTabView.GetItem(1)).GetOwner();
					dangoBrawlHandBookItemTabView.ItemTypeLayout = new GenericLayout<DangoBrawlHandBookItemTabItem, DangoBrawlHandBookItemTabData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					dangoBrawlHandBookItemTabView.ItemMultiTemplateScrollView = new MultiTemplateScrollView(dangoBrawlHandBookItemTabView.GetMultiTemplateScrollViewComponent(2));
					dangoBrawlHandBookItemTabView.ItemTypeTabDataList = dangoBrawlHandBookItemTabView.CreateItemTypeTabDataList();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						dangoBrawlHandBookItemTabView.FilterItem.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlHandBookItemTabView.GetItem(6)).GetOwner()),
						dangoBrawlHandBookItemTabView.ItemTips.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlHandBookItemTabView.GetItem(7)).GetOwner()),
						dangoBrawlHandBookItemTabView.ItemTypeLayout.RefreshByDataAsync(dangoBrawlHandBookItemTabView.ItemTypeTabDataList)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val2, ref this);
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
				dangoBrawlHandBookItemTabView.FilterItem.OnClickFilter = dangoBrawlHandBookItemTabView.OpenFilterView;
				dangoBrawlHandBookItemTabView.FilterItem.OnClickDelete = dangoBrawlHandBookItemTabView.ClearOccupationFilter;
				dangoBrawlHandBookItemTabView.ItemTypeLayout.SelectGridProxy(0, fireEvent: true);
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

	private readonly EDangoBrawlHandBookItemType[] HandBookItemTypeList = new EDangoBrawlHandBookItemType[6]
	{
		EDangoBrawlHandBookItemType.All,
		EDangoBrawlHandBookItemType.Bag,
		EDangoBrawlHandBookItemType.Weapon,
		EDangoBrawlHandBookItemType.Decorate,
		EDangoBrawlHandBookItemType.Gem,
		EDangoBrawlHandBookItemType.Others
	};

	private DangoBrawlHandBookFilterItem? FilterItem;

	private DangoBrawlHandBookItemTips? ItemTips;

	private GenericLayout<DangoBrawlHandBookItemTabItem, DangoBrawlHandBookItemTabData>? ItemTypeLayout;

	private List<DangoBrawlHandBookItemTabData> ItemTypeTabDataList = new List<DangoBrawlHandBookItemTabData>();

	private MultiTemplateScrollView? ItemMultiTemplateScrollView;

	private readonly List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	private readonly List<int> SelectedOccupationIds = new List<int>();

	private EDangoBrawlHandBookItemType CurrentItemType;

	private int SelectedIndex = -1;

	private int SelectedItemId;

	private bool EnableUiSequence;

	private readonly Dictionary<int, Dictionary<int, DangoBrawlHandBookTitleTemplateData>> TitleMap = new Dictionary<int, Dictionary<int, DangoBrawlHandBookTitleTemplateData>>();

	private readonly Dictionary<int, Dictionary<int, List<DangoBrawlHandBookItemTemplateData>>> ItemMap = new Dictionary<int, Dictionary<int, List<DangoBrawlHandBookItemTemplateData>>>();

	private ActivityDangoBrawlData ActivityData => ActivityDangoBrawlController.Instance.MyActivityData;

	private DangoBrawlOutGameData OutGameData => ActivityData.GetOutGameData();

	protected override void OnShowUiTabViewFromToggle()
	{
		EnableUiSequence = true;
		TryPlayUiSequence("Start");
		GenericLayout<DangoBrawlHandBookItemTabItem, DangoBrawlHandBookItemTabData>? itemTypeLayout = ItemTypeLayout;
		if (itemTypeLayout != null)
		{
			UUIInturnAnimController? uiAnimController = itemTypeLayout.GetUiAnimController();
			if (uiAnimController != null)
			{
				uiAnimController.Play("", -1, false);
			}
		}
	}

	protected override void OnHideUiTabViewBase(bool fromToggle)
	{
		if (fromToggle)
		{
			TryPlayUiSequence("Close");
		}
	}

	private void TryPlayUiSequence(string sequenceName)
	{
		if (EnableUiSequence)
		{
			UiViewSequence?.PlaySequence(sequenceName);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<DangoBrawlHandBookItemTabData> CreateItemTypeTabDataList()
	{
		List<DangoBrawlHandBookItemTabData> list = new List<DangoBrawlHandBookItemTabData>();
		for (int i = 0; i < HandBookItemTypeList.Length; i++)
		{
			EDangoBrawlHandBookItemType itemType = HandBookItemTypeList[i];
			list.Add(new DangoBrawlHandBookItemTabData
			{
				ItemType = itemType,
				IsShowLine = (i != HandBookItemTypeList.Length - 1),
				HasNew = HasItemTypeRedDot(itemType)
			});
		}
		return list;
	}

	private bool HasItemTypeRedDot(EDangoBrawlHandBookItemType itemType)
	{
		if (itemType != EDangoBrawlHandBookItemType.All)
		{
			return ActivityData.HasNewItemRedDot((int)itemType);
		}
		return ActivityData.HasNewItemRedDot();
	}

	private void RefreshItemTypeTabRedDots()
	{
		foreach (DangoBrawlHandBookItemTabData itemTypeTabData in ItemTypeTabDataList)
		{
			itemTypeTabData.HasNew = HasItemTypeRedDot(itemTypeTabData.ItemType);
		}
		int num = ItemTypeLayout?.GetSelectedGridIndex() ?? (-1);
		for (int i = 0; i < ItemTypeTabDataList.Count; i++)
		{
			ItemTypeLayout?.GetLayoutItemByIndex(i)?.Refresh(ItemTypeTabDataList[i], i == num, i);
		}
	}

	private void OpenItemTypeTab(EDangoBrawlHandBookItemType itemType, bool collectRedDot)
	{
		CurrentItemType = itemType;
		if (collectRedDot)
		{
			int? itemType2 = ((itemType == EDangoBrawlHandBookItemType.All) ? ((int?)null) : new int?((int)itemType));
			ActivityData.CollectNewItemRedDotOnTabOpen(itemType2);
			RefreshItemTypeTabRedDots();
		}
		InitScrollViewData(CurrentItemType);
		RefreshMultiScrollView();
	}

	private void InitAllHandBookMap()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		TitleMap.Clear();
		ItemMap.Clear();
		IReadOnlyList<DangoBrawlItem> itemConfigList = DangoBrawlConfig.Instance.GetItemConfigList();
		List<DangoBrawlHandBookItemSortData> list = new List<DangoBrawlHandBookItemSortData>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (DangoBrawlItem item3 in itemConfigList)
		{
			DangoBrawlItem current = item3;
			if (current.IsShowInHandBook)
			{
				DangoBrawlHandBookItemSortData item = new DangoBrawlHandBookItemSortData
				{
					ItemId = current.Id,
					ItemType = current.Type,
					ItemSubType = current.SubType,
					ItemName = current.Name,
					ItemIcon = current.IconHandBook,
					Quality = current.Quality,
					IsUnlocked = OutGameData.IsItemUnlocked(current.Id)
				};
				list.Add(item);
				dictionary[current.Id] = current.OccupationId;
			}
		}
		list.Sort(SortHandBookItemDataFunc);
		foreach (DangoBrawlHandBookItemSortData item4 in list)
		{
			int itemType = item4.ItemType;
			int itemSubType = item4.ItemSubType;
			dictionary.TryGetValue(item4.ItemId, out var value);
			DangoBrawlHandBookItemTemplateData item2 = CreateHandBookItemData(item4, value);
			if (!TitleMap.TryGetValue(itemType, out Dictionary<int, DangoBrawlHandBookTitleTemplateData> value2))
			{
				value2 = new Dictionary<int, DangoBrawlHandBookTitleTemplateData>();
				TitleMap[itemType] = value2;
			}
			if (!value2.ContainsKey(itemSubType))
			{
				value2[itemSubType] = CreateHandBookTitleData(itemSubType);
			}
			if (!ItemMap.TryGetValue(itemType, out Dictionary<int, List<DangoBrawlHandBookItemTemplateData>> value3))
			{
				value3 = new Dictionary<int, List<DangoBrawlHandBookItemTemplateData>>();
				ItemMap[itemType] = value3;
			}
			if (!value3.TryGetValue(itemSubType, out var value4))
			{
				value4 = (value3[itemSubType] = new List<DangoBrawlHandBookItemTemplateData>());
			}
			value4.Add(item2);
		}
	}

	private int SortHandBookItemDataFunc(DangoBrawlHandBookItemSortData a, DangoBrawlHandBookItemSortData b)
	{
		if (a.ItemType != b.ItemType)
		{
			return a.ItemType - b.ItemType;
		}
		if (a.ItemSubType != b.ItemSubType)
		{
			return a.ItemSubType - b.ItemSubType;
		}
		if (a.IsUnlocked != b.IsUnlocked)
		{
			if (!a.IsUnlocked)
			{
				return 1;
			}
			return -1;
		}
		if (a.Quality != b.Quality)
		{
			return b.Quality - a.Quality;
		}
		return a.ItemId - b.ItemId;
	}

	private DangoBrawlHandBookTitleTemplateData CreateHandBookTitleData(int itemSubType)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemSubTypeConfigById = DangoBrawlConfig.Instance.GetItemSubTypeConfigById(itemSubType);
		DangoBrawlHandBookTitleTemplateData dangoBrawlHandBookTitleTemplateData = new DangoBrawlHandBookTitleTemplateData();
		DangBrawlHandBookTitleData data = default;
		object obj;
		DangoBrawlItemSubType valueOrDefault;
		if (!itemSubTypeConfigById.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = itemSubTypeConfigById.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		data.Title = (string)obj;
		object obj2;
		if (!itemSubTypeConfigById.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = itemSubTypeConfigById.GetValueOrDefault();
			obj2 = valueOrDefault.Icon;
		}
		if (obj2 == null)
		{
			obj2 = string.Empty;
		}
		data.Icon = (string)obj2;
		dangoBrawlHandBookTitleTemplateData.Data = data;
		return dangoBrawlHandBookTitleTemplateData;
	}

	private DangoBrawlHandBookItemTemplateData CreateHandBookItemData(DangoBrawlHandBookItemSortData itemData, int occupationId)
	{
		return new DangoBrawlHandBookItemTemplateData
		{
			Data = new DangoBrawlHandBookItemData
			{
				ItemId = itemData.ItemId,
				OccupationId = occupationId,
				ItemName = itemData.ItemName,
				ItemIcon = itemData.ItemIcon,
				ItemQuality = itemData.Quality,
				IsUnlocked = itemData.IsUnlocked
			}
		};
	}

	private List<IMultiTemplateGridData> CollectGridDataListByItemType(int itemType)
	{
		if (!TitleMap.TryGetValue(itemType, out Dictionary<int, DangoBrawlHandBookTitleTemplateData> value) || !ItemMap.TryGetValue(itemType, out Dictionary<int, List<DangoBrawlHandBookItemTemplateData>> value2))
		{
			return new List<IMultiTemplateGridData>();
		}
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		foreach (int key in value.Keys)
		{
			if (!value2.TryGetValue(key, out var value3))
			{
				continue;
			}
			List<DangoBrawlHandBookItemTemplateData> list2;
			if (SelectedOccupationIds.Count > 0)
			{
				list2 = new List<DangoBrawlHandBookItemTemplateData>();
				foreach (DangoBrawlHandBookItemTemplateData item in value3)
				{
					if (SelectedOccupationIds.Contains(item.Data.OccupationId))
					{
						list2.Add(item);
					}
				}
				if (list2.Count == 0)
				{
					continue;
				}
			}
			else
			{
				list2 = value3;
			}
			if (value.TryGetValue(key, out var value4))
			{
				list.Add(value4);
			}
			foreach (DangoBrawlHandBookItemTemplateData item2 in list2)
			{
				list.Add(item2);
			}
		}
		return list;
	}

	private List<IMultiTemplateGridData> GetItemGridDataList(EDangoBrawlHandBookItemType itemType)
	{
		if (itemType == EDangoBrawlHandBookItemType.All)
		{
			List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
			{
				foreach (int key in TitleMap.Keys)
				{
					list.AddRange(CollectGridDataListByItemType(key));
				}
				return list;
			}
		}
		return CollectGridDataListByItemType((int)itemType);
	}

	private DangoBrawlHandBookItemTabItem InitItemTypeTabItem()
	{
		return new DangoBrawlHandBookItemTabItem
		{
			OnClickToggleBack = ItemTypeToggleCallBack
		};
	}

	private void ItemTypeToggleCallBack(int gridIndex, DangoBrawlHandBookItemTabData itemData)
	{
		TryPlayUiSequence("Switch1");
		ItemTypeLayout.SelectGridProxy(gridIndex);
		OpenItemTypeTab(itemData.ItemType, collectRedDot: true);
	}

	private void OpenFilterView()
	{
		DangoBrawlHandBookFilterOpenData param = new DangoBrawlHandBookFilterOpenData
		{
			SelectedOccupationIds = new List<int>(SelectedOccupationIds),
			OnConfirm = ApplyOccupationFilter
		};
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlHandBookFilterView, param);
	}

	private void ApplyOccupationFilter(List<int> occupationIds)
	{
		SelectedOccupationIds.Clear();
		SelectedOccupationIds.AddRange(occupationIds);
		FilterItem?.RefreshFilterInfo(SelectedOccupationIds);
		OpenItemTypeTab(CurrentItemType, collectRedDot: false);
	}

	private void ClearOccupationFilter()
	{
		SelectedOccupationIds.Clear();
		FilterItem?.RefreshFilterInfo(SelectedOccupationIds);
		OpenItemTypeTab(CurrentItemType, collectRedDot: false);
	}

	private void InitScrollViewData(EDangoBrawlHandBookItemType itemType)
	{
		CurrentItemType = itemType;
		ScrollDataList.Clear();
		ScrollDataList.AddRange(GetItemGridDataList(itemType));
		int num = 0;
		int num2 = 0;
		foreach (IMultiTemplateGridData scrollData in ScrollDataList)
		{
			if (scrollData is DangoBrawlHandBookItemTemplateData dangoBrawlHandBookItemTemplateData)
			{
				DangoBrawlHandBookItemData data = dangoBrawlHandBookItemTemplateData.Data;
				dangoBrawlHandBookItemTemplateData.OnClickCb = OnItemClick;
				dangoBrawlHandBookItemTemplateData.IsSelected = IsSelected;
				dangoBrawlHandBookItemTemplateData.OnUnlockAnimPlayed = OnUnlockAnimPlayed;
				data.IsNew = data.IsUnlocked && ActivityData.HasNewItemUnlockAnim(data.ItemId);
				if (data.IsUnlocked)
				{
					num++;
				}
				num2++;
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "DangoBrawlGeneral_1014", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			num.ToString(),
			num2.ToString()
		}));
	}

	private void OnItemClick(DangoBrawlHandBookItemData data, int index)
	{
		SelectItemByGridIndex(index);
	}

	private void OnUnlockAnimPlayed(int itemId)
	{
		ActivityData.RemoveNewItemUnlockAnim(itemId);
	}

	private bool IsSelected(int itemId)
	{
		return SelectedItemId == itemId;
	}

	private int GetDefaultSelectedIndex()
	{
		for (int i = 0; i < ScrollDataList.Count; i++)
		{
			if (ScrollDataList[i] is DangoBrawlHandBookItemTemplateData dangoBrawlHandBookItemTemplateData && dangoBrawlHandBookItemTemplateData.Data.IsNew == true)
			{
				return i;
			}
		}
		for (int j = 0; j < ScrollDataList.Count; j++)
		{
			if (ScrollDataList[j] is DangoBrawlHandBookItemTemplateData)
			{
				return j;
			}
		}
		return -1;
	}

	private int GetScrollToGridIndex(int itemIndex)
	{
		if (itemIndex < 0)
		{
			return -1;
		}
		for (int num = itemIndex; num >= 0; num--)
		{
			if (ScrollDataList[num] is DangoBrawlHandBookTitleTemplateData)
			{
				return num;
			}
		}
		return -1;
	}

	private void SelectItemByGridIndex(int index)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (index >= 0 && index < ScrollDataList.Count && ScrollDataList[index] is DangoBrawlHandBookItemTemplateData dangoBrawlHandBookItemTemplateData)
		{
			TryPlayUiSequence("Switch2");
			int selectedIndex = SelectedIndex;
			SelectedItemId = dangoBrawlHandBookItemTemplateData.Data.ItemId;
			SelectedIndex = index;
			if (selectedIndex >= 0 && selectedIndex != index)
			{
				ItemMultiTemplateScrollView.RefreshProxyDirectly(selectedIndex);
			}
			ItemMultiTemplateScrollView.RefreshProxyDirectly(index);
			DangoBrawlHandBookItemTips? itemTips = ItemTips;
			if (itemTips != null)
			{
				UniTaskExtensions.Forget(itemTips.RefreshAsync(dangoBrawlHandBookItemTemplateData.Data));
			}
		}
	}

	private void RefreshMultiScrollView()
	{
		int defaultSelectedIndex = GetDefaultSelectedIndex();
		MultiTemplateScrollViewRefreshContext context = new MultiTemplateScrollViewRefreshContext(ScrollDataList)
		{
			ScrollToGridIndex = GetScrollToGridIndex(defaultSelectedIndex),
			PlayGridAnim = true
		};
		SelectedIndex = -1;
		SelectedItemId = 0;
		ItemMultiTemplateScrollView.RefreshByData(context);
		if (defaultSelectedIndex >= 0)
		{
			SelectItemByGridIndex(defaultSelectedIndex);
		}
	}
}
