using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class MowingBuffEntry : UiPanelBase
{
	private class EBuffEntryComponent
	{
		public const int EntryButton = 0;

		public const int NoneItem = 1;

		public const int NotNoneItem = 2;

		public const int SelectBuffTipsText = 3;

		public const int BuffTexture = 4;

		public const int BuffName = 5;

		public const int BuffDesc = 6;

		public const int SwitchButton = 7;

		public const int LockItem = 8;
	}

	public int SlotIndex;

	private MowingTowerBuffInfo? CurrentSelectBuff;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickEntryButton)) };
	}

	private void OnClickEntryButton()
	{
		UiManager.Instance.OpenView(EUiViewName.MowingTowerBuffView);
	}

	public void Refresh(MowingTowerBuffInfo buff)
	{
		CurrentSelectBuff = buff;
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelectionState((EUISelectableSelectionState)0);
		}
		UUIButtonComponent? button2 = GetButton(0);
		if (button2 != null)
		{
			((UUISelectableComponent)button2).SetSelfInteractive(true);
		}
		RefreshNoneShow();
		RefreshBuffInfo();
		RefreshLockItemState();
		RefreshSwitchButton();
		RefreshBuffTips();
	}

	private void RefreshBuffTips()
	{
		string textStringId = "BossRushBuffSelectTips";
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textStringId);
	}

	private void RefreshLockItemState()
	{
		GetItem(8).SetUIActive(false);
	}

	private void RefreshSwitchButton()
	{
		GetItem(7).SetUIActive(CurrentSelectBuff.BuffId != 0);
	}

	private void RefreshNoneShow()
	{
		GetItem(1).SetUIActive(CurrentSelectBuff.BuffId == 0);
		GetItem(2).SetUIActive(CurrentSelectBuff.BuffId != 0);
	}

	private void RefreshBuffInfo()
	{
		if (CurrentSelectBuff.BuffId != 0)
		{
			RefreshBuffName();
			RefreshBuffDesc();
			RefreshBuffTexture();
		}
	}

	private void RefreshBuffTexture()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		MowTowerBuffRe value = MowingTowerConfig.Instance.GetMowingTowerBuffById(CurrentSelectBuff.BuffId).Value;
		string texture = value.Texture;
		SetTextureByPath(texture, GetTexture(4));
	}

	private void RefreshBuffDesc()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		Nullable mowingTowerBuffById = MowingTowerConfig.Instance.GetMowingTowerBuffById(CurrentSelectBuff.BuffId);
		List<string> list = new List<string>();
		MowTowerBuffRe value = mowingTowerBuffById.Value;
		int descriptionParamLength = value.DescriptionParamLength;
		for (int i = 0; i < descriptionParamLength; i++)
		{
			value = mowingTowerBuffById.Value;
			string text = value.DescriptionParam(i);
			Match match = new Regex("\\[(.*?)\\]").Match(text ?? "");
			if (match.Success && match.Groups.Count > 1)
			{
				string[] array = match.Groups[1].Value.Split(',');
				for (int j = 0; j < array.Length; j++)
				{
					list.Add(array[j]);
				}
			}
		}
		object[] array2 = new object[list.Count];
		for (int k = 0; k < list.Count; k++)
		{
			array2[k] = list[k];
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text2 = GetText(6);
		value = mowingTowerBuffById.Value;
		instance.SetLocalTextNew(text2, value.Description, array2);
	}

	private void RefreshBuffName()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable mowingTowerBuffById = MowingTowerConfig.Instance.GetMowingTowerBuffById(CurrentSelectBuff.BuffId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(5);
		MowTowerBuffRe value = mowingTowerBuffById.Value;
		instance.SetLocalTextNew(text, value.Name);
	}
}
