using Aki.Config;
using CSharpScript.Game.Module.RoleUi;

public class RuntimeRoleDisplayModel : RoleDisplayModelBase
{
	private RoleDataBase? RoleDataInternal;

	public override ERoleDisplaySourceType SourceType => ERoleDisplaySourceType.RuntimeData;

	public override RoleDataBase? OriginRoleData => RoleDataInternal;

	public void InitByRoleData(RoleDataBase data)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		int dataId = data.GetDataId();
		bool isInTeam = SceneTeamModel.Instance.GetTeamItem(dataId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.ConfigId,
			IncludeMecha = false
		}) != null;
		ERoleTypeTag roleTypeTagByRoleId = RoleDevUtils.GetRoleTypeTagByRoleId(dataId);
		RoleInfo roleConfig = data.GetRoleConfig();
		InitBase(new RoleDisplayModelBaseInitParams
		{
			Id = dataId,
			Name = ConfigMultiTextLang.GetLocalTextNew(roleConfig.Name, (string)null),
			SkinId = data.GetRoleSkinId(),
			ElementId = roleConfig.ElementId,
			Level = data.GetLevelData().GetLevel(),
			IsInTeam = isInTeam,
			IsTrial = false,
			IsNew = data.GetIsNew(),
			TypeTag = roleTypeTagByRoleId
		});
		RoleDataInternal = data;
	}

	public void InitByRoleId(int roleId)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		bool isInTeam = SceneTeamModel.Instance.GetTeamItem(roleId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.ConfigId,
			IncludeMecha = false
		}) != null;
		ERoleTypeTag roleTypeTagByRoleId = RoleDevUtils.GetRoleTypeTagByRoleId(roleId);
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleId).Value;
		InitBase(new RoleDisplayModelBaseInitParams
		{
			Id = roleId,
			Name = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null),
			SkinId = value.SkinId,
			ElementId = value.ElementId,
			Level = 0,
			IsInTeam = isInTeam,
			IsTrial = false,
			IsNew = false,
			TypeTag = roleTypeTagByRoleId
		});
	}
}
