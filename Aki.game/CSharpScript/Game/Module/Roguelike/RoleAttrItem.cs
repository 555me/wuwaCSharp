using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoleAttrItem : GridProxyAbstract<AffixEntry>
{
	private class ERoleAttrItemCom
	{
		public const int DescText = 0;
	}

	public AffixEntry AffixEntry { get; set; }

	public override void Refresh(AffixEntry data, bool isSelected, int gridIndex)
	{
		Update(data);
	}

	public void Update(AffixEntry affixEntry)
	{
		AffixEntry = affixEntry;
		RefreshPanel();
	}

	public void SetSecondColor()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(true, ref val);
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void RefreshPanel()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueCharacterBuffConfig = RoguelikeConfig.Instance.GetRogueCharacterBuffConfig(AffixEntry.Id.Value);
		if (rogueCharacterBuffConfig.HasValue)
		{
			RogueCharacterBuff value;
			if (RoguelikeModel.Instance?.GetDescModel() == EDescModel.SIMPLE)
			{
				UUIText? text = GetText(0);
				value = rogueCharacterBuffConfig.Value;
				text.ShowTextNew(value.AffixDescSimple);
				return;
			}
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text2 = GetText(0);
			value = rogueCharacterBuffConfig.Value;
			string affixDesc = value.AffixDesc;
			value = rogueCharacterBuffConfig.Value;
			instance.SetLocalTextNew(text2, affixDesc, value.AffixDescParam());
		}
	}
}
