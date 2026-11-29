using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchDungeonSettleRewardItem : GridProxyAbstract<FloroRanchSubInsSettleReward>
{
	private class EComponent
	{
		public const int Button = 0;

		public const int QualitySprite = 1;

		public const int Texture = 2;

		public const int ItemToyRaceType = 3;

		public const int TextureToyRaceIcon = 4;

		public const int ItemPhantomIcon = 5;
	}

	private FloroRanchSubInsSettleReward? Data;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	public override void Refresh(FloroRanchSubInsSettleReward data, bool isSelected, int gridIndex)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		Data = data;
		if ((int)data.Type == 1)
		{
			RefreshCard(data.Id);
		}
		else if ((int)data.Type == 2)
		{
			RefreshToy(data.Id);
		}
		else
		{
			RefreshSkill(data.Id);
		}
	}

	private void RefreshCard(int id)
	{
		FloroRanchCardData floroRanchCardData = FloroRanchModel.Instance.GetFloroRanchCardData(id);
		FloroRanchRarityData cardQualityData = floroRanchCardData.GetCardQualityData();
		SetTextureShowUntilLoaded(floroRanchCardData.GetIcon(), GetTexture(2));
		string rarityShopItemBg = cardQualityData.GetRarityShopItemBg();
		SetSpriteByPath(rarityShopItemBg, GetSprite(1), setSize: true);
		((UUIItem)GetSprite(1)).SetUIActive(true);
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(true);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(floroRanchCardData.IsSpecialPhantom);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void RefreshToy(int id)
	{
		FloroRanchToyData floroRanchToyData = FloroRanchModel.Instance.GetFloroRanchToyData(id);
		FloroRanchRarityData toyQualityData = floroRanchToyData.GetToyQualityData();
		SetTextureShowUntilLoaded(floroRanchToyData.GetIcon(), GetTexture(2));
		string rarityShopItemBg = toyQualityData.GetRarityShopItemBg();
		SetSpriteByPath(rarityShopItemBg, GetSprite(1), setSize: true);
		((UUIItem)GetSprite(1)).SetUIActive(true);
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(true);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		FloroRanchRaceData toyRaceData = floroRanchToyData.GetToyRaceData();
		if (toyRaceData != null)
		{
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			SetTextureShowUntilLoaded(toyRaceData.SmallIcon, GetTexture(4));
		}
		else
		{
			UUIItem? item3 = GetItem(3);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
		}
	}

	private void RefreshSkill(int id)
	{
		FloroRanchSkillData floroRanchSkillData = FloroRanchModel.Instance.GetFloroRanchSkillData(id);
		SetTextureShowUntilLoaded(floroRanchSkillData.Icon, GetTexture(2));
		((UUIItem)GetSprite(1)).SetUIActive(false);
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(false);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void OnClickButton()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		if (Data != null)
		{
			if ((int)Data.Type == 1)
			{
				FloroRanchCardData floroRanchCardData = FloroRanchModel.Instance.GetFloroRanchCardData(Data.Id);
				UiManager.Instance.OpenView(EUiViewName.FloroRanchCommonTipsView, new FloroRanchCommonTipParam
				{
					TipType = EFloroRanchCommonTipType.Card,
					CardData = floroRanchCardData
				});
			}
			else if ((int)Data.Type == 2)
			{
				FloroRanchToyData floroRanchToyData = FloroRanchModel.Instance.GetFloroRanchToyData(Data.Id);
				UiManager.Instance.OpenView(EUiViewName.FloroRanchCommonTipsView, new FloroRanchCommonTipParam
				{
					TipType = EFloroRanchCommonTipType.Toy,
					ToyData = floroRanchToyData
				});
			}
		}
	}
}
