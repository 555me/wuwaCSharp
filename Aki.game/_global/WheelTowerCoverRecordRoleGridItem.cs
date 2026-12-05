using Aki.Config;
using UnrealEngine;

public class WheelTowerCoverRecordRoleGridItem : LoopScrollSmallItemGrid<int>
{
	protected override void OnStart()
	{
		BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
	}

	protected override void OnRefresh(int roleId, bool isSelected, int gridIndex)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		int num = WheelTowerModel.Instance.TryGetRealRoleId(roleId);
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(num);
		if (roleDataById != null)
		{
			CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid
			{
				Data = roleDataById,
				ItemConfigId = num
			};
			RoleInfo roleConfig = roleDataById.GetRoleConfig();
			characterSmallItemGrid.SkinId = roleConfig.SkinId;
			characterSmallItemGrid.BottomText = roleDataById.GetName();
			roleConfig = roleDataById.GetRoleConfig();
			characterSmallItemGrid.ElementId = roleConfig.ElementId;
			CharacterSmallItemGrid parameters = characterSmallItemGrid;
			SetUseFixedAsync(bUseFixedAsync: true);
			Apply(parameters);
		}
	}
}
