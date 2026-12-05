using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.KuroSimpleCombat.PB;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Battle;

public class PinballBattleRoleDetailBuffItem : GridProxyAbstract<BuffView>
{
	private enum EPinballBattleRoleDetailBuffItemComp
	{
		TextTitle,
		TextDescription,
		SpriteIcon,
		TextCount
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(BuffView data, bool isSelected, int gridIndex)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballBuffConfigById = PinballConfig.Instance.GetPinballBuffConfigById(data.BuffId);
		if (!pinballBuffConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)327, (ELogAuthor)88, "Buff配置不存在", new ReadOnlySpan<(string, object)>(("buffId", (object)data.BuffId)));
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		PinballBuffConfig value = pinballBuffConfigById.Value;
		instance.SetLocalTextNew(text, value.BuffName);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(1);
		value = pinballBuffConfigById.Value;
		string buffDesc = value.BuffDesc;
		value = pinballBuffConfigById.Value;
		instance2.SetLocalTextNew(text2, buffDesc, value.BuffParam());
		if (data.BuffType == EPinballBuffType.Special)
		{
			value = pinballBuffConfigById.Value;
			TrySetSpriteByPath(value.BuffIcon, GetSprite(2), setSize: false);
		}
		else
		{
			PinballBattleSubModel obj = KuroSimpleCombatController.Instance.CurSubModel as PinballBattleSubModel;
			string value2 = "";
			if (obj != null)
			{
				ref Nullable worldConfigCache = ref obj.WorldConfigCache;
				if (worldConfigCache.HasValue)
				{
					PinballWorldConfig valueOrDefault = worldConfigCache.GetValueOrDefault();
					valueOrDefault.CommonBuffIconMap().TryGetValue((int)data.BuffType, out value2);
				}
			}
			TrySetSpriteByPath(value2, GetSprite(2), setSize: false);
		}
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			text3.SetText($"x{data.BuffCount}", true);
		}
	}
}
