using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.HonamiStory;
using UnrealEngine;

public class HonamiStoryDiscardBackpackPanel : HonamiStoryBackpackPanelBase
{
	private enum EComponent
	{
		LeftDiscardItem,
		LeftNotHovering,
		LeftIsHovering,
		RightDiscardItem,
		RightNotHovering,
		RightIsHovering
	}

	private readonly List<IDiscardPair> DiscardItemList = new List<IDiscardPair>();

	private IDiscardPair? CurrentDiscardItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		DiscardItemList.Clear();
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		if (!HonamiStoryUtil.CheckInHonamiStoryDungeon())
		{
			return;
		}
		DiscardItemList.Add(new DiscardPair
		{
			NotActive = GetItem(4),
			Active = GetItem(5)
		});
		if (HonamiStoryUtil.IsMobileView())
		{
			DiscardItemList.Add(new DiscardPair
			{
				NotActive = GetItem(1),
				Active = GetItem(2)
			});
		}
		foreach (IDiscardPair discardItem in DiscardItemList)
		{
			discardItem.Active.SetUIActive(false);
			discardItem.NotActive.SetUIActive(true);
		}
	}

	public override bool OnDragBegin(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		if (!HonamiStoryUtil.CheckInHonamiStoryDungeon())
		{
			return true;
		}
		HonamiStoryBackpackData backPackData = HonamiStoryModel.Instance.GetBackPackData(3);
		if (backPackData != null && backPackData.GetItemDataByInstanceId(item.GetIncId(), needLog: false) != null)
		{
			return true;
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUIItem? item3 = GetItem(0);
		if (item3 != null)
		{
			item3.SetUIActive(HonamiStoryUtil.IsMobileView());
		}
		return true;
	}

	public override void OnDragEnd(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		if (!HonamiStoryUtil.CheckInHonamiStoryDungeon())
		{
			return;
		}
		HonamiStoryBackpackData backPackData = HonamiStoryModel.Instance.GetBackPackData(3);
		if (backPackData != null && backPackData.GetItemDataByInstanceId(item.GetIncId(), needLog: false) != null)
		{
			return;
		}
		foreach (IDiscardPair discardItem in DiscardItemList)
		{
			discardItem.Active.SetUIActive(false);
			discardItem.NotActive.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(0);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
	}

	public override void OnHover(ULGUIPointerEventData eventData, HonamiStoryInteractOperateAgent operateAgent)
	{
		IDiscardPair hoverDiscardItem = GetHoverDiscardItem(eventData);
		if (operateAgent.StartOperateBackpack.GetBackpackType() != 0 && operateAgent.StartOperateBackpack.GetBackpackType() != 2 && hoverDiscardItem != null && CurrentDiscardItem != hoverDiscardItem)
		{
			CurrentDiscardItem = hoverDiscardItem;
			CurrentDiscardItem.Active.SetUIActive(true);
			CurrentDiscardItem.NotActive.SetUIActive(false);
		}
	}

	public override void OnHoverEnd()
	{
		if (CurrentDiscardItem != null)
		{
			CurrentDiscardItem.Active.SetUIActive(false);
			CurrentDiscardItem.NotActive.SetUIActive(true);
			CurrentDiscardItem = null;
		}
	}

	public override bool CheckDragItemInViewport(ULGUIPointerEventData eventData)
	{
		foreach (IDiscardPair discardItem in DiscardItemList)
		{
			if (HonamiStoryUtil.CheckEventDataInItemViewport(eventData, discardItem.Active, needOffset: true))
			{
				return true;
			}
		}
		return false;
	}

	public override int GetBackpackType()
	{
		return 4;
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInSameBackpack(ULGUIPointerEventData eventData, HonamiStoryItemDataBase item)
	{
		return null;
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInSendBackpack(ULGUIPointerEventData eventData, HonamiStoryItemDataBase operateItem, HashSet<HonamiStoryItemDataBase> exchangeItemSet)
	{
		return null;
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInReceiveBackpack(ULGUIPointerEventData eventData, HonamiStoryItemDataBase operateItem, HashSet<HonamiStoryItemDataBase> exchangeItemSet)
	{
		return null;
	}

	public override HashSet<HonamiStoryItemDataBase>? GetExchangeItemSet(ULGUIPointerEventData eventData, HonamiStoryItemDataBase operateItem)
	{
		return new HashSet<HonamiStoryItemDataBase>();
	}

	public override void OnBackpackLogicStateChange(EHonamiStoryBackpackLogicState state)
	{
	}

	public override List<HonamiStoryGridItemBase> GetUpdateContextEffectGridItems(HonamiStoryBagUpdateContext updateContext)
	{
		return new List<HonamiStoryGridItemBase>();
	}

	private IDiscardPair? GetHoverDiscardItem(ULGUIPointerEventData eventData)
	{
		foreach (IDiscardPair discardItem in DiscardItemList)
		{
			if (HonamiStoryUtil.CheckEventDataInItemViewport(eventData, discardItem.Active, needOffset: true))
			{
				return discardItem;
			}
		}
		return null;
	}
}
