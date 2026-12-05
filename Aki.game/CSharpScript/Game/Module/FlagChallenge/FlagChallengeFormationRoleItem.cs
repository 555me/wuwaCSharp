using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeFormationRoleItem : GridProxyAbstract<IFlagChallengeFormationRoleItemData>
{
	private IFlagChallengeFormationRoleItemData? Data;

	private Action<int>? ClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickButton)) };
	}

	public override void Refresh(IFlagChallengeFormationRoleItemData data, bool isSelected, int gridIndex)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RoleDataBase roleData = data.RoleData;
		UUITexture roleIconTex = GetTexture(2);
		((UUIItem)roleIconTex).SetUIActive(false);
		if (roleData != null)
		{
			RoleInfo roleConfig = roleData.GetRoleConfig();
			SetRoleIcon(roleConfig.RoleHeadIconCircle, roleIconTex, roleData.GetRoleId(), null, (bool _) =>
			{
				((UUIItem)roleIconTex).SetUIActive(true);
			});
		}
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	private void OnClickButton()
	{
		if (Data != null && Data.RoleData != null)
		{
			ClickCallback?.Invoke(Data.RoleData.GetDataId());
		}
	}
}
