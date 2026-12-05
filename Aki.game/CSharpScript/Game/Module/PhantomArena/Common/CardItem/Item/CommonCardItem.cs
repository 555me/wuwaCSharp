using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;

public class CommonCardItem : CommonBaseCardItem<int>
{
	protected override void OnRegisterCardComponent()
	{
		if (PhantomArenaBattleModel.Instance.IsOldBvb)
		{
			ComponentsRegisterInfoByItem = new List<TCardComponentsRegisterInfoByItem>
			{
				new TCardComponentsRegisterInfoByItem(ECardItemComponent.CommonBaseCardComponent, GetRootItem())
			};
		}
		else
		{
			ComponentsRegisterInfoByItem = new List<TCardComponentsRegisterInfoByItem>
			{
				new TCardComponentsRegisterInfoByItem(ECardItemComponent.NewCommonBaseCardComponent, GetRootItem())
			};
		}
		ComponentsRegisterInfoByResourceId = new List<TCardComponentsRegisterInfoByResourceId>
		{
			new TCardComponentsRegisterInfoByResourceId(ECardItemComponent.CardSpineComponent, "UiItem_SoundRemnantItem512Spine", GetSpineRootItem())
		};
	}

	public override void Refresh(int cardId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardId);
		Dictionary<int, int> dictionary = phantomBattleCardConfig.InitAttack();
		CardSpineData cardSpineData = PhantomArenaModel.Instance.CreateCardSpineData(cardId);
		ECardFaceType cardFaceType = PhantomArenaModel.Instance.GetCardFaceType(cardId);
		CommonBaseCardComponentData data = new CommonBaseCardComponentData
		{
			CardId = cardId,
			Cost = phantomBattleCardConfig.Cost,
			Attack = (dictionary.ContainsKey(0) ? dictionary[0] : 0),
			Life = (dictionary.ContainsKey(1) ? dictionary[1] : 0),
			Element = phantomBattleCardConfig.Element,
			CardFaceTexturePath = phantomBattleCardConfig.CardFaceTexture,
			ShowCardFaceTexture = (cardFaceType == ECardFaceType.Texture),
			OutlookUnlocked = PhantomArenaModel.Instance.IsCardOutlookUnlock(cardId)
		};
		GetCommonBaseCardComponent()?.Refresh(data);
		CardSpineComponentData data2 = new CardSpineComponentData
		{
			CardSpineData = cardSpineData,
			ShowSpine = (cardFaceType == ECardFaceType.Spine)
		};
		GetComponent<CardSpineComponent>(ECardItemComponent.CardSpineComponent)?.Refresh(data2);
	}

	private ICommonBaseCardComponent GetCommonBaseCardComponent()
	{
		if (PhantomArenaBattleModel.Instance.IsOldBvb)
		{
			return GetComponent<CommonBaseCardComponent>(ECardItemComponent.CommonBaseCardComponent);
		}
		return GetComponent<NewCommonBaseCardComponent>(ECardItemComponent.NewCommonBaseCardComponent);
	}
}
