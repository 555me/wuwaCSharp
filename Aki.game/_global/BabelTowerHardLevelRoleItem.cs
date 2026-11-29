using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class BabelTowerHardLevelRoleItem : GridProxyAbstract<int>
{
	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataBase = RoleModel.Instance?.GetRoleDataById(data);
		if (roleDataBase != null)
		{
			RoleInfo roleConfig = roleDataBase.GetRoleConfig();
			SetRoleSkinIcon(roleConfig.Card, GetTexture(2), roleDataBase.GetRoleSkinId());
		}
	}
}
