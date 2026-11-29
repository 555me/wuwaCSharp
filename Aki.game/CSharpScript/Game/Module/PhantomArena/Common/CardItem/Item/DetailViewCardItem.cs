using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;

public class DetailViewCardItem : CommonBaseCardItem<DetailViewCardItemData>
{
	protected DetailViewCardItemData Data;

	public bool IsNewPhantomArenaActivity;

	protected override void OnRegisterCardComponent()
	{
		string resourceId = (IsNewPhantomArenaActivity ? "UiItem_CardLockNew" : "UiItem_CardLock");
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
			new TCardComponentsRegisterInfoByResourceId(ECardItemComponent.CardLockComponent, resourceId, GetContentRootItem()),
			new TCardComponentsRegisterInfoByResourceId(ECardItemComponent.CardSpineComponent, "UiItem_SoundRemnantItem512Spine", GetSpineRootItem())
		};
	}

	public override void Refresh(DetailViewCardItemData data)
	{
		Data = data;
		CommonBaseCardComponentData data2 = new CommonBaseCardComponentData
		{
			CardId = data.CardId,
			Cost = data.Cost,
			Attack = data.Attack,
			Life = data.Life,
			Element = data.Element,
			CardFaceTexturePath = data.CardFaceTexturePath,
			ShowCardFaceTexture = (data.CardFaceType == ECardFaceType.Texture),
			CanToggleExecuteChange = CanToggleChange,
			OutlookUnlocked = data.OutlookUnlocked
		};
		GetComponent<CommonBaseCardComponent>(ECardItemComponent.CommonBaseCardComponent)?.Refresh(data2);
		GetComponent<NewCommonBaseCardComponent>(ECardItemComponent.NewCommonBaseCardComponent)?.Refresh(data2);
		CardSpineComponentData data3 = new CardSpineComponentData
		{
			CardSpineData = data.CardSpineData,
			ShowSpine = (data.CardFaceType == ECardFaceType.Spine)
		};
		GetComponent<CardSpineComponent>(ECardItemComponent.CardSpineComponent)?.Refresh(data3);
		RefreshIsLocked();
	}

	public void RefreshIsLocked()
	{
		GetComponent<CardLockComponent>(ECardItemComponent.CardLockComponent)?.Refresh(Data.IsLock);
	}

	private bool CanToggleChange()
	{
		return false;
	}
}
