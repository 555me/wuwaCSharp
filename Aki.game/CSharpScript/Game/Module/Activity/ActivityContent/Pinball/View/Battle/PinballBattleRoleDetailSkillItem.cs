using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Battle;

public class PinballBattleRoleDetailSkillItem : GridProxyAbstract<int>
{
	private enum EPinballBattleRoleDetailSkillItemComp
	{
		NameText,
		DescriptionText,
		SpriteIcon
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
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(int data)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballSkillDisplayConfigById = PinballConfig.Instance.GetPinballSkillDisplayConfigById(data);
		if (!pinballSkillDisplayConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)327, (ELogAuthor)88, "技能配置不存在", new ReadOnlySpan<(string, object)>(("skillId", (object)data)));
			return;
		}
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
	}
}
