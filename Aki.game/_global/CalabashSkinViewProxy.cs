using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.UiCamera;
using UnrealEngine;

public class CalabashSkinViewProxy : ViewModelBase<ECalabashSkinViewData>
{
	private bool NeedStopRotateInternal;

	private int FailRequestCdInternal;

	private int PrevEquipSkinIdInternal;

	private int SkinIdFromSkipInternal;

	private Func<UUIDraggableComponent>? GetDragItemFunc;

	public bool NeedLoadModel;

	public bool NeedStopRotate => NeedStopRotateInternal;

	public int FailRequestCd => FailRequestCdInternal;

	public int PrevEquipSkinId => PrevEquipSkinIdInternal;

	public CalabashSkinViewProxy()
	{
		List<CalabashSkinData> value = new List<CalabashSkinData>();
		DataMap.Add(ECalabashSkinViewData.SkinDataList, value);
		DataMap.Add(ECalabashSkinViewData.EquipSkinId, 0);
		DataMap.Add(ECalabashSkinViewData.SelectedSkinId, 0);
	}

	public void Init(ISkinViewData viewData)
	{
		SkinIdFromSkipInternal = viewData.CalabashSkinId.GetValueOrDefault();
		FailRequestCdInternal = SkinConfig.Instance.GetCalabashSkinFailRequestCd();
		NeedStopRotateInternal = SkinConfig.Instance.GetCalabashSkinNeedStopRotate();
		InitSkinDataList();
		InitGridSelected();
	}

	public List<CalabashSkinData> GetSkinDataList()
	{
		return GetData(ECalabashSkinViewData.SkinDataList) as List<CalabashSkinData>;
	}

	public CalabashSkinData GetSkinDataByIndex(int index)
	{
		return GetSkinDataList()[index];
	}

	public CalabashSkinData GetSkinDataBySkinId(int skinId)
	{
		int dataIndexBySkinId = GetDataIndexBySkinId(skinId);
		return GetSkinDataByIndex(dataIndexBySkinId);
	}

	public void SetEquipSkinId(int skinId, bool notNotify = false)
	{
		PrevEquipSkinIdInternal = GetEquipSkinId();
		SetData(ECalabashSkinViewData.EquipSkinId, skinId, notNotify);
	}

	public int GetEquipSkinId()
	{
		return (int)GetData(ECalabashSkinViewData.EquipSkinId);
	}

	public void SetSelectedSkinId(int skinId, bool notNotify = false)
	{
		SetData(ECalabashSkinViewData.SelectedSkinId, skinId, notNotify);
	}

	public int GetSelectedSkinId()
	{
		return (int)GetData(ECalabashSkinViewData.SelectedSkinId);
	}

	public void SetGetDragItemFunc(Func<UUIDraggableComponent> getDragItemFunc)
	{
		GetDragItemFunc = getDragItemFunc;
	}

	public UUIDraggableComponent GetDragItem()
	{
		return GetDragItemFunc?.Invoke();
	}

	private CalabashSkinData CreateCalabashSkinGridData(int skinId)
	{
		return new CalabashSkinData(skinId);
	}

	public int GetDataIndexBySkinId(int skinId)
	{
		int num = GetSkinDataList().FindIndex((CalabashSkinData data) => data.SkinId == skinId);
		return (num >= 0) ? num : 0;
	}

	public UiCameraInputBindingData GetCalabashSkinTabCameraInputData()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		SUiRoleCameraSetting? roleCameraConfig = UiRoleCameraConfig.Instance.GetRoleCameraConfig("葫芦皮肤旋转查看");
		FVectorDouble val = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("TerminalCase").Value, (ECollectActorType)1).D_K2_GetActorLocation();
		return new UiCameraInputBindingData
		{
			DragComponent = GetDragItem(),
			CameraSettingConfig = roleCameraConfig.Value,
			SourceLocation = FVectorDouble.op_Implicit(ref val)
		};
	}

	public void InitGridSelected()
	{
		if (SkinIdFromSkipInternal != 0)
		{
			SetSelectedSkinId(SkinIdFromSkipInternal);
		}
		else
		{
			SetSelectedSkinId(CalabashSkinModel.Instance.GetCurrentEquipSkinId());
		}
		SetEquipSkinId(PrevEquipSkinIdInternal = CalabashSkinModel.Instance.GetCurrentEquipSkinId());
	}

	public void InitSkinDataList()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<CalabashSkin> calabashSkinConfigList = SkinConfig.Instance.GetCalabashSkinConfigList();
		CalabashSkinData item = CreateCalabashSkinGridData(0);
		List<CalabashSkinData> skinDataList = GetSkinDataList();
		skinDataList.Add(item);
		foreach (CalabashSkin item3 in calabashSkinConfigList)
		{
			CalabashSkin current = item3;
			CalabashSkin calabashSkinConfig = SkinConfig.Instance.GetCalabashSkinConfig(current.Id);
			if (InventoryModel.Instance.GetItemCountByConfigId(calabashSkinConfig.Id) > 0 || calabashSkinConfig.ShowWhenLocked)
			{
				CalabashSkinData item2 = CreateCalabashSkinGridData(current.Id);
				skinDataList.Add(item2);
			}
		}
		skinDataList.Sort((CalabashSkinData aSkinData, CalabashSkinData bSkinData) =>
		{
			if (aSkinData.IsEmptyData != bSkinData.IsEmptyData)
			{
				if (!aSkinData.IsEmptyData)
				{
					return 1;
				}
				return -1;
			}
			bool isLock = aSkinData.GetIsLock();
			bool isLock2 = bSkinData.GetIsLock();
			return (isLock != isLock2) ? (isLock ? 1 : (-1)) : (bSkinData.SortIndex - aSkinData.SortIndex);
		});
	}

	public bool CalabashGridItemCanExecuteChange(object parameters, bool _, EToggleState state)
	{
		int skinId = (parameters as CalabashSkinData).SkinId;
		return GetSelectedSkinId() != skinId;
	}
}
