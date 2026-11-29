using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleTeamRoleGrid : LoopScrollMediumItemGrid<IRogueBattleTeamRoleGridInfo>
{
	protected override void OnRefresh(IRogueBattleTeamRoleGridInfo data, bool isSelected, int gridIndex)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		int dataId = data.RoleData.GetDataId();
		RoleDataBase? roleDataById = RoleModel.Instance.GetRoleDataById(dataId);
		RoleInfo roleConfig = roleDataById.GetRoleConfig();
		int incIdByRoleId = RogueBattleModel.Instance.GetIncIdByRoleId(dataId);
		RogueResRole roleInfoById = RogueBattleModel.Instance.GetRoleInfoById(incIdByRoleId);
		int roleIndex = RoleSelectModel.Instance.GetRoleIndex(dataId);
		int roleSkinId = roleDataById.GetRoleSkinId();
		IMediumLevelAndStar lvAndStar = new MediumLevelAndStar
		{
			Star = roleInfoById.Level
		};
		CharacterMediumItemGrid parameters = new CharacterMediumItemGrid
		{
			ItemConfigId = dataId,
			SkinId = roleSkinId,
			Index = ((roleIndex > 0) ? new int?(roleIndex) : ((int?)null)),
			ElementId = roleConfig.ElementId,
			FrameEffect = data.IsLinkOn,
			LvAndStar = lvAndStar,
			Data = data
		};
		Apply(parameters);
		bool bSelected = RoleSelectModel.Instance.SelectedRoleSet.Contains(dataId);
		SetSelected(bSelected, bForce: true);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	public void OnForceSelected(bool bSelected)
	{
		SetSelected(bSelected, bForce: true);
	}
}
