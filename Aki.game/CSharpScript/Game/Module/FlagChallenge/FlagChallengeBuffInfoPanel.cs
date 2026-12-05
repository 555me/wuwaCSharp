using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeBuffInfoPanel : UiPanelBase
{
	private FlagChallengeBuffData? BuffData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUINiagara)),
			(6, typeof(UUIItem)),
			(7, typeof(UUINiagara)),
			(8, typeof(UUINiagara)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUISprite)),
			(12, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		GetItem(0).SetUIActive(false);
	}

	public void RefreshView(FlagChallengeBuffData data)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		BuffData = data;
		UpdateState();
		UUIText? text = GetText(2);
		FlagChallengeRoleBuff config = data.Config;
		text.ShowTextNew(config.BuffName);
		UUIText? text2 = GetText(3);
		config = data.Config;
		text2.ShowTextNew(config.BuffDescDetail);
	}

	private void UpdateState()
	{
		switch (BuffData.GetBuffStatus())
		{
		case EFlagChallengeBuffStatus.Active:
			SetStateActive();
			break;
		case EFlagChallengeBuffStatus.TempActive:
			SetStateTempActive();
			break;
		case EFlagChallengeBuffStatus.NotActive:
			SetStateNotActive();
			break;
		}
	}

	public void SetStateActive()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		SetActiveStateText("Morale_32_Buff_Activated");
		SetActiveStateBg("SP_FrameActivated");
		FlagChallengeRoleBuff config = BuffData.Config;
		SetIcon(config.IconPathActive);
		SetIconChangeColor(useChangeColor: true);
		SetBg("T_FlagChallengeBuffBgActivate");
		SetStateNiagaraShow(7);
		SetStateItemShow();
	}

	public void SetStateTempActive()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		SetActiveStateText("Morale_32_Buff_TempActivated");
		SetActiveStateBg("SP_FrameActivated");
		FlagChallengeRoleBuff config = BuffData.Config;
		SetIcon(config.IconPathActive);
		SetIconChangeColor(useChangeColor: true);
		SetBg("T_FlagChallengeBuffBgActivateTemp");
		SetStateNiagaraShow(8);
		SetStateItemShow(9);
	}

	public void SetStateNotActive()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		SetActiveStateText("Morale_32_Buff_NotActivated", useChangeColor: true);
		SetActiveStateBg("SP_FrameUnactivated");
		FlagChallengeRoleBuff config = BuffData.Config;
		SetIcon(config.IconPathNormal);
		SetIconChangeColor(useChangeColor: false);
		SetBg("T_FlagChallengeBuffBgUnactivated");
		SetStateNiagaraShow(5);
		SetStateItemShow(6);
	}

	private void SetActiveStateText(string key, bool useChangeColor = false)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(12);
		text.ShowTextNew(key);
		bool flag = useChangeColor;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
	}

	private void SetActiveStateBg(string resId)
	{
		UUISprite sprite = GetSprite(11);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resId);
		SetSpriteByPath(resourcePath, sprite, setSize: false);
	}

	private void SetIcon(string path)
	{
		UUITexture texture = GetTexture(4);
		SetTextureByPath(path, texture);
	}

	private void SetIconChangeColor(bool useChangeColor)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(4);
		bool flag = useChangeColor;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag, ref val);
	}

	private void SetBg(string resId)
	{
		UUITexture texture = GetTexture(1);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resId);
		SetTextureByPath(resourcePath, texture);
	}

	private void SetStateNiagaraShow(int index)
	{
		foreach (int item in new List<int> { 7, 8, 5 })
		{
			UUINiagara? uiNiagara = GetUiNiagara(item);
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(index == item);
			}
		}
	}

	private void SetStateItemShow(int? index = null)
	{
		foreach (int item2 in new List<int> { 9, 6 })
		{
			UUIItem? item = GetItem(item2);
			if (item != null)
			{
				item.SetUIActive(index == item2);
			}
		}
	}
}
