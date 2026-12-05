using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeRoleSelectAssistRoleItem : GridProxyAbstract<RoverlikeRoleSelectAssistRoleItemData>
{
	private class EComponents
	{
		public const int TexRole = 0;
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

	public override void Refresh(RoverlikeRoleSelectAssistRoleItemData data, bool isSelected, int gridIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Nullable blessRoleConfig = RoverlikeConfig.Instance.GetBlessRoleConfig(data.BlessRoleId);
		UUITexture texture = GetTexture(0);
		if (blessRoleConfig.HasValue)
		{
			RoverRogueBlessRole value = blessRoleConfig.Value;
			if (!string.IsNullOrEmpty(value.RoleIcon) && texture != null)
			{
				value = blessRoleConfig.Value;
				SetTextureByPath(value.RoleIcon, texture);
			}
		}
	}

	public override object GetKey(RoverlikeRoleSelectAssistRoleItemData data, int gridIndex)
	{
		return data.BlessRoleId;
	}
}
