using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class BabelTowerSettlementRoleItem : GridProxyAbstract<int>
{
	private class EComponent
	{
		public const int IconTexture = 0;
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

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(data).Value;
		int num = RoleModel.Instance.GetRoleDataById(data)?.GetRoleSkinId() ?? value.SkinId;
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(num);
		UUITexture texture = GetTexture(0);
		if (roleSkinConfig.HasValue)
		{
			RoleSkin valueOrDefault = roleSkinConfig.GetValueOrDefault();
			SetTextureByPath(valueOrDefault.Card, texture);
		}
		else
		{
			SetRoleSkinIcon(value.Card, texture, num);
		}
	}
}
