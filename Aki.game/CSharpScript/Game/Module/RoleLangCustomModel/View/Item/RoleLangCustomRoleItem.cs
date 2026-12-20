using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleLangCustomModel.View.Item;

public class RoleLangCustomRoleItem : GridProxyAbstract<RoleInstance>
{
	private enum EDefine
	{
		TexRole,
		TexElementIcon,
		TxtLanguage,
		TxtCVName,
		Toggle,
		TexRoleShadow,
		PanelInTeam
	}

	protected int RoleId;

	protected RoleInstance RoleData;

	public Func<int, bool>? OnToggleSelectedCheck;

	public Action<int>? OnToggleStateChangedCallback;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetExtendToggle(4).OnStateChange.Add((Action<EToggleState>)OnToggleStateChanged);
	}

	public override void Refresh(RoleInstance roleData, bool isSelected, int gridIndex)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		int roleId = roleData.GetRoleId();
		RoleData = roleData;
		RoleId = roleId;
		int roleSkinId = roleData.GetRoleSkinId();
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems(onlyMyRole: true);
		bool uIActive = false;
		foreach (SceneTeamItem item2 in teamNormalRoleItems)
		{
			if (item2.GetConfigId == roleId)
			{
				uIActive = true;
				break;
			}
		}
		GetItem(6).SetUIActive(uIActive);
		SetRoleSkinIcon("", GetTexture(0), roleSkinId);
		SetRoleSkinIcon("", GetTexture(5), roleSkinId);
		ElementInfo value = roleData.GetElementInfo().Value;
		int id = value.Id;
		SetElementIcon("", GetTexture(1), id);
		value = ElementInfoConfig.Instance.GetElementInfo(id).Value;
		FColor color = FColor.FromHex(value.ElementColor);
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetColor(color);
		}
		int roleLangType = RoleLangCustomModel.Instance.GetRoleLangType(roleId);
		Nullable roleLangCustomConfigById = MenuBaseConfig.Instance.GetRoleLangCustomConfigById(roleLangType);
		UUIText? text = GetText(2);
		RoleVoiceLanguage value2 = roleLangCustomConfigById.Value;
		text.ShowTextNew(value2.Text);
		Nullable favorRoleInfoConfig = RoleFavorConfig.Instance.GetFavorRoleInfoConfig(roleId);
		if (favorRoleInfoConfig.HasValue)
		{
			string item = "";
			FavorRoleInfo value3;
			switch (roleLangType)
			{
			case 0:
			{
				PublicUtil instance4 = PublicUtil.Instance;
				value3 = favorRoleInfoConfig.Value;
				item = instance4.GetConfigTextByKey(value3.CVNameCn);
				break;
			}
			case 1:
			{
				PublicUtil instance3 = PublicUtil.Instance;
				value3 = favorRoleInfoConfig.Value;
				item = instance3.GetConfigTextByKey(value3.CVNameEn);
				break;
			}
			case 2:
			{
				PublicUtil instance2 = PublicUtil.Instance;
				value3 = favorRoleInfoConfig.Value;
				item = instance2.GetConfigTextByKey(value3.CVNameJp);
				break;
			}
			case 3:
			{
				PublicUtil instance = PublicUtil.Instance;
				value3 = favorRoleInfoConfig.Value;
				item = instance.GetConfigTextByKey(value3.CVNameKo);
				break;
			}
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "Role_VoiceDIY_CV", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
			if (OnToggleSelectedCheck != null)
			{
				SetSelected(OnToggleSelectedCheck(roleId));
			}
		}
	}

	public void RefreshByData()
	{
		Refresh(RoleData, isSelected: true, 0);
	}

	public void SetSelected(bool isSelected, bool fireEvent = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(4).SetToggleState((EToggleState)(isSelected ? 1 : 0), fireEvent, false, false);
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		if (OnToggleStateChangedCallback != null)
		{
			OnToggleStateChangedCallback(RoleId);
		}
	}
}
