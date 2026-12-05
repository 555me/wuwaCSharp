using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectOverviewFormationItem : UiPanelBase
{
	private enum EComponentType
	{
		RoleIconTexture
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void Refresh(int roleId, bool isSmallIcon = false)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ((roleId != 0) ? RoleConfig.Instance.GetRoleConfig(roleId) : ((Nullable)null));
		if (!val.HasValue)
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		UUITexture iconTexture = GetTexture(0);
		((UUIItem)iconTexture).SetUIActive(false);
		RoleInfo value;
		string text;
		if (!isSmallIcon)
		{
			value = val.Value;
			text = value.RoleHeadIconCircle;
		}
		else
		{
			value = val.Value;
			text = value.Card;
		}
		string path = text;
		SetRoleIcon(path, iconTexture, roleId, null, (bool _) =>
		{
			((UUIItem)iconTexture).SetUIActive(true);
		});
	}
}
