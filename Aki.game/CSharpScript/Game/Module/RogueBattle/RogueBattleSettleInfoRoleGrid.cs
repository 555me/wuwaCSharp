using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleSettleInfoRoleGrid : LoopScrollMediumItemGrid<RogueResGainData>
{
	protected override void OnRefresh(RogueResGainData data, bool isSelected, int gridIndex)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(data.RogueResRole.RoleIdOrTrialRoleId);
		if (roleDataById == null)
		{
			Log.Instance.Error((ELogModule)221, (ELogAuthor)35, "刷新角色信息失败，角色配置不存在", new ReadOnlySpan<(string, object)>(("ConfigId:", (object)data.RogueResRole.RoleIdOrTrialRoleId)));
			return;
		}
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid
		{
			ItemConfigId = data.RogueResRole.RoleIdOrTrialRoleId,
			SkinId = roleDataById.GetRoleSkinId()
		};
		ElementInfo value = roleDataById.GetElementInfo().Value;
		characterMediumItemGrid.ElementId = value.Id;
		characterMediumItemGrid.Data = data;
		characterMediumItemGrid.IsTrialRoleVisible = roleDataById.IsTrialRole();
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		Apply(parameters);
		ItemGridComponent component = RefreshComponent(typeof(_003CRogueBattleSettleInfoRoleGrid_003EF4C055BC0C396696E7E5BAE8054587EF69924311750C95E1C4B8449D42628F438__RogueBattleSettleInfoRoleGridLevelComponent), true, data);
		SetComponentVisible(component, bVisible: true);
	}
}
