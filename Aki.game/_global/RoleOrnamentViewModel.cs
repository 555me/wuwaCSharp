using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.UiCamera;
using UnrealEngine;

public class RoleOrnamentViewModel : CSharpScript.Game.Module.Skin.ViewModelBase<ERoleOrnamentTabViewData>
{
	private ISkinViewData ViewDataInternal;

	public ISkinViewData ViewData => ViewDataInternal;

	public RoleOrnamentViewModel()
	{
		DataMap[ERoleOrnamentTabViewData.SelectedOrnamentId] = 0;
		DataMap[ERoleOrnamentTabViewData.SelectedSkinId] = 0;
		DataMap[ERoleOrnamentTabViewData.PreSelectedOrnamentId] = 0;
	}

	public void Init(ISkinViewData viewData)
	{
		ViewDataInternal = viewData;
	}

	public void SetSelectedOrnamentId(int ornamentId, bool notNotify = false)
	{
		SetData(ERoleOrnamentTabViewData.SelectedOrnamentId, ornamentId, notNotify);
	}

	public int GetSelectedOrnamentId()
	{
		return (int)GetData(ERoleOrnamentTabViewData.SelectedOrnamentId);
	}

	public void SetSelectedSkinId(int skinId, bool notNotify = false)
	{
		SetData(ERoleOrnamentTabViewData.SelectedSkinId, skinId, notNotify);
	}

	public int GetSelectedSkinId()
	{
		return (int)GetData(ERoleOrnamentTabViewData.SelectedSkinId);
	}

	public void SetPreSelectedOrnamentId(int ornamentId, bool notNotify = false)
	{
		SetData(ERoleOrnamentTabViewData.PreSelectedOrnamentId, ornamentId, notNotify);
	}

	public int GetPreSelectedOrnamentId()
	{
		object data = GetData(ERoleOrnamentTabViewData.PreSelectedOrnamentId);
		if (data == null)
		{
			return 0;
		}
		return (int)data;
	}

	public UiCameraInputBindingData GetOrnamentTabCameraInputData(UUIDraggableComponent dragItem, TsUiSceneRoleActor roleActor, bool isHidingUi)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		int selectedOrnamentId = GetSelectedOrnamentId();
		Ornament value = RoleConfig.Instance.GetOrnamentConfig(selectedOrnamentId).Value;
		string text = (isHidingUi ? value.HideUiCameraConfig : value.UiCameraConfig);
		if (string.IsNullOrEmpty(text))
		{
			text = PayShopConfig.Instance.GetBuySkinDetailRoleCameraConfigId();
		}
		string text2 = (isHidingUi ? value.HideUiCameraOffsetConfig : value.UiCameraOffsetConfig);
		SUiRoleCameraSetting value2 = UiRoleCameraConfig.Instance.GetRoleCameraConfig(text).Value;
		SUiRoleCameraOffsetSetting? cameraOffsetConfig = null;
		if (!string.IsNullOrEmpty(text2))
		{
			SUiRoleCameraOffsetSetting? roleCameraOffsetConfig = UiRoleCameraConfig.Instance.GetRoleCameraOffsetConfig(text2);
			if (roleCameraOffsetConfig.HasValue)
			{
				cameraOffsetConfig = roleCameraOffsetConfig.Value;
			}
		}
		FVectorDouble val = ((AActor)roleActor).D_K2_GetActorLocation();
		return new UiCameraInputBindingData
		{
			DragComponent = dragItem,
			CameraSettingConfig = value2,
			CameraOffsetConfig = cameraOffsetConfig,
			SourceLocation = FVectorDouble.op_Implicit(ref val)
		};
	}

	public int GetDefaultSkinId(int roleId)
	{
		List<RoleSkinData> roleSkinDataList = RoleSkinModel.Instance.GetRoleSkinDataList(roleId);
		RoleOrnamentModel instance = RoleOrnamentModel.Instance;
		for (int i = 0; i < roleSkinDataList.Count; i++)
		{
			RoleSkinData roleSkinData = roleSkinDataList[i];
			if (roleSkinData.IsWear() && instance.GetSkinAllOrnaments(roleSkinData.GetItemId()).Count > 0)
			{
				return roleSkinData.GetItemId();
			}
		}
		for (int j = 0; j < roleSkinDataList.Count; j++)
		{
			RoleSkinData roleSkinData2 = roleSkinDataList[j];
			if (instance.GetSkinAllOrnaments(roleSkinData2.GetItemId()).Count > 0)
			{
				return roleSkinData2.GetItemId();
			}
		}
		return roleSkinDataList[0].GetItemId();
	}

	public int GetDefaultOrnamentId(int skinId)
	{
		return RoleOrnamentModel.Instance.GetSkinAllOrnaments(skinId, true)[0];
	}
}
