using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeShopAttrItem : UiPanelBase
{
	private class ERoguelikeShopAttrItemDefine
	{
		public const int TxtAttrDesc = 0;

		public const int UnlockItem = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Update(AffixEntry data)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueAffixConfig = RoguelikeConfig.Instance.GetRogueAffixConfig(data.Id.Value);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		RogueAffix value = rogueAffixConfig.Value;
		instance.SetLocalTextNew(text, value.AffixDesc);
		GetItem(1).SetUIActive(data.IsUnlock.Value);
	}
}
