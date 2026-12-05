using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTowerPrepareTokenItem : UiPanelBase
{
	private static class EChildType
	{
		public const int Btn = 0;

		public const int TexIcon = 1;

		public const int PnlCount = 2;

		public const int TxtCount = 3;

		public const int EmptyItem = 6;

		public const int PnlRedDot = 11;
	}

	private Action? ClickCallback;

	public void SetClickCallback(Action callback)
	{
		ClickCallback = callback;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClick)) };
	}

	public void Refresh(int tokenId)
	{
		bool flag = tokenId > 0;
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(RoleTowerModel.Instance.HasTokenRedDot());
		}
		if (flag)
		{
			RefreshIcon(tokenId, GetTexture(1));
		}
	}

	private void RefreshIcon(int tokenId, UUITexture? icon)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (icon != null)
		{
			Nullable tokenCfg = RoleTowerModel.Instance.GetTokenCfg(tokenId);
			object obj;
			if (!tokenCfg.HasValue)
			{
				obj = null;
			}
			else
			{
				InventoryConfig instance = InventoryConfig.Instance;
				RoleTowerToken value = tokenCfg.Value;
				obj = instance.GetItemConfigData(value.ItemId);
			}
			ItemConfig itemConfig = (ItemConfig)obj;
			if (itemConfig == null)
			{
				((UUIItem)icon).SetUIActive(false);
				return;
			}
			((UUIItem)icon).SetUIActive(true);
			SetTextureByPath(itemConfig.IconMiddle ?? string.Empty, icon);
		}
	}

	private void OnClick()
	{
		ClickCallback?.Invoke();
	}
}
