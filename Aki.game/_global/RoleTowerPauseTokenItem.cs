using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTowerPauseTokenItem : UiPanelBase
{
	private static class EChildType
	{
		public const int Btn = 0;

		public const int TexIcon = 1;

		public const int TxtCount = 2;

		public const int PnlCdMask = 3;

		public const int SprBgFill = 4;

		public const int TxtCd = 5;

		public const int PnlCount = 6;

		public const int PnlEmpty = 7;

		public const int TouchMax = 8;

		public const int KeyItemLeft = 8;

		public const int KeyItemRight = 9;
	}

	private const float CdTickIntervalMs = 100f;

	private TimerHandle? CdTickHandle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((8, typeof(UUIItem)));
			ComponentRegisterInfos.Add((9, typeof(UUIItem)));
		}
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		Refresh();
		if (CdTickHandle == null)
		{
			CdTickHandle = TimerSystem.RealTimeInstance.Forever((TTimerAction)((float _) =>
			{
				RefreshCdDisplay();
			}), 100f, 1f, (Stat)null, (string)null, true);
		}
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		if (CdTickHandle != null)
		{
			TimerSystem.RealTimeInstance.Remove(CdTickHandle);
			CdTickHandle = null;
		}
	}

	public void Refresh()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		int equipTokenId = RoleTowerModel.Instance.GetEquipTokenId();
		Nullable val = ((equipTokenId > 0) ? RoleTowerModel.Instance.GetTokenCfg(equipTokenId) : ((Nullable)null));
		int num;
		RoleTowerToken value;
		if (!val.HasValue)
		{
			num = 0;
		}
		else
		{
			RoleTowerModel instance = RoleTowerModel.Instance;
			value = val.Value;
			num = instance.GetItemCount(value.ItemId);
		}
		int num2 = num;
		bool num3 = equipTokenId > 0 && val.HasValue;
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(equipTokenId > 0);
		}
		if (!num3)
		{
			UUIItem? item4 = GetItem(7);
			if (item4 != null)
			{
				item4.SetUIActive(true);
			}
			UUITexture? texture = GetTexture(1);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText("0", true);
			}
			UUIItem? item5 = GetItem(3);
			if (item5 != null)
			{
				item5.SetUIActive(false);
			}
			UUISprite? sprite = GetSprite(4);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		else
		{
			UUIItem? item6 = GetItem(7);
			if (item6 != null)
			{
				item6.SetUIActive(false);
			}
			UUITexture texture2 = GetTexture(1);
			InventoryConfig instance2 = InventoryConfig.Instance;
			value = val.Value;
			ItemConfig itemConfigData = instance2.GetItemConfigData(value.ItemId);
			if (texture2 != null && itemConfigData != null)
			{
				((UUIItem)texture2).SetUIActive(true);
				SetTextureByPath(itemConfigData.IconMiddle ?? string.Empty, texture2);
			}
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(num2.ToString(), true);
			}
			RefreshCdDisplay();
		}
	}

	private double GetCurTokenCdMs()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		int equipTokenId = RoleTowerModel.Instance.GetEquipTokenId();
		Nullable val = ((equipTokenId > 0) ? RoleTowerModel.Instance.GetTokenCfg(equipTokenId) : ((Nullable)null));
		if (!val.HasValue)
		{
			return 0.0;
		}
		RoleTowerToken value = val.Value;
		return (double)value.UseCd * 1000.0;
	}

	private void RefreshCdDisplay()
	{
		double serverCombatStopTime = Time.Instance.ServerCombatStopTime;
		bool flag = RoleTowerModel.Instance.GetTokenCdEndTime() > serverCombatStopTime;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUISprite sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		if (flag)
		{
			double num = RoleTowerModel.Instance.GetTokenCdEndTime() - serverCombatStopTime;
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText(((int)Math.Ceiling(num / 1000.0)).ToString(), true);
			}
			double curTokenCdMs = GetCurTokenCdMs();
			float value = ((curTokenCdMs > 0.0) ? ((float)(num / curTokenCdMs)) : 0f);
			if (sprite != null)
			{
				sprite.SetFillAmount(Math.Clamp(value, 0f, 1f));
			}
		}
	}
}
