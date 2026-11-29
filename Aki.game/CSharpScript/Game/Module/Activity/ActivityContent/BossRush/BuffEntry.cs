using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

public class BuffEntry : UiPanelBase
{
	public int SlotIndex;

	private BossRushBuffInfo? CurrentSelectBuff;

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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		BossRushBuffInfo? currentSelectBuff = CurrentSelectBuff;
		if (currentSelectBuff != null && (int)currentSelectBuff.State == 2)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BossRushLock");
			return;
		}
		BossRushBuffInfo? currentSelectBuff2 = CurrentSelectBuff;
		if (currentSelectBuff2 == null || (int)currentSelectBuff2.State != 3)
		{
			BossRushModel.Instance.CurrentChangeBuffSlot = SlotIndex;
			EventSystem.Instance.Emit(EEventName.RequestChangeBossRushView, EUiTabViewName.BossRushBuffSelectView);
		}
	}

	public void Refresh(BossRushBuffInfo buff)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		CurrentSelectBuff = buff;
		if ((int)buff.State == 3)
		{
			UUIButtonComponent? button = GetButton(0);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
		}
		else
		{
			UUIButtonComponent? button2 = GetButton(0);
			if (button2 != null)
			{
				((UUISelectableComponent)button2).SetSelectionState((EUISelectableSelectionState)0);
			}
			UUIButtonComponent? button3 = GetButton(0);
			if (button3 != null)
			{
				((UUISelectableComponent)button3).SetSelfInteractive(true);
			}
		}
		RefreshNoneShow();
		RefreshBuffInfo();
		RefreshLockItemState();
		RefreshSwitchButton();
		RefreshBuffTips();
	}

	private void RefreshBuffTips()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		if (CurrentSelectBuff != null)
		{
			string text = "";
			if ((int)CurrentSelectBuff.State == 2)
			{
				text = "BossRushLock";
			}
			else
			{
				text = (((int)CurrentSelectBuff.State != 3) ? "BossRushBuffSelectTips" : "BossRushBuffDisableTips");
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(3), text);
		}
	}

	private void RefreshLockItemState()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		if (CurrentSelectBuff != null)
		{
			GetItem(8).SetUIActive((int)CurrentSelectBuff.State == 2);
		}
	}

	private void RefreshSwitchButton()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		if (CurrentSelectBuff != null)
		{
			GetItem(7).SetUIActive(CurrentSelectBuff.BuffId != 0 && (int)CurrentSelectBuff.State != 2);
		}
	}

	private void RefreshNoneShow()
	{
		if (CurrentSelectBuff != null)
		{
			GetItem(1).SetUIActive(CurrentSelectBuff.BuffId == 0);
			GetItem(2).SetUIActive(CurrentSelectBuff.BuffId != 0);
		}
	}

	private void RefreshBuffInfo()
	{
		if (CurrentSelectBuff != null && CurrentSelectBuff.BuffId != 0)
		{
			RefreshBuffName();
			RefreshBuffDesc();
			RefreshBuffTexture();
		}
	}

	private void RefreshBuffTexture()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectBuff != null)
		{
			Nullable bossRushBuffConfigById = BossRushConfig.Instance.GetBossRushBuffConfigById(CurrentSelectBuff.BuffId);
			if (bossRushBuffConfigById.HasValue)
			{
				BossRushBuff value = bossRushBuffConfigById.Value;
				string texture = value.Texture;
				SetTextureByPath(texture, GetTexture(4));
			}
		}
	}

	private void RefreshBuffDesc()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectBuff == null)
		{
			return;
		}
		Nullable bossRushBuffConfigById = BossRushConfig.Instance.GetBossRushBuffConfigById(CurrentSelectBuff.BuffId);
		if (!bossRushBuffConfigById.HasValue)
		{
			return;
		}
		List<string> list = new List<string>();
		BossRushBuff value = bossRushBuffConfigById.Value;
		string[] array = value.DescriptionParam();
		foreach (string input in array)
		{
			Match match = new Regex("\\[(.*?)\\]").Match(input);
			if (match.Success && match.Groups.Count > 1)
			{
				string[] collection = match.Groups[1].Value.Split(',');
				list.AddRange(collection);
			}
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(6);
		value = bossRushBuffConfigById.Value;
		instance.SetLocalTextNew(text, value.Description, list.ToArray());
	}

	private void RefreshBuffName()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectBuff != null)
		{
			Nullable bossRushBuffConfigById = BossRushConfig.Instance.GetBossRushBuffConfigById(CurrentSelectBuff.BuffId);
			if (bossRushBuffConfigById.HasValue)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(5);
				BossRushBuff value = bossRushBuffConfigById.Value;
				instance.SetLocalTextNew(text, value.Name);
			}
		}
	}

	public bool HaveBuff()
	{
		return (CurrentSelectBuff?.BuffId ?? 0) > 0;
	}
}
