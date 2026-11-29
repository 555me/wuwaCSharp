using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Game.Module.LinkedItem;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.UiCamera;
using UnrealEngine;

public class FlySkinTabViewModel : ViewModelBase<EFlySkinViewData>
{
	private int RoleDataIdInternal;

	private EFlySkinType SelectedFlySkinTypeInternal = EFlySkinType.Paragliding;

	private int SelectedFlySkinIdInternal = -1;

	private Nullable SelectedFlySkinConfigInternal;

	private FlySkinGridData SelectedGridDataInternal;

	private readonly Dictionary<int, int> SkinIdToGridIndexMapInternal = new Dictionary<int, int>();

	private List<IFlySkinGetWayData> GetWayDataListInternal;

	private string ModelCaseInternal = "";

	public bool UiShowState = true;

	public bool IsApplyToAll;

	public int RoleDataId => RoleDataIdInternal;

	public EFlySkinType SelectedFlySkinType => SelectedFlySkinTypeInternal;

	public int SelectedFlySkinId => SelectedFlySkinIdInternal;

	public FlySkinGridData SelectedGridData => SelectedGridDataInternal;

	public List<IFlySkinGetWayData> GetWayDataList => GetWayDataListInternal;

	public string ModelCase => ModelCaseInternal;

	public FlySkinTabViewModel()
	{
		List<FlySkinGridData> value = new List<FlySkinGridData>();
		DataMap.Add(EFlySkinViewData.GridDataList, value);
		DataMap.Add(EFlySkinViewData.SelectedTab, null);
		DataMap.Add(EFlySkinViewData.SelectedGridIndex, -1);
	}

	public List<FlySkinGridData> GetGridDataList()
	{
		return GetData(EFlySkinViewData.GridDataList) as List<FlySkinGridData>;
	}

	public void SetSelectedTab(EFlySkinTab? selectedTab, bool? notNotify = false)
	{
		SetData(EFlySkinViewData.SelectedTab, selectedTab, notNotify);
	}

	public EFlySkinTab? GetSelectedTab()
	{
		return GetData(EFlySkinViewData.SelectedTab) as EFlySkinTab?;
	}

	public void SetSelectedGridIndex(int gridIndex, bool? notNotify = false)
	{
		SetData(EFlySkinViewData.SelectedGridIndex, gridIndex, notNotify);
	}

	public int GetSelectedGridIndex()
	{
		return (int)GetData(EFlySkinViewData.SelectedGridIndex);
	}

	public void Init(ISkinViewData viewData)
	{
		RoleDataIdInternal = viewData.RoleId;
		SelectedFlySkinIdInternal = viewData.FlySkinId ?? (-1);
		EFlySkinTab valueOrDefault = viewData.FlySkinTab.GetValueOrDefault();
		SetSelectedTab(valueOrDefault, false);
	}

	public void SelectTab(EFlySkinTab tab)
	{
		SelectedFlySkinTypeInternal = FlySkinDefine.flySkinTabToType[tab];
		ModelCaseInternal = FlySkinDefine.flySkinTypeToCase[SelectedFlySkinTypeInternal];
		SetSelectedGridIndex(-1, true);
		UpdateGridData();
		SetSelectedTab(tab, false);
	}

	public void UpdateGridData()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		List<FlySkinGridData> gridDataList = GetGridDataList();
		gridDataList.Clear();
		SkinIdToGridIndexMapInternal.Clear();
		EFlySkinType selectedFlySkinTypeInternal = SelectedFlySkinTypeInternal;
		gridDataList.Add(new FlySkinGridData(0, RoleDataIdInternal, selectedFlySkinTypeInternal));
		foreach (FlySkinConfig item2 in SkinConfig.Instance.GetFlySkinConfigListByType(selectedFlySkinTypeInternal))
		{
			FlySkinConfig current = item2;
			FlySkinGridData item = new FlySkinGridData(current.Id, RoleDataIdInternal, selectedFlySkinTypeInternal, current);
			if (!LinkedItemConfig.Instance.ShouldHide(current.Id, FlySkinModel.Instance.CheckSkinIsUnlock(current.Id)))
			{
				gridDataList.Add(item);
			}
		}
		gridDataList.Sort((FlySkinGridData a, FlySkinGridData b) =>
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			if (!a.SkinConfig.HasValue)
			{
				return -1;
			}
			if (!b.SkinConfig.HasValue)
			{
				return 1;
			}
			if (a.GetIsLock() != b.GetIsLock())
			{
				if (!a.GetIsLock())
				{
					return -1;
				}
				return 1;
			}
			FlySkinConfig value = a.SkinConfig.Value;
			int sortIndex = value.SortIndex;
			value = b.SkinConfig.Value;
			if (sortIndex != value.SortIndex)
			{
				value = b.SkinConfig.Value;
				int sortIndex2 = value.SortIndex;
				value = a.SkinConfig.Value;
				return sortIndex2 - value.SortIndex;
			}
			return b.SkinId - a.SkinId;
		});
		for (int num = 0; num < gridDataList.Count; num++)
		{
			SkinIdToGridIndexMapInternal[gridDataList[num].SkinId] = num;
		}
		SetData(EFlySkinViewData.GridDataList, gridDataList, false);
	}

	public int? GetGridIndexBySkinId(int skinId)
	{
		if (SkinIdToGridIndexMapInternal.TryGetValue(skinId, out var value))
		{
			return value;
		}
		return null;
	}

	public void SelectGridByIndex(int index)
	{
		SelectedGridDataInternal = GetGridDataList()[index];
		SelectedFlySkinIdInternal = SelectedGridDataInternal.SkinId;
		SelectedFlySkinConfigInternal = ((SelectedFlySkinIdInternal > 0) ? SkinConfig.Instance.GetFlySkinConfig(SelectedFlySkinIdInternal) : ((Nullable)null));
		UpdateGetWayDataList();
		SetSelectedGridIndex(index, false);
	}

	public void UpdateGetWayDataList()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		GetWayDataListInternal = new List<IFlySkinGetWayData>();
		if (!SelectedFlySkinConfigInternal.HasValue)
		{
			return;
		}
		FlySkinConfig value = SelectedFlySkinConfigInternal.Value;
		int itemAccessLength = value.ItemAccessLength;
		for (int i = 0; i < itemAccessLength; i++)
		{
			value = SelectedFlySkinConfigInternal.Value;
			int num = value.ItemAccess(i);
			Nullable configById = GetWayConfig.Instance.GetConfigById(num);
			if (configById.HasValue)
			{
				FlySkinGetWayData flySkinGetWayData = new FlySkinGetWayData
				{
					Id = num,
					ConfigId = SelectedFlySkinId
				};
				AccessPath value2 = configById.Value;
				flySkinGetWayData.Type = (EFlySkinGetWayType)value2.Type;
				value2 = configById.Value;
				flySkinGetWayData.Text = value2.Description;
				value2 = configById.Value;
				flySkinGetWayData.SortIndex = value2.SortIndex;
				FlySkinGetWayData item = flySkinGetWayData;
				GetWayDataListInternal.Add(item);
			}
		}
		GetWayDataListInternal.Sort((IFlySkinGetWayData aData, IFlySkinGetWayData bData) =>
		{
			int sortIndex = aData.SortIndex;
			int sortIndex2 = bData.SortIndex;
			return (sortIndex == sortIndex2) ? (bData.Id - aData.Id) : (sortIndex2 - sortIndex);
		});
	}

	public void SetUiShowState(bool state)
	{
		UiShowState = state;
	}

	public void SetIsApplyToAll(bool value)
	{
		IsApplyToAll = value;
	}

	public void ResetSelectedTab()
	{
		SetSelectedTab(null, false);
		SetSelectedGridIndex(-1, false);
	}

	public UiCameraInputBindingData GetFlySkinTabCameraInputData(UUIDraggableComponent dragItem)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		string rowName = "翱翔滑翔皮肤旋转查看";
		SUiRoleCameraSetting value = UiRoleCameraConfig.Instance.GetRoleCameraConfig(rowName).Value;
		FVectorDouble val = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName(ModelCaseInternal).Value, (ECollectActorType)1).D_K2_GetActorLocation();
		return new UiCameraInputBindingData
		{
			DragComponent = dragItem,
			CameraSettingConfig = value,
			SourceLocation = FVectorDouble.op_Implicit(ref val)
		};
	}
}
