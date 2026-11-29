using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack.View;

public class QuickHackSkillItem : UiPanelBase
{
	private class EComponentType
	{
		public const int SkillToggle = 0;

		public const int IconBgSprite = 1;

		public const int IconTexture = 2;

		public const int StateSprite = 3;

		public const int CostText = 4;

		public const int NameText = 5;

		public const int TagBgSprite = 6;

		public const int TagText = 7;

		public const int ItemBgSprite = 8;

		public const int DisableTexture = 9;

		public const int ClickItem = 10;

		public const int KeyItem = 11;
	}

	private UiSequencePlayer? SequencePlayer;

	private QuickHackSkillInstance? Skill;

	private bool IsEnable = true;

	private int ItemBgResourceId = -1;

	private int ItemHoldBgResourceId = -1;

	private string SelectSkillAudioPath = "";

	private readonly Func<bool> CanRespondToPlayerInput;

	public QuickHackSkillItem(Func<bool> canRespondToPlayerInput)
	{
		CanRespondToPlayerInput = canRespondToPlayerInput;
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIExtendToggleSpriteTransition));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		SequencePlayer = new UiSequencePlayer(RootItem);
		extendToggle.bLockStateOnSelect = true;
		extendToggle.CanExecuteChange.Bind(CanRespondToPlayerInput);
		extendToggle.OnStateChange.Add((Action<EToggleState>)OnStateChange);
		extendToggle.OnPointDownCallBack.Bind((Action<EToggleState>)OnPointDown);
	}

	public void InitSelectSkillAudioPath(string selectSkillAudioPath)
	{
		SelectSkillAudioPath = selectSkillAudioPath;
	}

	public void PlayUseSkillSequence()
	{
		if (SequencePlayer != null)
		{
			SequencePlayer.StopPrevSequence(needEvent: false, toLastFrame: true);
			SequencePlayer.PlaySequencePurely("PitchOn");
		}
	}

	public void PlayDisableSequence()
	{
		if (SequencePlayer != null)
		{
			SequencePlayer.StopPrevSequence(needEvent: false, toLastFrame: true);
			SequencePlayer.PlaySequencePurely("Refused");
		}
	}

	public void Refresh(QuickHackSkillInstance data, bool isSelected, int gridIndex)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		int num = ((gridIndex < QuickHackDefine.quickHackSkillItemOffsets.Count) ? QuickHackDefine.quickHackSkillItemOffsets[gridIndex] : 0);
		((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetAnchorOffsetX((float)num);
		Skill?.UnRegisterOnCheckSkillCanUse(OnCheckSkillCanUse);
		RefreshByState(data.GetSkillCanUseInfo().IsSuccess);
		data.RegisterOnCheckSkillCanUse(OnCheckSkillCanUse);
		Skill = data;
		QuickHackSkill config = data.GetConfig();
		GetText(4).SetText(config.RamCost.ToString(), true);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), config.SkillName);
		SetTextureByPath(config.Icon, GetTexture(2));
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		RefreshToggleState((EToggleState)(isSelected ? 1 : 0));
		RefreshKeyItem(isSelected);
		if (isSelected)
		{
			UiNavigationNewController.Instance.SetNavigationFocusForView(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)extendToggle).RootUIComp), checkDirty: true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		extendToggle.OnStateChange.Remove((Action<EToggleState>)OnStateChange);
		((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		((FScriptDelegate)extendToggle.OnPointDownCallBack).Unbind();
		CancelItemBgAsyncLoad();
		Skill?.UnRegisterOnCheckSkillCanUse(OnCheckSkillCanUse);
		Skill = null;
	}

	private void OnCheckSkillCanUse(QuickHackSkillConditionResult result)
	{
		RefreshByState(result.IsSuccess);
	}

	private void RefreshByState(bool enable)
	{
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(7);
		string textStringId = (enable ? "Skill_10001511_HackSkill101" : "Skill_10001511_HackSkill102");
		LguiUtil.Instance.SetLocalTextNew(text, textStringId);
		if (IsEnable == enable)
		{
			return;
		}
		IsEnable = enable;
		bool flag = false;
		string text2 = null;
		string text3 = null;
		string text4 = null;
		string text5 = null;
		string text6 = null;
		string text7 = null;
		if (enable)
		{
			text2 = "QuickHackSkillEnableBg";
			text3 = "QuickHackSkillEnableHoldBg";
			text4 = "QuickHackSkillEnableIconBg";
			text5 = "QuickHackSkillEnableRamIcon";
			text6 = "QuickHackSkillEnableTagBg";
			text7 = "#55DAFFFF";
		}
		else
		{
			flag = true;
			text2 = "QuickHackSkillDisableBg";
			text3 = "QuickHackSkillDisableHoldBg";
			text4 = "QuickHackSkillDisableIconBg";
			text5 = "QuickHackSkillDisableRamIcon";
			text6 = "QuickHackSkillDisableTagBg";
			text7 = "#FF5753FF";
		}
		CancelItemBgAsyncLoad();
		ItemBgResourceId = ResourceSystem.Instance.LoadAsync<ULGUISpriteData_BaseObject>(UiResourceConfig.Instance.GetResourcePath(text2), (Action<ULGUISpriteData_BaseObject, string>)((ULGUISpriteData_BaseObject? sprite, string _) =>
		{
			ItemBgResourceId = -1;
			if (sprite != null && ((UnrealObject)sprite).IsValid())
			{
				UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(8);
				if (uiExtendToggleSpriteTransition != null && ((UnrealObject)uiExtendToggleSpriteTransition).IsValid())
				{
					uiExtendToggleSpriteTransition.SetStateSprite((EToggleTransitionState)0, sprite, false);
				}
			}
		}), (EResourceLoadPriority)100, MemoryTag);
		ItemHoldBgResourceId = ResourceSystem.Instance.LoadAsync<ULGUISpriteData_BaseObject>(UiResourceConfig.Instance.GetResourcePath(text3), (Action<ULGUISpriteData_BaseObject, string>)((ULGUISpriteData_BaseObject? sprite, string _) =>
		{
			ItemHoldBgResourceId = -1;
			if (sprite != null && ((UnrealObject)sprite).IsValid())
			{
				UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(8);
				if (uiExtendToggleSpriteTransition != null && ((UnrealObject)uiExtendToggleSpriteTransition).IsValid())
				{
					uiExtendToggleSpriteTransition.SetStateSprite((EToggleTransitionState)1, sprite, false);
					uiExtendToggleSpriteTransition.SetStateSprite((EToggleTransitionState)2, sprite, false);
					uiExtendToggleSpriteTransition.SetStateSprite((EToggleTransitionState)3, sprite, false);
					uiExtendToggleSpriteTransition.SetStateSprite((EToggleTransitionState)4, sprite, false);
					uiExtendToggleSpriteTransition.SetStateSprite((EToggleTransitionState)5, sprite, false);
				}
			}
		}), (EResourceLoadPriority)100, MemoryTag);
		SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(text4), GetSprite(1), setSize: false);
		SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(text5), GetSprite(3), setSize: false);
		SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(text6), GetSprite(6), setSize: false);
		UUIText text8 = GetText(4);
		UUIText text9 = GetText(5);
		UUITexture texture = GetTexture(2);
		bool flag2 = flag;
		Nullable val = ((UUIItem)text8).changeColor;
		((UUIItem)text8).SetChangeColor(flag2, ref val);
		bool flag3 = flag;
		val = ((UUIItem)text9).changeColor;
		((UUIItem)text9).SetChangeColor(flag3, ref val);
		bool flag4 = flag;
		val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag4, ref val);
		bool flag5 = flag;
		val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag5, ref val);
		GetItem(10).SetColor(FColor.FromHex(text7));
		((UUIItem)GetTexture(9)).SetUIActive(!enable);
	}

	public void OnSelected()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		RefreshToggleState((EToggleState)1);
		UiNavigationNewController.Instance.SetNavigationFocusForView(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)extendToggle).RootUIComp), checkDirty: true);
		RefreshKeyItem(isSelected: true);
	}

	public void OnDeselected()
	{
		RefreshToggleState((EToggleState)0);
		RefreshKeyItem(isSelected: false);
	}

	private void RefreshToggleState(EToggleState state)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (CanRespondToPlayerInput())
		{
			extendToggle.SetToggleState(state, false, false, false);
		}
		else
		{
			extendToggle.SetToggleStateForce(state, false, false, false);
		}
	}

	private void OnStateChange(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		RefreshKeyItem((int)state == 1);
		if ((int)state == 1 && Skill != null)
		{
			QuickHackController.Instance.SelectSkill(Skill);
		}
	}

	private void CancelItemBgAsyncLoad()
	{
		if (ItemBgResourceId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(ItemBgResourceId);
			ItemBgResourceId = -1;
		}
		if (ItemHoldBgResourceId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(ItemHoldBgResourceId);
			ItemHoldBgResourceId = -1;
		}
	}

	private void RefreshKeyItem(bool isSelected)
	{
		UUIItem? item = GetItem(11);
		bool uIActive = ((QuickHackModel.Instance.CurrentSkillList?.Count ?? 0) > 1) & isSelected;
		item.SetUIActive(uIActive);
	}

	private void OnPointDown(EToggleState state)
	{
		if (CanRespondToPlayerInput() && !StringUtils.IsBlank(SelectSkillAudioPath))
		{
			AudioSystem.Instance.PostEvent(SelectSkillAudioPath);
		}
	}
}
