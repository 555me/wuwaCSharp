using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.UiCamera;
using UnrealEngine;

namespace CSharpScript.Game.Module.Skin.Role.View;

public class RoleSkinViewModel : ViewModelBase<ERoleSkinTabViewData>
{
	public RoleSkinViewModel()
	{
		int num = 0;
		DataMap[ERoleSkinTabViewData.SelectRoleSkinId] = num;
		bool flag = false;
		DataMap[ERoleSkinTabViewData.IsWearWeaponSkin] = flag;
	}

	public void Init(ISkinViewData viewData)
	{
		if (GetSelectRoleSkinId() <= 0)
		{
			RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(viewData.RoleId);
			SetSelectRoleSkinId(roleInstanceById.GetRoleSkinId());
		}
	}

	public void SetSelectRoleSkinId(int selectRoleSkinId, bool notNotify = false)
	{
		SetData(ERoleSkinTabViewData.SelectRoleSkinId, selectRoleSkinId, notNotify);
	}

	public int GetSelectRoleSkinId()
	{
		return (int)GetData(ERoleSkinTabViewData.SelectRoleSkinId);
	}

	public void SetIsWearWeaponSkin(bool isWearWeaponSkin, bool notNotify = false)
	{
		SetData(ERoleSkinTabViewData.IsWearWeaponSkin, isWearWeaponSkin, notNotify);
	}

	public bool GetIsWearWeaponSkin()
	{
		return (bool)GetData(ERoleSkinTabViewData.IsWearWeaponSkin);
	}

	public UiCameraInputBindingData GetRoleTabCameraInputData(UUIDraggableComponent dragItem, TsUiSceneRoleActor roleActor)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		string rowName = (GetIsWearWeaponSkin() ? PayShopConfig.Instance.GetBuySkinDetailWeaponCameraConfigId() : PayShopConfig.Instance.GetBuySkinDetailRoleCameraConfigId());
		int selectRoleSkinId = GetSelectRoleSkinId();
		SUiRoleCameraSetting? roleCameraConfigBySkin = UiRoleCameraConfig.Instance.GetRoleCameraConfigBySkin(rowName, selectRoleSkinId);
		FVectorDouble val = ((AActor)roleActor).D_K2_GetActorLocation();
		int roleConfigId = (roleActor?.Model?.CheckGetComponent<UiRoleDataComponent>()).RoleConfigId;
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleConfigId).Value;
		string roleBody = value.RoleBody;
		SUiRoleCameraOffsetSetting? roleCameraOffsetConfig = UiRoleCameraConfig.Instance.GetRoleCameraOffsetConfig(roleBody);
		return new UiCameraInputBindingData
		{
			DragComponent = dragItem,
			CameraSettingConfig = roleCameraConfigBySkin.Value,
			CameraOffsetConfig = roleCameraOffsetConfig,
			SourceLocation = FVectorDouble.op_Implicit(ref val)
		};
	}
}
