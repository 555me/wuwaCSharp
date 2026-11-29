using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PlayerTitleInfoTip(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EPlayerTitleInfoTipDefine
	{
		public const int ItemRoot = 0;

		public const int PanelInfoTip = 1;

		public const int TxtInfoTip = 2;

		public const int BtnMask = 3;

		public const int TextureIcon = 4;
	}

	private UUIItem? ItemForLocation;

	private string PlayerTitleInfoString = "";

	private Action? CloseCallback;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.UpdateNavigationListener, (Action)CloseTitleInfo);
		EventSystem.Instance.Add(EEventName.ChangeModeFinish, (Action)CloseTitleInfo);
		EventSystem.Instance.Add(EEventName.OnResetToBattleView, (Action)CloseTitleInfo);
		EventSystem.Instance.Add<ChatRoom, ChatContentData>(EEventName.OnAddChatContent, OnAddChatContent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpdateNavigationListener, (Action)CloseTitleInfo);
		EventSystem.Instance.Remove(EEventName.ChangeModeFinish, (Action)CloseTitleInfo);
		EventSystem.Instance.Remove(EEventName.OnResetToBattleView, (Action)CloseTitleInfo);
		EventSystem.Instance.Remove(EEventName.OnAddChatContent, (Delegate)new Action<ChatRoom, ChatContentData>(OnAddChatContent));
	}

	private void OnAddChatContent(ChatRoom chatRoom, ChatContentData chatContent)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.ChatView))
		{
			CloseTitleInfo();
		}
	}

	private void CloseTitleInfo()
	{
		CloseMe();
	}

	protected override void OnBeforeShow()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		PlayerTitleInfoTipParams playerTitleInfoTipParams = OpenParam as PlayerTitleInfoTipParams;
		ItemForLocation = playerTitleInfoTipParams.ItemForLocation;
		PlayerTitleInfoString = playerTitleInfoTipParams.PlayerTitleInfoString;
		UUIItem? item = GetItem(1);
		FHitResult val = new FHitResult();
		((USceneComponent)item).D_K2_SetWorldLocation(((USceneComponent)ItemForLocation).D_K2_GetComponentLocation(), false, ref val, true);
		UpdateText();
		UUITexture texture = GetTexture(4);
		if (!string.IsNullOrEmpty(playerTitleInfoTipParams.PlayerTitleInfoIcon))
		{
			((UUIItem)texture).SetUIActive(true);
			SetTextureByPath(playerTitleInfoTipParams.PlayerTitleInfoIcon, texture);
		}
		else
		{
			((UUIItem)texture).SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (CloseCallback != null)
		{
			CloseCallback();
		}
	}

	private void OnBtnClick()
	{
		CloseMe();
	}

	public void UpdateText()
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(PlayerTitleInfoString, true);
		}
	}

	public void BindCloseCallback(Action closeCallback)
	{
		CloseCallback = closeCallback;
	}
}
