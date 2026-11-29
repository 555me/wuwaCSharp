using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhoneMessage;
using UnrealEngine;

public class TogChatPartner : SyncGridProxyAbstract<ChatPartnerTabItemData>
{
	private enum EChatPartnerComponent
	{
		TogSelf,
		TexHeadIcon,
		TxtNameNotSelect,
		ItemRedDot,
		TxtCount,
		ItemGiftIcon,
		SpriteBgNotSelect,
		SpriteBgSelect,
		TxtNameSelect,
		PanelSetAlpha
	}

	private int ChatPartnerId;

	private int AppliedThemeId = -1;

	private ChatPartnerTabItemData? CurData;

	public UUIExtendToggle? Toggle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickTogSelf)) };
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnPhoneMsgChatTabClick, (Delegate)new Action<int, int>(HandleSubItemSelected));
		EventSystem.Instance.Add(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshThemeOnChatShowChange);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgChatTabClick, (Delegate)new Action<int, int>(HandleSubItemSelected));
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshThemeOnChatShowChange);
		UnBindRedDot();
	}

	public override void Refresh(ChatPartnerTabItemData data)
	{
		CurData = data;
		int chatPartnerId = data.ChatPartnerId;
		RefreshView(chatPartnerId);
		bool selectedState = data.IsExpandedProvider?.Invoke(chatPartnerId) ?? false;
		bool selectBgShow = data.IsSelectedPartnerProvider?.Invoke(chatPartnerId) ?? false;
		SetSelectedState(selectedState);
		SetSelectBgShow(selectBgShow);
	}

	public override void Clear()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		SetSelectBgShow(isShow: false);
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
		UnBindRedDot();
	}

	public void OnClickThisItem()
	{
		CurData?.OnClickPartner?.Invoke(CurData.ChatPartnerId);
	}

	public void SetSelectedState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
		SetSelected(state);
	}

	public void RefreshByTheme(int themeId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		if (AppliedThemeId == themeId)
		{
			return;
		}
		Nullable chatThemeConfig = PhoneMsgConfig.Instance.GetChatThemeConfig(themeId);
		if (chatThemeConfig.HasValue)
		{
			AppliedThemeId = themeId;
			ChatTheme value = chatThemeConfig.Value;
			string togChatItemANml = value.TogChatItemANml;
			value = chatThemeConfig.Value;
			string togChatItemAHold = value.TogChatItemAHold;
			value = chatThemeConfig.Value;
			string togChatItemAPress = value.TogChatItemAPress;
			value = chatThemeConfig.Value;
			string togChatItemASel = value.TogChatItemASel;
			UUITexture? texture = GetTexture(6);
			AActor obj = ((texture != null) ? ((UActorComponent)texture).GetOwner() : null);
			UActorComponent obj2 = ((obj != null) ? obj.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleTextureTransition.StaticClass())) : null);
			UUIExtendToggleTextureTransition val = (UUIExtendToggleTextureTransition)(object)((obj2 is UUIExtendToggleTextureTransition) ? obj2 : null);
			if (val != null && togChatItemANml != "" && togChatItemAHold != "" && togChatItemAPress != "" && togChatItemASel != "")
			{
				SetExtendToggleTextureTransitionByPath(togChatItemANml, val, (EToggleTransitionState)0);
				SetExtendToggleTextureTransitionByPath(togChatItemAHold, val, (EToggleTransitionState)1);
				SetExtendToggleTextureTransitionByPath(togChatItemAPress, val, (EToggleTransitionState)2);
				SetExtendToggleTextureTransitionByPath(togChatItemASel, val, (EToggleTransitionState)3);
				SetExtendToggleTextureTransitionByPath(togChatItemASel, val, (EToggleTransitionState)4);
				SetExtendToggleTextureTransitionByPath(togChatItemASel, val, (EToggleTransitionState)5);
			}
			value = chatThemeConfig.Value;
			string bgSelected = value.BgSelected;
			UUISprite sprite = GetSprite(7);
			if (sprite != null)
			{
				SetSpriteByPath(bgSelected, sprite, setSize: false);
			}
			value = chatThemeConfig.Value;
			string text = value.TogChatItemATextcol(0);
			value = chatThemeConfig.Value;
			string text2 = value.TogChatItemATextcol(1);
			value = chatThemeConfig.Value;
			string text3 = value.TogChatItemATextcol(2);
			value = chatThemeConfig.Value;
			string text4 = value.TogChatItemATextcol(3);
			UUIText? text5 = GetText(2);
			AActor obj3 = ((text5 != null) ? ((UActorComponent)text5).GetOwner() : null);
			UActorComponent obj4 = ((obj3 != null) ? obj3.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleTextTransition.StaticClass())) : null);
			UUIExtendToggleTextTransition val2 = (UUIExtendToggleTextTransition)(object)((obj4 is UUIExtendToggleTextTransition) ? obj4 : null);
			UUIText? text6 = GetText(8);
			AActor obj5 = ((text6 != null) ? ((UActorComponent)text6).GetOwner() : null);
			UActorComponent obj6 = ((obj5 != null) ? obj5.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleTextTransition.StaticClass())) : null);
			UUIExtendToggleTextTransition val3 = (UUIExtendToggleTextTransition)(object)((obj6 is UUIExtendToggleTextTransition) ? obj6 : null);
			if (val2 != null && val3 != null)
			{
				FExtendToggleTextTransitionState transitionState = val2.TransitionState;
				transitionState.UnCheckUnHoverState.bSetFontColor = true;
				transitionState.UnCheckHoverState.FontColor = FColor.FromHex(text);
				transitionState.UnCheckHoverState.bSetFontColor = true;
				transitionState.UnCheckHoverState.FontColor = FColor.FromHex(text2);
				transitionState.UnCheckPressedState.bSetFontColor = true;
				transitionState.UnCheckPressedState.FontColor = FColor.FromHex(text3);
				FExtendToggleTextTransitionState transitionState2 = val3.TransitionState;
				transitionState2.CheckUnHoverState.bSetFontColor = true;
				transitionState2.CheckUnHoverState.FontColor = FColor.FromHex(text4);
				transitionState2.CheckHoverState.bSetFontColor = true;
				transitionState2.CheckHoverState.FontColor = FColor.FromHex(text4);
				transitionState2.CheckPressedState.bSetFontColor = true;
				transitionState2.CheckPressedState.FontColor = FColor.FromHex(text4);
			}
		}
	}

	private void RefreshThemeOnChatShowChange()
	{
		RefreshByTheme(PhoneMsgModel.Instance.CurrentUsingChatThemeId);
	}

	public void SetChangeAlpha(bool isEnable)
	{
		GetItem(9).SetAlpha(isEnable ? 0.5f : 1f);
	}

	public void UnBindRedDot()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.PhoneMsgChatPartnerRedDot, GetItem(3), ChatPartnerId);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.PhoneMsgChatPartnerRedDotGiftIcon, GetItem(5), ChatPartnerId);
	}

	public UUIExtendToggle? GetTogglePartner()
	{
		return GetExtendToggle(0);
	}

	public void RefreshView(int chatPartnerId)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatPartnerConfigNew = PhoneMsgModel.Instance.GetChatPartnerConfigNew(chatPartnerId);
		if (chatPartnerConfigNew.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.PhoneMsgChatPartnerRedDot, GetItem(3), ChatPartnerId);
			RedDotController.Instance.UnBindGivenUi(ERedDotName.PhoneMsgChatPartnerRedDotGiftIcon, GetItem(5), ChatPartnerId);
			ChatPartnerId = chatPartnerId;
			ChatPartner value = chatPartnerConfigNew.Value;
			string iconMid = value.IconMid;
			if (!string.IsNullOrEmpty(iconMid))
			{
				SetTextureByPath(iconMid, GetTexture(1));
			}
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			value = chatPartnerConfigNew.Value;
			instance.SetLocalTextNew(text, value.Name);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(8);
			value = chatPartnerConfigNew.Value;
			instance2.SetLocalTextNew(text2, value.Name);
			RedDotController.Instance.BindRedDot(ERedDotName.PhoneMsgChatPartnerRedDot, GetItem(3), null, ChatPartnerId);
			RedDotController.Instance.BindRedDot(ERedDotName.PhoneMsgChatPartnerRedDotGiftIcon, GetItem(5), null, ChatPartnerId);
			RefreshByTheme(PhoneMsgModel.Instance.CurrentUsingChatThemeId);
		}
	}

	public void SetClickCallBack(Action func)
	{
	}

	private void OnClickTogSelf(EToggleState toggleState)
	{
		CurData?.OnClickPartner?.Invoke(CurData.ChatPartnerId);
	}

	public void SetSelected(bool isSelected)
	{
		((UUIItem)GetText(2)).SetUIActive(!isSelected);
		((UUIItem)GetText(8)).SetUIActive(isSelected);
	}

	public void HandleSubItemSelected(int messageId, int chatPartnerId)
	{
		SetSelectBgShow(chatPartnerId == ChatPartnerId);
	}

	public void SetSelectBgShow(bool isShow)
	{
		((UUIItem)GetSprite(7)).SetUIActive(isShow);
	}
}
