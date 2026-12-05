using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TrapDefenseMachineSelectItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int WeaponToggle = 0;

		public const int MachineIcon = 1;

		public const int MachineNum = 2;

		public const int EmptyItem = 3;

		public const int MachineItem = 4;

		public const int CdItem = 5;

		public const int CdText = 6;

		public const int CdSprite = 7;

		public const int MachineMoneyItem = 8;
	}

	protected UUIExtendToggle Toggle;

	public Action<TrapDefenseMachineSelectItem> ToggleClick;

	public TrapDefenseBuildingDevelopItemData? Data;

	public int Index;

	protected UUIText? CdText;

	protected UUISprite? CdSprite;

	protected float CdTime;

	protected bool CdActiveState;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnMachineToggleClicked)) };
	}

	protected override void OnStart()
	{
		CdText = GetText(6);
		CdSprite = GetSprite(7);
		CdActiveState = false;
		Toggle = GetExtendToggle(0);
		Toggle.CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
	}

	private bool OnCanExecuteChange()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		return (int)Toggle.GetToggleState() != 1;
	}

	private void OnMachineToggleClicked(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ToggleClick(this);
		}
	}

	private void SetCdState(bool state)
	{
		if (CdActiveState != state)
		{
			CdActiveState = state;
			GetItem(5).SetUIActive(state);
		}
	}

	private void RefreshCdText()
	{
		string text = (CdTime / (float)TimeUtil.Instance.InverseMillisecond).ToString("F1");
		UUIText? cdText = CdText;
		if (cdText != null)
		{
			cdText.SetText(text, true);
		}
	}

	private void RefreshCdSprite()
	{
		if (Data != null)
		{
			UUISprite? cdSprite = CdSprite;
			if (cdSprite != null)
			{
				cdSprite.SetFillAmount(CdTime / Data.GetCoolDown());
			}
		}
	}

	public void Refresh(TrapDefenseBuildingDevelopItemData? data)
	{
		Data = data;
		RefreshSelf();
	}

	public void RefreshSelf()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		bool isCanBuildMachine = TrapDefenseModel.Instance.BattleData.IsCanBuildMachine;
		UUIItem? item = GetItem(3);
		UUITexture texture = GetTexture(1);
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		item.SetUIActive(Data == null);
		((UUIItem)texture).SetUIActive(Data != null);
		((UUISelectableComponent)extendToggle).SetSelfInteractive((Data != null) | isCanBuildMachine);
		RefreshCd();
		RefreshCoin();
		if (Data != null)
		{
			string iconPath = Data.GetIconPath();
			if (iconPath != null)
			{
				SetTextureAsync(iconPath, texture);
			}
		}
	}

	public void RefreshCoin()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(8);
		if (Data != null && Data.IsBuilding)
		{
			long goldNum = TrapDefenseModel.Instance.BattleData.GetGoldNum();
			item.SetUIActive(true);
			UUIText text = GetText(2);
			text.SetText(Data.GetBuildingCost(isDynamic: true).ToString(), true);
			bool flag = goldNum < Data.GetBuildingCost(isDynamic: true);
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
		}
		else
		{
			item.SetUIActive(false);
		}
	}

	public void RefreshCd()
	{
		if (Data != null && Data.GetRemainCd() > 0f)
		{
			CdTime = Data.GetRemainCd() * (float)TimeUtil.Instance.InverseMillisecond;
			SetCdState(CdTime > 0f);
			RefreshCdText();
			RefreshCdSprite();
		}
		else
		{
			CdTime = 0f;
			SetCdState(state: false);
		}
	}

	public void SetToggleState(EToggleState state, bool bFire = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleStateForce(state, bFire, false, false);
	}

	public void Tick(float delta)
	{
		if (Data != null && !Data.IsBuilding && !(CdTime <= 0f))
		{
			CdTime -= delta * Time.Instance.TimeDilation;
			SetCdState(CdTime > 0f);
			RefreshCdText();
			RefreshCdSprite();
		}
	}
}
