using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolBagRoleItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int TexHead = 0;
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

	public override void Refresh(int roleId, bool isSelected, int gridIndex)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable role = SolarSchoolConfig.Instance.GetRole(roleId);
		if (role.HasValue)
		{
			SolarSchoolRole value = role.Value;
			SetTextureByPath(value.HeadIcon, GetTexture(0));
		}
	}

	public override object GetKey(int roleId, int displayIndex)
	{
		return roleId;
	}
}
