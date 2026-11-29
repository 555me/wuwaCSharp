using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Weapon;

public class PinballWeaponEquipTitleItem : SyncGridProxyAbstract<IPinballWeaponEquipTitleItemData>
{
	private enum EComponent
	{
		BgSprite,
		TypeIconSprite,
		NameText,
		StateIconSprite
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IPinballWeaponEquipTitleItemData data)
	{
		UUIText text = GetText(2);
		TableTextArgNew descTextData = data.DescTextData;
		LguiUtil.Instance.SetLocalTextNew(text, descTextData.TextKey ?? "", descTextData.Params);
		SetSpriteByPath(data.TypeIconPath, GetSprite(1), setSize: false);
	}
}
