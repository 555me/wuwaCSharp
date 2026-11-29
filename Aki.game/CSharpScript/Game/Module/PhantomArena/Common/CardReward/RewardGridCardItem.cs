using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardReward;

public class RewardGridCardItem : CommonGridCardItem<CollectGridCardData>
{
	protected CollectGridCardData Data;

	public bool IsNewPhantomArenaActivity;

	protected override void OnRegisterCardComponent()
	{
		if (IsNewPhantomArenaActivity)
		{
			ComponentsRegisterInfoByItem = new List<TCardComponentsRegisterInfoByItem>
			{
				new TCardComponentsRegisterInfoByItem(ECardItemComponent.NewCommonBaseCardComponent, GetRootItem())
			};
		}
		else
		{
			ComponentsRegisterInfoByItem = new List<TCardComponentsRegisterInfoByItem>
			{
				new TCardComponentsRegisterInfoByItem(ECardItemComponent.CommonBaseCardComponent, GetRootItem())
			};
		}
		ComponentsRegisterInfoByResourceId = new List<TCardComponentsRegisterInfoByResourceId>
		{
			new TCardComponentsRegisterInfoByResourceId(ECardItemComponent.CardSpineComponent, "UiItem_SoundRemnantItem512Spine", GetSpineRootItem())
		};
	}

	public override void Refresh(CollectGridCardData data)
	{
		Refresh(data, isSelected: false, 0);
	}

	public override void Refresh(CollectGridCardData data, bool isSelected, int gridIndex)
	{
		Data = data;
		CommonBaseCardComponentData data2 = new CommonBaseCardComponentData
		{
			CardId = data.CardId,
			Attack = data.Attack,
			Life = data.Life,
			Element = data.Element,
			CardFaceTexturePath = data.CardFaceTexturePath,
			ShowCardFaceTexture = (data.CardFaceType == ECardFaceType.Texture),
			Cost = data.Cost,
			OnPointerUp = OnPointerUp,
			CanToggleExecuteChange = CanToggleChange,
			OutlookUnlocked = data.OutlookUnlocked
		};
		if (IsNewPhantomArenaActivity)
		{
			GetComponent<NewCommonBaseCardComponent>(ECardItemComponent.NewCommonBaseCardComponent)?.Refresh(data2);
		}
		else
		{
			GetComponent<CommonBaseCardComponent>(ECardItemComponent.CommonBaseCardComponent)?.Refresh(data2);
		}
		CardSpineComponentData data3 = new CardSpineComponentData
		{
			CardSpineData = data.CardSpineData,
			ShowSpine = (data.CardFaceType == ECardFaceType.Spine)
		};
		GetComponent<CardSpineComponent>(ECardItemComponent.CardSpineComponent)?.Refresh(data3);
	}

	private void OnPointerUp()
	{
		PhantomArenaController.Instance.OpenDeckBuilderCardInfoViewWithoutOutlookTab(Data.CardId);
	}

	private bool CanToggleChange()
	{
		return false;
	}

	public new object GetKey(CollectGridCardData data, int gridIndex)
	{
		return data.CardId;
	}
}
