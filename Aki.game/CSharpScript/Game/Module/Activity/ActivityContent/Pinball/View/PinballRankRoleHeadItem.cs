using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View;

public class PinballRankRoleHeadItem : GridProxyAbstract<PinballRankRoleHeadData>
{
	private enum EComponents
	{
		TexRoleIcon,
		TxtLv
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(PinballRankRoleHeadData data, bool isSelected, int gridIndex)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(data.RoleId);
		if (pinballRoleConfigById.HasValue)
		{
			PinballRoleConfig value = pinballRoleConfigById.Value;
			SetTextureByPath(value.MiddleIcon, GetTexture(0));
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText($"{data.Level}", true);
		}
	}
}
