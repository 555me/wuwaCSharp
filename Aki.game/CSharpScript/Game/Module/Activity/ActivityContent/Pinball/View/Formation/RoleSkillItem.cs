using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Formation;

public class RoleSkillItem : GridProxyAbstract<IRoleSkillItemData>
{
	private enum ERoleSkillItem
	{
		TitleText,
		DesText,
		LeaderItem
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IRoleSkillItemData data, bool isSelected, int gridIndex)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballSkillDisplayConfigById = PinballConfig.Instance.GetPinballSkillDisplayConfigById(data.ConfigId);
		if (pinballSkillDisplayConfigById.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			PinballSkillDisplayConfig value = pinballSkillDisplayConfigById.Value;
			instance.SetLocalTextNew(text, value.Name);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(1);
			value = pinballSkillDisplayConfigById.Value;
			string desc = value.Desc;
			value = pinballSkillDisplayConfigById.Value;
			instance2.SetLocalTextNew(text2, desc, value.ValueList());
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}
}
