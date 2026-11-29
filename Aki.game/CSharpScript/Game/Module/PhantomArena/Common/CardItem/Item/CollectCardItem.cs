using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;

internal class CollectCardItem : CommonBaseCardItem<CollectGridCardData>
{
	private CollectGridCardData Data;

	public Action<int> CallbackOnClick;

	public bool IsNewPhantomArenaActivity;

	protected override void OnRegisterCardComponent()
	{
		string resourceId = (IsNewPhantomArenaActivity ? "UiItem_CardLock256New" : "UiItem_CardLockSmall");
		if (IsNewPhantomArenaActivity)
		{
			ComponentsRegisterInfoByItem = new List<TCardComponentsRegisterInfoByItem>
			{
				new TCardComponentsRegisterInfoByItem(ECardItemComponent.NewCommonBaseCardComponent, GetCardRootItem())
			};
		}
		else
		{
			ComponentsRegisterInfoByItem = new List<TCardComponentsRegisterInfoByItem>
			{
				new TCardComponentsRegisterInfoByItem(ECardItemComponent.CommonBaseCardComponent, GetCardRootItem())
			};
		}
		ComponentsRegisterInfoByResourceId = new List<TCardComponentsRegisterInfoByResourceId>
		{
			new TCardComponentsRegisterInfoByResourceId(ECardItemComponent.CardLockComponent, resourceId, GetContentRootItem()),
			new TCardComponentsRegisterInfoByResourceId(ECardItemComponent.CardSpineComponent, "UiItem_SoundRemnantItemSpine", GetSpineRootItem())
		};
	}

	protected override void OnStart()
	{
		if (OpenParam is CollectGridCardData data)
		{
			Refresh(data);
		}
	}

	public override void Refresh(CollectGridCardData data)
	{
		Data = data;
		ICommonBaseCardComponent commonBaseCardComponent;
		if (!IsNewPhantomArenaActivity)
		{
			ICommonBaseCardComponent component = GetComponent<CommonBaseCardComponent>(ECardItemComponent.CommonBaseCardComponent);
			commonBaseCardComponent = component;
		}
		else
		{
			ICommonBaseCardComponent component = GetComponent<NewCommonBaseCardComponent>(ECardItemComponent.NewCommonBaseCardComponent);
			commonBaseCardComponent = component;
		}
		ICommonBaseCardComponent commonBaseCardComponent2 = commonBaseCardComponent;
		if (commonBaseCardComponent2 != null)
		{
			CommonBaseCardComponentData data2 = new CommonBaseCardComponentData
			{
				CardId = data.CardId,
				Attack = data.Attack,
				Life = data.Life,
				Element = data.Element,
				Cost = data.Cost,
				CanToggleExecuteChange = CanToggleChange,
				OnPointerUp = OnClickCard,
				OutlookUnlocked = PhantomArenaModel.Instance.IsCardOutlookUnlock(data.CardId),
				CardFaceTexturePath = data.CardFaceTexturePath,
				ShowCardFaceTexture = (data.CardFaceType == ECardFaceType.Texture)
			};
			commonBaseCardComponent2.Refresh(data2);
		}
		GetComponent<CardLockComponent>(ECardItemComponent.CardLockComponent)?.Refresh(data.IsLocked);
		CardSpineComponentData data3 = new CardSpineComponentData
		{
			CardSpineData = data.CardSpineData,
			ShowSpine = (data.CardFaceType == ECardFaceType.Spine)
		};
		GetComponent<CardSpineComponent>(ECardItemComponent.CardSpineComponent)?.Refresh(data3);
	}

	private bool CanToggleChange()
	{
		return false;
	}

	private void OnClickCard()
	{
		if (Data != null && CallbackOnClick != null)
		{
			CallbackOnClick(Data.CardId);
		}
	}
}
