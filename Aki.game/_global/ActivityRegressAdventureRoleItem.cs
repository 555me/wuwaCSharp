using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class ActivityRegressAdventureRoleItem : GridProxyAbstract<int>
{
	private int RoleId;

	public Action<int, UUIExtendToggle>? OnClickToggleCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(data);
		if (roleConfig.HasValue)
		{
			RoleId = data;
			RoleInfo value = roleConfig.Value;
			SetTextureShowUntilLoaded(value.RoleHeadIcon, GetTexture(1));
		}
	}

	public void SelectToggle()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, true, false, false);
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		OnClickToggleCallBack?.Invoke(RoleId, GetExtendToggle(0));
	}
}
