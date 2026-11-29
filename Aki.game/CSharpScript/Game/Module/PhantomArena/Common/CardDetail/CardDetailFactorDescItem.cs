using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailFactorDescItem : GridProxyAbstract<CardDetailFactorDescItemData>
{
	private static class EDescItemComponents
	{
		public const int DescText = 0;

		public const int BgSprite = 1;
	}

	protected CardDetailFactorDescItemData Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite))
		};
	}

	public override void Refresh(CardDetailFactorDescItemData data, bool isSelected, int gridIndex)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		string text = "";
		PhantomBattleFactor phantomBattleFactorConfig = PhantomArenaConfig.Instance.GetPhantomBattleFactorConfig(data.FactorConfigId);
		int entryId = phantomBattleFactorConfig.EntryId;
		if (entryId > 0)
		{
			PhantomBattleEntry phantomBattleEntryConfig = PhantomArenaConfig.Instance.GetPhantomBattleEntryConfig(entryId);
			text = ConfigMultiTextLang.GetLocalTextNew(phantomBattleEntryConfig.Name, (string)null) + text;
		}
		string text2 = (data.IsActive ? phantomBattleFactorConfig.Description : phantomBattleFactorConfig.DeActiveDescription);
		string[] array = (data.IsActive ? phantomBattleFactorConfig.DescriptionParams() : phantomBattleFactorConfig.DeActiveDescriptionParams());
		string text3 = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(text2, (string)null), (string[])array.Clone());
		text += text3;
		UUIText? text4 = GetText(0);
		text4.SetText(text, true);
		((UUIItem)text4).SetAlpha(data.IsActive ? 1f : 0.5f);
		((UUIItem)GetSprite(1)).SetUIActive(!data.IsActive);
	}
}
