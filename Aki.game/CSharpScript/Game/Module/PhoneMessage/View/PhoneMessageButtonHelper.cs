using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhoneMessage.View;

public class PhoneMessageButtonHelper(UUIItem RootItem, AUIBaseActor RootActor, UUIItem RedDotItem, UUISprite SpriteEnterIcon, UUIItem PanelPrefabHead, UUITexture TexIconHead, UUIItem BubbleItem, UUINiagara NiagaraItem, Action<string, UUITexture> SetTextureByPathFunc)
{
	private LevelSequencePlayer? LevelSequencePlayer;

	private float RedDotInitAlpha = 1f;

	private float EnterIconInitAlpha = 1f;

	private Nullable RedDotInitScale;

	private Nullable EnterIconInitScale;

	public void Init()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(SequenceFinishEvent);
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnEventSequence);
		RedDotInitAlpha = RedDotItem.GetAlpha();
		FTransform relativeTransform = ((USceneComponent)RedDotItem).GetRelativeTransform();
		RedDotInitScale = relativeTransform.GetScale3D();
		EnterIconInitAlpha = ((UUIItem)SpriteEnterIcon).GetAlpha();
		relativeTransform = ((USceneComponent)SpriteEnterIcon).GetRelativeTransform();
		EnterIconInitScale = relativeTransform.GetScale3D();
	}

	public void OnShowBattleChildView()
	{
		if (LevelSequencePlayer?.GetCurrentSequence() == "Phone_Icon_Out")
		{
			return;
		}
		if (PhoneMsgModel.Instance.CurrentShowingMsgIdInSmallHead == 0)
		{
			if (CheckModelQueueHaveId())
			{
				PopShowHeadIcon();
				return;
			}
			LevelSequencePlayer?.StopCurrentSequence();
			PanelPrefabHead.SetUIActive(false);
			((UUIItem)SpriteEnterIcon).SetUIActive(true);
			ResetButton();
		}
		else
		{
			LevelSequencePlayer?.ResumeSequence();
		}
	}

	public void OnHideBattleChildView()
	{
		LevelSequencePlayer?.PauseSequence();
	}

	public void Clear()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	public void CheckAndPlayPhoneSequence()
	{
		if (LevelSequencePlayer?.GetCurrentSequence() == null && CheckModelQueueHaveId())
		{
			PlayPhoneSequence("Phone_Icon_Out");
		}
	}

	public void PopShowHeadIcon()
	{
		if (CheckModelQueueHaveId())
		{
			PhoneMsgModel instance = PhoneMsgModel.Instance;
			List<int> currentToBeNotifiedMsgInSmallHeadQueue = instance.CurrentToBeNotifiedMsgInSmallHeadQueue;
			int num = currentToBeNotifiedMsgInSmallHeadQueue[0];
			currentToBeNotifiedMsgInSmallHeadQueue.RemoveAt(0);
			instance.CurrentShowingMsgIdInSmallHead = num;
			SetAndShowHeadIcon(num);
		}
	}

	private void SetAndShowHeadIcon(int shortMessageId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ShortMessage value = PhoneMsgConfig.Instance.GetPhoneMsgConfig(shortMessageId).Value;
		int whichChat = value.WhichChat;
		ChatPartner value2 = PhoneMsgModel.Instance.GetChatPartnerConfigNew(whichChat).Value;
		string iconSmall = value2.IconSmall;
		PanelPrefabHead.SetUIActive(true);
		BubbleItem.SetUIActive(true);
		SetTextureByPathFunc(iconSmall, TexIconHead);
		PlayPhoneSequence("Phone_Circle_In");
	}

	public void HideHeadIcon()
	{
		PlayPhoneSequence("Phone_Icon_In");
		BubbleItem.SetUIActive(false);
		PhoneMsgModel.Instance.CurrentShowingMsgIdInSmallHead = 0;
	}

	private void SequenceFinishEvent(string sequenceName)
	{
		if (sequenceName == "Phone_Circle_In")
		{
			if (!CheckModelQueueHaveId())
			{
				HideHeadIcon();
				return;
			}
			PopShowHeadIcon();
		}
		if (sequenceName == "Phone_Icon_Out")
		{
			if (!CheckModelQueueHaveId())
			{
				HideHeadIcon();
				return;
			}
			PopShowHeadIcon();
		}
		if (sequenceName == "Phone_Icon_In")
		{
			if (!CheckModelQueueHaveId())
			{
				ResetButton();
			}
			else
			{
				PlayPhoneSequence("Phone_Icon_Out");
			}
		}
	}

	private void ResetButton()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)SpriteEnterIcon).SetUIActive(true);
		PanelPrefabHead.SetUIActive(false);
		((UUIItem)NiagaraItem).SetUIActive(false);
		RedDotItem.SetAlpha(RedDotInitAlpha);
		if (RedDotInitScale.HasValue)
		{
			RedDotItem.SetUIItemScale(RedDotInitScale.Value);
		}
		((UUIItem)SpriteEnterIcon).SetAlpha(EnterIconInitAlpha);
		if (EnterIconInitScale.HasValue)
		{
			((UUIItem)SpriteEnterIcon).SetUIItemScale(EnterIconInitScale.Value);
		}
	}

	private void PlayPhoneSequence(string sequenceKey)
	{
		LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		if (levelSequencePlayer != null && levelSequencePlayer.CheckSeqActorIsUnStopped(sequenceKey))
		{
			LevelSequencePlayer?.ReplaySequenceByKey(sequenceKey);
		}
		else
		{
			LevelSequencePlayer?.PlaySequencePurely(sequenceKey);
		}
	}

	private bool CheckModelQueueHaveId()
	{
		return PhoneMsgModel.Instance.CurrentToBeNotifiedMsgInSmallHeadQueue.Count > 0;
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		if (eventName == "Phone_Circle_Switch")
		{
			PopShowHeadIcon();
		}
	}
}
