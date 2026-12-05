using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseInBattleInfoItem : GridProxyAbstract<ITowerDefensePhantomSkillItemInBattleData>
{
	private class EItemComponent
	{
		public const int TitlePnl = 0;

		public const int BgTex = 1;

		public const int TitleTxt = 2;

		public const int StateIconSprite = 3;

		public const int LockStateSprite = 4;

		public const int DescTxt = 5;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ITowerDefensePhantomSkillItemInBattleData data, bool isSelected, int gridIndex)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		string resourceId = (data.IsCurrent ? "T_LordGymTitleBgB" : "T_LordGymTitleBgA");
		string path = UiResourceConfig.Instance?.GetResourcePath(resourceId) ?? "";
		TrySetTextureByPath(path, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.Skill);
		UUIText text = GetText(2);
		bool flag = !data.IsUnlock;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
		((UUIItem)GetSprite(3)).SetUIActive(data.IsUnlock);
		((UUIItem)GetSprite(4)).SetUIActive(!data.IsUnlock);
		UUIText text2 = GetText(5);
		LguiUtil.Instance.SetLocalTextNew(text2, data.Description, data.DescriptionArgs);
	}
}
