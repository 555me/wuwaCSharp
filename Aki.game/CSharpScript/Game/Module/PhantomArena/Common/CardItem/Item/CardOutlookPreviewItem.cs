using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;

public class CardOutlookPreviewItem : CommonBaseCardItem<int>
{
	protected override void OnRegisterCardComponent()
	{
		ComponentsRegisterInfoByItem = new List<TCardComponentsRegisterInfoByItem>
		{
			new TCardComponentsRegisterInfoByItem(ECardItemComponent.CommonBaseCardComponent, GetRootItem())
		};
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
		bool flag = !PhantomArenaModel.Instance.CheckCardSpineConfigValid(cardId);
		Dictionary<int, int> dictionary = phantomBattleCardConfig.InitAttack();
		CommonBaseCardComponentData data = new CommonBaseCardComponentData
		{
			CardId = cardId,
			Cost = phantomBattleCardConfig.Cost,
			Attack = (dictionary.ContainsKey(0) ? dictionary[0] : 0),
			Life = (dictionary.ContainsKey(1) ? dictionary[1] : 0),
			Element = phantomBattleCardConfig.Element,
			CardFaceTexturePath = phantomBattleCardConfig.CardFaceTexture,
			ShowCardFaceTexture = flag,
			OutlookUnlocked = true,
			CanToggleExecuteChange = () => false
		};
		GetComponent<CommonBaseCardComponent>(ECardItemComponent.CommonBaseCardComponent)?.Refresh(data);
		CardSpineComponentData data2 = new CardSpineComponentData
		{
			CardSpineData = PhantomArenaModel.Instance.CreateCardSpineData(cardId),
			ShowSpine = !flag
		};
		GetComponent<CardSpineComponent>(ECardItemComponent.CardSpineComponent)?.Refresh(data2);
	}
}
