using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhoneMsgTipViewA : UiPanelBase
{
	private enum EComponent
	{
		BtnClick,
		TexHeadIcon,
		PanelFold,
		PanelUnFold,
		ItemProgressBar,
		TxtRoleName,
		TxtMsgInfo
	}

	private Nullable MsgData;

	private LevelSequencePlayer? SeqPlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = OpenParam as Nullable;
		SeqPlayer = new LevelSequencePlayer(RootItem);
		if (val.HasValue)
		{
			OnRefreshByData(val.Value);
		}
	}

	public void OnRefreshByData(ShortMessage msgData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		MsgData = msgData;
		ShortMessage value = MsgData.Value;
		int whichChat = value.WhichChat;
		Nullable chatPartnerConfigNew = PhoneMsgModel.Instance.GetChatPartnerConfigNew(whichChat);
		if (MsgData.HasValue && chatPartnerConfigNew.HasValue)
		{
			UUIText? text = GetText(6);
			text.bGameRichText = true;
			text.richText = true;
			ChatPartner value2 = chatPartnerConfigNew.Value;
			string icon = value2.Icon;
			SetTextureByPath(icon, GetTexture(1));
		}
	}

	protected override void OnBeforeDestroy()
	{
		SeqPlayer?.Clear();
		SeqPlayer = null;
		((FScriptDelegate)RootActor.OnSequencePlayEvent).Unbind();
	}

	public int? GetMessageDataId()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!MsgData.HasValue)
		{
			return null;
		}
		ShortMessage value = MsgData.Value;
		return value.Id;
	}
}
