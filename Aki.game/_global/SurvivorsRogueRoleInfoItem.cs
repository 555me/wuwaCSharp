using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SurvivorsRogueRoleInfoItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
	}

	public void Refresh(int roleId, int lv)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsRole = SurvivorsRogueConfig.Instance.GetSurvivorsRole(roleId);
		if (survivorsRole.HasValue)
		{
			RoleModel instance = RoleModel.Instance;
			SurvivorsRole value = survivorsRole.Value;
			RoleDataBase roleDataById = instance.GetRoleDataById(value.TrialRoleId);
			Nullable val = roleDataById?.GetRoleConfig();
			if (val.HasValue)
			{
				RoleInfo value2 = val.Value;
				SetTextureShowUntilLoaded(value2.FormationRoleCard, GetTexture(0));
				GetText(1).SetText(roleDataById.GetName(), true);
				LguiUtil.Instance.SetLocalTextNew(GetText(2), "SurvivorsCombat_Lv", new _003C_003Ez__ReadOnlySingleElementList<object>(lv));
				((UUIItem)GetText(2)).SetUIActive(true);
			}
		}
	}
}
