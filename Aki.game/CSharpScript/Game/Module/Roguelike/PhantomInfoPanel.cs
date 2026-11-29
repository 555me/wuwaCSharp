using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class PhantomInfoPanel : UiPanelBase
{
	private class EPhantomInfoPanelCom
	{
		public const int QualityHeadTexture = 0;

		public const int HeadIconTexture = 1;

		public const int PhantomNameText = 2;

		public const int PhantomAttrItemLayout = 3;

		public const int PhantomAttrItem = 4;

		public const int DetailBtn = 5;

		public const int QualityHeadTextureB = 6;
	}

	private RogueGainEntry RogueGainEntry;

	private GenericLayout<PhantomEntryItem, AffixEntry> PhantomEntryItemLayout;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(DetailBtn));
		BtnBindInfo = list2;
	}

	private void DetailBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.RoguePhantomSelectResultView, new RogueSelectResult(RogueGainEntry, null, null));
	}

	protected override void OnStart()
	{
		PhantomEntryItemLayout = new GenericLayout<PhantomEntryItem, AffixEntry>((UUILayoutBase)(object)GetVerticalLayout(3), CreatePhantomEntryItem);
	}

	protected PhantomEntryItem CreatePhantomEntryItem()
	{
		return new PhantomEntryItem();
	}

	public void Update(RogueGainEntry rogueGainEntry)
	{
		RogueGainEntry = rogueGainEntry;
	}

	public void Refresh()
	{
		RefreshPhantom();
		RefreshPhantomEntryItemLayout();
	}

	public UUIItem? GetAttributeItem(int index)
	{
		return PhantomEntryItemLayout?.GetItemByIndex(index);
	}

	private void RefreshPhantom()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		Nullable roguePhantomConfig = RoguelikeConfig.Instance.GetRoguePhantomConfig(RogueGainEntry.ConfigId);
		if (roguePhantomConfig.HasValue)
		{
			UUIText? text = GetText(2);
			RoguePokemon value = roguePhantomConfig.Value;
			text.ShowTextNew(value.PokemonName);
			value = roguePhantomConfig.Value;
			SetTextureByPath(value.PokemonIcon, GetTexture(1));
			RoguelikeConfig instance = RoguelikeConfig.Instance;
			value = roguePhantomConfig.Value;
			Nullable rogueQualityConfigByQualityId = instance.GetRogueQualityConfigByQualityId(value.Quality);
			if (rogueQualityConfigByQualityId.HasValue)
			{
				RogueQualityConfig value2 = rogueQualityConfigByQualityId.Value;
				SetTextureByPath(value2.PhantomBgC, GetTexture(0));
				value2 = rogueQualityConfigByQualityId.Value;
				SetTextureByPath(value2.PhantomBgB, GetTexture(6));
			}
		}
	}

	private void RefreshPhantomEntryItemLayout()
	{
		PhantomEntryItemLayout.RefreshByData(RogueGainEntry.AffixEntryList ?? new List<AffixEntry>());
	}

	public void RefreshPhantomEntryItemRefreshPreview(Dictionary<int, int>? elementDict = null)
	{
		foreach (PhantomEntryItem layoutItem in PhantomEntryItemLayout.GetLayoutItemList())
		{
			layoutItem.RefreshPreview(elementDict);
		}
	}
}
