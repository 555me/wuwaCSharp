using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopGridItem : LoopScrollMediumItemGrid<RoleDevelopData>
{
	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, bForce: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	protected override void OnRefresh(RoleDevelopData data, bool isSelected, int gridIndex)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		int id = data.GetId();
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(id);
		string bottomText = data.GetDevelopRoleData().GetName();
		bool flag = RoleModel.Instance.IsRoleOwned(id);
		bool flag2 = RoleDevelopModel.Instance.DevTargetRoleId == id;
		bool value = SceneTeamModel.Instance.GetTeamItem(id, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.ConfigId,
			OnlyMyRole = true,
			IncludeMecha = false
		}) != null;
		if (flag)
		{
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(id);
			bottomText = ConfigMultiTextLang.GetLocalTextNew("Text_LevelShow_Text", (string)null);
			bottomText = StringUtils.Format(bottomText, new string[1] { roleDataById.GetLevelData().GetLevel().ToString() });
		}
		RoleSkinData roleSkinDataByRoleId = RoleSkinModel.Instance.GetRoleSkinDataByRoleId(id);
		RoleInfo value2;
		int num;
		if (roleSkinDataByRoleId == null)
		{
			value2 = roleConfig.Value;
			num = value2.SkinId;
		}
		else
		{
			num = roleSkinDataByRoleId.GetItemId();
		}
		int skinId = num;
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid
		{
			Data = data,
			ItemConfigId = id,
			SkinId = skinId,
			BottomText = bottomText
		};
		value2 = roleConfig.Value;
		characterMediumItemGrid.ElementId = value2.ElementId;
		characterMediumItemGrid.IsShowLock = !flag && !flag2;
		characterMediumItemGrid.IsDisable = !flag;
		characterMediumItemGrid.IsRoleDevelopTagMark = flag2;
		characterMediumItemGrid.IsInTeam = value;
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		SetUseFixedAsync(bUseFixedAsync: true);
		Apply(parameters);
		SetSelected(isSelected);
	}

	public override object GetKey(RoleDevelopData data, int gridIndex)
	{
		return data.GetId();
	}
}
