using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class EquipRoleAttribute : UiPanelBase
{
	private enum EUnderRoleAttribute
	{
		RoleTexture,
		RoleText
	}

	public EquipRoleAttribute(UUIItem actor)
	{
		CreateThenShowByActor(((UActorComponent)actor).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	public void Update(PhantomBattleData data)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (!PhantomBattleController.Instance.CheckIsEquip(data.GetUniqueId()))
		{
			return;
		}
		int? equipRole = PhantomBattleController.Instance.GetEquipRole(data.GetUniqueId());
		RoleSkinData roleSkinData = RoleSkinModel.Instance?.GetRoleSkinDataByRoleId(equipRole.Value);
		if (roleSkinData == null)
		{
			return;
		}
		RoleSkin roleSkinConfig = roleSkinData.GetRoleSkinConfig();
		string tag = "RoleIcon1";
		string roleSkinConfigParam = ComponentConfig.Instance.GetRoleSkinConfigParam(tag);
		string path = default;
		if (roleSkinConfigParam != null && roleSkinConfigParam != "" && roleSkinConfig.TryGetMember(roleSkinConfigParam, ref path))
		{
			SetTextureByPath(path, GetTexture(0));
		}
		string item = RoleConfig.Instance.GetRoleName(roleSkinConfig.Name);
		IReadOnlyList<MainRoleConfig> allMainRoleConfig = RoleConfig.Instance.GetAllMainRoleConfig();
		bool flag = false;
		int count = allMainRoleConfig.Count;
		for (int i = 0; i < count; i++)
		{
			MainRoleConfig val = allMainRoleConfig[i];
			if (val.Id == equipRole)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			item = FunctionModel.Instance.GetPlayerName();
		}
		LguiUtil.Instance.SetLocalText(GetText(1), "VisionEquipping", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
	}
}
