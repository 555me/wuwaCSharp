using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.FloroRanch;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FloroRanchIncomeItem : GridProxyAbstract<IFloroRanchDetailData>
{
	private class EComponentDefine
	{
		public const int RankNum = 0;

		public const int QualitySprite = 1;

		public const int IconTexture = 2;

		public const int LockItem = 3;

		public const int Name = 4;

		public const int IncomeItem = 5;

		public const int CoinIconTexture = 6;

		public const int IncomeCoinNum = 7;

		public const int StateItem = 8;

		public const int Toggle = 9;
	}

	private FloroRanchEntityBase EntityData;

	private Action<int, FloroRanchEntityBase> CallBack;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action<EToggleState>(OnClickCallBack));
		BtnBindInfo = list2;
	}

	public override void Refresh(IFloroRanchDetailData data, bool isSelected, int gridIndex)
	{
		EntityData = data.EntityData;
		RefreshView(data.Rank);
	}

	private void RefreshView(int rank)
	{
		GetText(0).SetText(rank.ToString(), true);
		FloroRanchEntityDataComponent floroRanchEntityDataComponent = EntityData.CheckGetComponent<FloroRanchEntityDataComponent>();
		EFloroRanchEntityType entityType = floroRanchEntityDataComponent.EntityType;
		string coinText = FloroRanchModel.Instance.GetCoinText(floroRanchEntityDataComponent.Income);
		FloroRanchCurrencyConfigData floroRanchCurrencyConfig = FloroRanchModel.Instance.GetFloroRanchCurrencyConfig(ECurrencyType.Coin);
		SetTextureByPath(floroRanchCurrencyConfig.GetSmallIcon(), GetTexture(6));
		GetText(7).SetText(coinText, true);
		GetItem(3).SetUIActive(!floroRanchEntityDataComponent.IsValid);
		bool flag = floroRanchEntityDataComponent.Point != -1;
		GetItem(5).SetUIActive(flag);
		GetItem(8).SetUIActive(!flag);
		switch (entityType)
		{
		case EFloroRanchEntityType.Card:
			RefreshCard();
			break;
		case EFloroRanchEntityType.Terrain:
			RefreshTerrain();
			break;
		case EFloroRanchEntityType.Toy:
			RefreshToy();
			break;
		}
	}

	private void RefreshCard()
	{
		FloroRanchCardData? cardData = EntityData.CheckGetComponent<FloroRanchCardDataComponent>().CardData;
		FloroRanchRarityData cardQualityData = cardData.GetCardQualityData();
		SetSpriteByPath(cardQualityData.GetRaritySmallBg(), GetSprite(1), setSize: true);
		((UUIItem)GetSprite(1)).SetUIActive(true);
		string icon = cardData.GetIcon();
		SetTextureByPath(icon, GetTexture(2));
		string name = cardData.GetName();
		GetText(4).ShowTextNew(name);
	}

	private void RefreshTerrain()
	{
		FloroRanchTerrainData terrainData = EntityData.CheckGetComponent<FloroRanchTerrainDataComponent>().TerrainData;
		((UUIItem)GetSprite(1)).SetUIActive(false);
		SetTextureByPath(terrainData.Icon, GetTexture(2));
		GetText(4).SetText(terrainData.Name, true);
	}

	private void RefreshToy()
	{
		FloroRanchToyData? toyData = EntityData.CheckGetComponent<FloroRanchToyDataComponent>().ToyData;
		FloroRanchRarityData toyQualityData = toyData.GetToyQualityData();
		SetSpriteByPath(toyQualityData.GetRaritySmallBg(), GetSprite(1), setSize: true);
		((UUIItem)GetSprite(1)).SetUIActive(true);
		string icon = toyData.GetIcon();
		SetTextureByPath(icon, GetTexture(2));
		string name = toyData.GetName();
		GetText(4).ShowTextNew(name);
	}

	public void BindClickCallBack(Action<int, FloroRanchEntityBase> callBack)
	{
		CallBack = callBack;
	}

	private void OnClickCallBack(EToggleState toggleState)
	{
		CallBack?.Invoke(GridIndex, EntityData);
	}

	public void SetSelectState(bool isSelect)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(9);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelect ? 1 : 0), false, false, false);
		}
	}
}
