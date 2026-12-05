using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapRoleLayoutGrid : LoopScrollMediumItemGrid<IRogueBattleMapRoleGridInfo>
{
	private IRogueBattleMapRoleGridInfo RoleData;

	protected override void OnRefresh(IRogueBattleMapRoleGridInfo data, bool isSelected, int gridIndex)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		RoleData = data;
		bool flag = !data.IsGain;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(data.ConfigId);
		bool roleIsRogueTrial = RogueBattleModel.Instance.GetRoleIsRogueTrial(data.ConfigId);
		SetUseFixedAsync(bUseFixedAsync: true);
		RoleInfo value;
		if (flag)
		{
			bool roleCantGet = RogueBattleModel.Instance.GetRoleCantGet(data.ConfigId);
			CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid
			{
				ItemConfigId = data.ConfigId
			};
			value = roleConfig.Value;
			characterMediumItemGrid.SkinId = value.SkinId;
			characterMediumItemGrid.BottomTextId = (roleCantGet ? "RogueResRole_Unable" : "RogueRes_Overall_Role_9");
			value = roleConfig.Value;
			characterMediumItemGrid.ElementId = value.ElementId;
			characterMediumItemGrid.Data = data;
			characterMediumItemGrid.IsDisable = true;
			characterMediumItemGrid.IsTrialRoleVisible = roleIsRogueTrial;
			CharacterMediumItemGrid parameters = characterMediumItemGrid;
			Apply(parameters);
		}
		else
		{
			CharacterMediumItemGrid characterMediumItemGrid2 = new CharacterMediumItemGrid
			{
				ItemConfigId = data.ConfigId
			};
			value = roleConfig.Value;
			characterMediumItemGrid2.SkinId = value.SkinId;
			value = roleConfig.Value;
			characterMediumItemGrid2.ElementId = value.ElementId;
			characterMediumItemGrid2.Data = data;
			characterMediumItemGrid2.IsTrialRoleVisible = roleIsRogueTrial;
			CharacterMediumItemGrid parameters2 = characterMediumItemGrid2;
			Apply(parameters2);
		}
		SetBottomStarTextVisible(data);
	}

	public void SetBottomStarTextVisible(IRogueBattleMapRoleGridInfo data)
	{
		ItemGridComponent component = RefreshComponent(typeof(MediumItemGridRogueRoleLevelComponent), true, data);
		SetComponentVisible(component, RogueBattleModel.Instance.IsRoleGot(data.ConfigId));
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			EventSystem.Instance.Emit(EEventName.RogueResMapSummaryTeamUpdate, RoleData.ConfigId);
		}
	}
}
