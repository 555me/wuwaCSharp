using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class DangoScrollItem : GridProxyAbstract<int>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem))
		};
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		RefreshTexture(data);
		RefreshGetItem(data);
	}

	private void RefreshTexture(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		AbyssLittleRole value = DangoAbyssModel.Instance.GetDangoAbyssRoleData(id).GetConfig().Value;
		string icon = value.Icon;
		SetTextureByPath(icon, GetTexture(0));
	}

	private void RefreshGetItem(int id)
	{
		AbyssDangoRoleData dangoAbyssRoleData = DangoAbyssModel.Instance.GetDangoAbyssRoleData(id);
		if (dangoAbyssRoleData != null)
		{
			GetItem(1).SetUIActive(!dangoAbyssRoleData.GetIfLock());
		}
		else
		{
			GetItem(1).SetUIActive(false);
		}
	}
}
