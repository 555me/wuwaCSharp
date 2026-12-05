using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PersonalCardView : UiViewBase
{
	private LoopScrollView<PersonalCardBaseItem, PersonalCardData>? ScrollView;

	private ButtonItem? ConfirmBtn;

	private PersonalCardData? CurSelectCardData;

	private PersonalInfoData? PersonalInfoData;

	private PopupCaptionItem? CaptionItem;

	public PersonalCardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(8, typeof(UUIButtonComponent)),
			(10, typeof(UUIInteractionGroup))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnClickCardPreviewBtn)) };
	}

	protected override void OnStart()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem = new PopupCaptionItem(GetItem(7));
		CaptionItem.SetCloseCallBack(OnClickCloseBtn);
		PersonalInfoData = OpenParam as PersonalInfoData;
		if (PersonalInfoData == null)
		{
			Log.Instance.Error((ELogModule)64, (ELogAuthor)59, "PersonalCardView Invalid OpenParam", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ConfirmBtn = new ButtonItem(((ULGUIBehaviour)GetButton(9)).RootUIComp.Get());
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		ScrollView = new LoopScrollView<PersonalCardBaseItem, PersonalCardData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateCardItem);
		PersonalCardData[] sortedList = GetSortedList();
		GetItem(6).SetUIActive(sortedList.Length != 0);
		ScrollView.RefreshByData(sortedList);
		if (sortedList.Length != 0)
		{
			ScrollView.SelectGridProxy(0);
			CurSelectCardData = sortedList[0];
			RefreshCardInfo(CurSelectCardData);
		}
		if (PersonalInfoData.IsOtherData)
		{
			ConfirmBtn.SetUiActive(visibility: false);
			return;
		}
		ConfirmBtn.SetUiActive(visibility: true);
		RefreshConfirmBtnByCurSelectData(CurSelectCardData);
		ConfirmBtn.SetFunction(OnClickConfirm);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnCardChange, (Action)OnCardChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnCardChange, (Action)OnCardChange);
	}

	private void OnCardChange()
	{
		PersonalCardData[] sortedList = GetSortedList();
		ScrollView.RefreshByData(sortedList);
		ScrollView.SelectGridProxy(0);
		ScrollView.ScrollToGridIndex(0);
		RefreshConfirmBtnByCurSelectData(CurSelectCardData);
		UiNavigationNewController.Instance.SetNavigationFocusForView(ScrollView.GetGridByDisplayIndex(0), checkDirty: true);
	}

	private void OnClickConfirm(int _)
	{
		PersonalController.Instance.SendChangeCardRequest(CurSelectCardData.CardId);
		UiManager.Instance.CloseView(EUiViewName.PersonalEditView);
		UiManager.Instance.CloseView(EUiViewName.PersonalOptionView);
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	private void OnClickCardPreviewBtn()
	{
		ItemController.Instance.OpenItemTipsByItemId(CurSelectCardData.CardId);
	}

	private PersonalCardItem CreateCardItem()
	{
		PersonalCardItem personalCardItem = new PersonalCardItem();
		personalCardItem.SetToggleCallBack(OnCardItemToggleClick);
		personalCardItem.SetNeedShowRedDot(state: false);
		personalCardItem.SetIsOtherCardItem(PersonalInfoData?.IsOtherData ?? false);
		return personalCardItem;
	}

	private void OnCardItemToggleClick(int gridIndex, PersonalCardData cardData)
	{
		CurSelectCardData = cardData;
		List<PersonalCardData> cardDataList = PersonalInfoData.CardDataList;
		int count = cardDataList.Count;
		for (int i = 0; i < count; i++)
		{
			PersonalCardData personalCardData = cardDataList[i];
			if (personalCardData.CardId == CurSelectCardData.CardId && personalCardData.IsUnLock && !personalCardData.IsRead)
			{
				PersonalController.Instance.SendReadCardRequest(CurSelectCardData.CardId);
				break;
			}
		}
		ScrollView.SelectGridProxy(gridIndex);
		RefreshCardInfo(CurSelectCardData);
		RefreshConfirmBtnByCurSelectData(CurSelectCardData);
	}

	protected void RefreshCardInfo(PersonalCardData cardData)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		BackgroundCard value = ConfigBackgroundCardById.GetConfig(cardData.CardId, true).Value;
		SetTextureByPath(value.CardPath, GetTexture(2));
		GetText(3).ShowTextNew(value.Title);
		GetText(4).ShowTextNew(value.AttributesDescription);
		GetText(5).ShowTextNew(value.Tips);
	}

	private void RefreshConfirmBtnByCurSelectData(PersonalCardData curSelectCardData)
	{
		bool flag = curSelectCardData.CardId == PersonalInfoData.CurCardId;
		bool flag2 = curSelectCardData.IsUnLock && !flag;
		ConfirmBtn.SetEnableClick(flag2);
		GetInteractionGroup(10).SetInteractable(flag2);
		string textId = (flag ? "Text_InUse_Text" : "ConfirmBox_173_ButtonText_1");
		ConfirmBtn.SetLocalTextNew(textId);
	}

	private PersonalCardData[] GetSortedList()
	{
		List<PersonalCardData> list = new List<PersonalCardData>(PersonalInfoData.GetCardList(needShowLockCard: true));
		int num = list.FindIndex((PersonalCardData data) => data.CardId == PersonalInfoData.CurCardId);
		if (num <= 0 || num >= list.Count)
		{
			return list.ToArray();
		}
		PersonalCardData value = list[num];
		for (int num2 = num; num2 > 0; num2--)
		{
			list[num2] = list[num2 - 1];
		}
		list[0] = value;
		return list.ToArray();
	}

	protected override void OnBeforeDestroy()
	{
		if (ScrollView != null)
		{
			ScrollView.ClearGridProxies();
			ScrollView = null;
		}
	}
}
