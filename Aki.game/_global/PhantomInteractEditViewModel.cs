using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Area;

public class PhantomInteractEditViewModel
{
	private readonly List<int> FilteredGridMonsterIds = new List<int>();

	private readonly List<int> FilteredRecommendedMonsterIds = new List<int>();

	private readonly List<int> FilteredElseMonsterIds = new List<int>();

	private readonly HashSet<int> AreaSet = new HashSet<int>();

	private Action<PhantomInteractEditViewModel>? ConfirmEquipHandlerInternal;

	private Action<PhantomInteractEditViewModel>? EquipRecommendHandlerInternal;

	private Action<PhantomInteractEditViewModel>? MoveNextSkinHandlerInternal;

	private Action? EquipRecommendCallbackInternal;

	public int SelectedItemIndex { get; set; }

	public EPhantomInteractEditBtnState BtnState { get; set; } = EPhantomInteractEditBtnState.Equip;

	public bool BtnAvailable { get; set; } = true;

	public IPhantomInteractItemData? SelectedItemData { get; set; }

	public PhantomInteractDetailViewModel DetailViewModel { get; set; } = new PhantomInteractDetailViewModel();

	public bool ShowDetail { get; set; }

	public List<IPhantomGridListData> GridsDataList { get; set; } = new List<IPhantomGridListData>();

	public (int, int) SelectedGridItemIndex { get; set; } = (-1, -1);

	public Dictionary<int, PhantomInteractEditGridViewModel> GridViewModelMap { get; set; } = new Dictionary<int, PhantomInteractEditGridViewModel>();

	private List<int> SortGridViewModelIds { get; set; } = new List<int>();

	private PhantomInteractEditGridViewModel? SelectedGridDataInternal { get; set; }

	private PhantomInteractInfoData InfoData { get; set; } = new PhantomInteractInfoData();

	private int? FilterCost { get; set; }

	private bool? FilterIsSpecial { get; set; }

	private List<int> RecommendedMonsterIds { get; set; } = new List<int>();

	public PhantomInteractEditGridViewModel? SelectedGridData => SelectedGridDataInternal;

	private void LocalLog(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	public void ConfirmEquipHandler()
	{
		if (ConfirmEquipHandlerInternal != null)
		{
			ConfirmEquipHandlerInternal(this);
		}
	}

	public void SetConfirmEquipHandler(Action<PhantomInteractEditViewModel>? handler)
	{
		ConfirmEquipHandlerInternal = handler;
	}

	public void EquipRecommendHandler()
	{
		if (EquipRecommendHandlerInternal != null)
		{
			EquipRecommendHandlerInternal(this);
		}
	}

	public void SetEquipRecommendHandler(Action<PhantomInteractEditViewModel>? handler)
	{
		EquipRecommendHandlerInternal = handler;
	}

	public void EquipRecommendCallback()
	{
		if (EquipRecommendCallbackInternal != null)
		{
			EquipRecommendCallbackInternal();
			EquipRecommendCallbackInternal = null;
		}
	}

	public void SetEquipRecommendCallback(Action? callback)
	{
		EquipRecommendCallbackInternal = callback;
	}

	public void MoveNextSkinHandler()
	{
		if (MoveNextSkinHandlerInternal != null)
		{
			MoveNextSkinHandlerInternal(this);
			RefreshDetail();
		}
	}

	public void SetMoveNextSkinHandler(Action<PhantomInteractEditViewModel>? handler)
	{
		MoveNextSkinHandlerInternal = handler;
	}

	public List<int> GetFilteredRecommendedIdList()
	{
		return FilteredRecommendedMonsterIds;
	}

	public void InitData(PhantomInteractInfoData infoData, int selectedItemIndex)
	{
		InfoData = infoData;
		int currentAreaId = AreaModel.Instance.GetCurrentAreaId();
		RecommendedMonsterIds = LoadAreaRelativeData(currentAreaId);
		InitGridViewModels(infoData.GridItemDataList);
		RefreshFilterGridViewData();
		SelectItem(selectedItemIndex);
		IPhantomInteractItemData? selectedItemData = SelectedItemData;
		if (selectedItemData == null || selectedItemData.MonsterId != 0)
		{
			return;
		}
		int num = 0;
		if (GridsDataList.Count > 0)
		{
			IPhantomGridListData phantomGridListData = GridsDataList[0];
			if (phantomGridListData != null && phantomGridListData.MonsterIds.Count > 0)
			{
				num = phantomGridListData.MonsterIds[0];
			}
		}
		if (num > 0)
		{
			SelectGrid(num);
		}
	}

	public void SelectItem(int index)
	{
		SelectedItemIndex = index;
		SelectedItemData = InfoData.EquippedVisionData[index];
		if (SelectedItemData.MonsterId == 0)
		{
			RefreshDetail();
		}
		else
		{
			SelectGrid(SelectedItemData.MonsterId);
		}
		RefreshBtnState();
	}

	public void SelectGrid(int monsterId)
	{
		SelectedGridItemIndex = SelectGridViewModel(monsterId);
		IPhantomInteractItemData? selectedItemData = SelectedItemData;
		if (selectedItemData != null && selectedItemData.MonsterId == 0)
		{
			BtnState = EPhantomInteractEditBtnState.Equip;
		}
		else
		{
			BtnState = EPhantomInteractEditBtnState.Swap;
		}
		RefreshDetail();
		RefreshBtnState();
	}

	public int FindGridIndexInMultiTemplate(int monsterId)
	{
		if (FilteredRecommendedMonsterIds.Count <= 0)
		{
			return FilteredElseMonsterIds.FindIndex((int id) => id == monsterId);
		}
		int num = FilteredRecommendedMonsterIds.FindIndex((int id) => id == monsterId);
		if (num >= 0)
		{
			return num + 1;
		}
		int num2 = FilteredElseMonsterIds.FindIndex((int id) => id == monsterId);
		if (num2 >= 0)
		{
			return num2 + FilteredRecommendedMonsterIds.Count + 2;
		}
		return -1;
	}

	private void RefreshBtnState()
	{
		if (SelectedGridData == null)
		{
			BtnState = EPhantomInteractEditBtnState.Invisible;
			BtnAvailable = false;
			return;
		}
		BtnAvailable = SelectedGridData.IsUnlocked;
		IPhantomInteractItemData? selectedItemData = SelectedItemData;
		if (selectedItemData != null && selectedItemData.MonsterId == 0)
		{
			BtnState = EPhantomInteractEditBtnState.Equip;
			return;
		}
		bool flag = SelectedItemData?.MonsterId == SelectedGridData?.MonsterId;
		BtnState = (flag ? EPhantomInteractEditBtnState.UnEquip : EPhantomInteractEditBtnState.Swap);
	}

	private void InitGridViewModels(List<IPhantomInteractGridData> gridDataList)
	{
		GridViewModelMap.Clear();
		foreach (IPhantomInteractGridData gridData in gridDataList)
		{
			PhantomInteractEditGridViewModel phantomInteractEditGridViewModel = new PhantomInteractEditGridViewModel(gridData);
			phantomInteractEditGridViewModel.IsInArea = CheckInteractAreaListInRecommendArea((IReadOnlyList<int>)gridData.InteractAreaList);
			GridViewModelMap[gridData.MonsterId] = phantomInteractEditGridViewModel;
		}
		foreach (int recommendedMonsterId in RecommendedMonsterIds)
		{
			if (!GridViewModelMap.ContainsKey(recommendedMonsterId))
			{
				PhantomInteractGridData phantomInteractGridData = new PhantomInteractGridData();
				phantomInteractGridData.LoadLockData(recommendedMonsterId);
				PhantomInteractEditGridViewModel phantomInteractEditGridViewModel2 = new PhantomInteractEditGridViewModel(phantomInteractGridData);
				phantomInteractEditGridViewModel2.IsInArea = true;
				GridViewModelMap[phantomInteractGridData.MonsterId] = phantomInteractEditGridViewModel2;
			}
		}
		List<PhantomInteractEditGridViewModel> list = NoLinq.SortToList<PhantomInteractEditGridViewModel>((IEnumerable<PhantomInteractEditGridViewModel>)GridViewModelMap.Values, (Comparison<PhantomInteractEditGridViewModel>)((PhantomInteractEditGridViewModel left, PhantomInteractEditGridViewModel right) => left.SortId.CompareTo(right.SortId)));
		SortGridViewModelIds = NoLinq.SelectToList<PhantomInteractEditGridViewModel, int>((IEnumerable<PhantomInteractEditGridViewModel>)list, (Func<PhantomInteractEditGridViewModel, int>)((PhantomInteractEditGridViewModel model) => model.MonsterId));
	}

	private (int, int) SelectGridViewModel(int monsterId)
	{
		if (GridsDataList == null)
		{
			return (-1, -1);
		}
		(int, int)? tuple = null;
		for (int i = 0; i < GridsDataList.Count; i++)
		{
			IPhantomGridListData phantomGridListData = GridsDataList[i];
			for (int j = 0; j < phantomGridListData.MonsterIds.Count; j++)
			{
				int num = phantomGridListData.MonsterIds[j];
				if (GridViewModelMap.TryGetValue(num, out PhantomInteractEditGridViewModel value) && value != null)
				{
					value.IsSelected = num == monsterId;
					if (!tuple.HasValue && value.IsSelected)
					{
						tuple = (i, j);
						SelectedGridDataInternal = value;
					}
				}
			}
		}
		return tuple ?? (-1, -1);
	}

	private void RefreshDetail()
	{
		int? num = null;
		if (SelectedGridData != null)
		{
			num = SelectedGridData.MonsterId;
		}
		else if (SelectedItemData != null)
		{
			num = SelectedItemData.MonsterId;
		}
		if (!num.HasValue || num == 0)
		{
			ShowDetail = false;
			return;
		}
		ShowDetail = true;
		DetailViewModel.RefreshData(SelectedGridData);
	}

	public void SetFilterCost(int cost)
	{
		FilterCost = ((cost > 0) ? new int?(cost) : ((int?)null));
	}

	public void SetFilterIsSpecial(EFilterIsSpecialOption option)
	{
		bool? filterIsSpecial = null;
		switch (option)
		{
		case EFilterIsSpecialOption.Special:
			filterIsSpecial = true;
			break;
		case EFilterIsSpecialOption.NonSpecial:
			filterIsSpecial = false;
			break;
		}
		FilterIsSpecial = filterIsSpecial;
	}

	public void RefreshFilterGridViewData()
	{
		FilteredGridMonsterIds.Clear();
		FilteredRecommendedMonsterIds.Clear();
		FilteredElseMonsterIds.Clear();
		int num = 0;
		foreach (int sortGridViewModelId in SortGridViewModelIds)
		{
			if (!GridViewModelMap.TryGetValue(sortGridViewModelId, out PhantomInteractEditGridViewModel value) || value == null || !FilterOnItem(value))
			{
				continue;
			}
			FilteredGridMonsterIds.Add(value.MonsterId);
			if (CheckInteractAreaListInRecommendArea((IReadOnlyList<int>)value.InteractAreaList))
			{
				FilteredRecommendedMonsterIds.Add(value.MonsterId);
				if (value.IsUnlocked)
				{
					num++;
				}
			}
			else
			{
				FilteredElseMonsterIds.Add(value.MonsterId);
			}
		}
		if (FilteredRecommendedMonsterIds.Count == 0)
		{
			GridsDataList = new List<IPhantomGridListData>
			{
				new PhantomGridListData
				{
					TitleType = EGridTitleType.Hide,
					MonsterIds = FilteredElseMonsterIds
				}
			};
		}
		else
		{
			GridsDataList = new List<IPhantomGridListData>
			{
				new PhantomGridListData
				{
					TitleType = ((num > 0) ? EGridTitleType.Recommend : EGridTitleType.RecommendEmpty),
					MonsterIds = FilteredRecommendedMonsterIds
				}
			};
			if (FilteredElseMonsterIds.Count > 0)
			{
				GridsDataList.Add(new PhantomGridListData
				{
					TitleType = EGridTitleType.Else,
					MonsterIds = FilteredElseMonsterIds
				});
			}
		}
		int num2 = 0;
		if (GridsDataList.Count > 0)
		{
			IPhantomGridListData phantomGridListData = GridsDataList[0];
			if (phantomGridListData != null && phantomGridListData.MonsterIds.Count > 0)
			{
				num2 = phantomGridListData.MonsterIds[0];
			}
		}
		if (num2 > 0)
		{
			SelectGrid(num2);
		}
	}

	private bool FilterOnItem(IPhantomInteractGridData data)
	{
		if (FilterCost.HasValue && data.Cost != FilterCost.Value)
		{
			return false;
		}
		if (FilterIsSpecial.HasValue && data.IsSpecial != FilterIsSpecial.Value)
		{
			return false;
		}
		return true;
	}

	private List<int> LoadAreaRelativeData(int currentAreaId)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		AreaSet.Clear();
		List<int> allAreaIdInheritableById = AreaModel.Instance.GetAllAreaIdInheritableById(currentAreaId);
		foreach (int item in allAreaIdInheritableById)
		{
			AreaSet.Add(item);
		}
		List<int> list = new List<int>();
		IReadOnlyList<CalabashDevelopReward> calabashDevelopList = CalabashConfig.Instance.GetCalabashDevelopList();
		if (calabashDevelopList != null)
		{
			foreach (CalabashDevelopReward item2 in calabashDevelopList)
			{
				CalabashDevelopReward current2 = item2;
				if (CheckInteractAreaListInRecommendArea(current2))
				{
					list.Add(current2.MonsterId);
				}
			}
		}
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("当前所属的所有区域", allAreaIdInheritableById);
		buffer[1] = ("推荐声骸列表", list);
		LocalLog("[声骸显像]加载当前地区推荐声骸", buffer);
		return list;
	}

	private bool CheckInteractAreaListInRecommendArea(IReadOnlyList<int> interactAreaIds)
	{
		for (int i = 0; i < interactAreaIds.Count; i++)
		{
			if (AreaSet.Contains(interactAreaIds[i]))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckInteractAreaListInRecommendArea(CalabashDevelopReward config)
	{
		int[] interactAreaListArray = config.GetInteractAreaListArray();
		if (interactAreaListArray == null)
		{
			return false;
		}
		int[] array = interactAreaListArray;
		foreach (int item in array)
		{
			if (AreaSet.Contains(item))
			{
				return true;
			}
		}
		return false;
	}
}
