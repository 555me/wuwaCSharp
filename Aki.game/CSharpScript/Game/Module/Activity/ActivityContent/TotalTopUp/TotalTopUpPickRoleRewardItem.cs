using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPickRoleRewardItem : UiPanelBase
{
	private class EComponentType
	{
		public const int RoleItem = 0;

		public const int RoleBg = 1;

		public const int RoleLockBg = 2;

		public const int RoleTex = 3;

		public const int NormalItem = 4;

		public const int LockItem = 5;

		public const int RedDotItem = 6;

		public const int TextCount = 7;

		public const int TextureProps = 8;
	}

	private readonly ITotalTopUpPickRoleRewardItemData Data;

	private Action<ITotalTopUpPickRoleRewardItemData>? OnSelectCallback;

	private UUIExtendToggle? ExtendToggle;

	public TotalTopUpPickRoleRewardItem(ITotalTopUpPickRoleRewardItemData data)
	{
		Data = data;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnSelectItem)) };
	}

	protected override void OnStart()
	{
		RefreshView();
		ExtendToggle = GetExtendToggle(0);
	}

	private void RefreshView()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		bool flag = !Data.CanClaim;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		UUIItem? item4 = GetItem(5);
		if (item4 != null)
		{
			item4.SetUIActive(flag);
		}
		UUITexture texture = GetTexture(3);
		bool flag2 = flag;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag2, ref val);
		bool flag3 = Data.RoleId > 0;
		if (flag3)
		{
			RoleInfo value = RoleConfig.Instance.GetRoleConfig(Data.RoleId).Value;
			string formationRoleCard = value.FormationRoleCard;
			SetTextureByPath(formationRoleCard, texture);
			bool flag4 = flag;
			val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag4, ref val);
		}
		else
		{
			UUIText? text = GetText(7);
			if (text != null)
			{
				text.SetText("x" + Data.ItemCount, true);
			}
		}
		UUITexture? texture2 = GetTexture(8);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!flag3);
		}
		UUITexture? texture3 = GetTexture(3);
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(flag3);
		}
		UUIText? text2 = GetText(7);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(!flag3);
		}
		UUIItem? item5 = GetItem(5);
		if (item5 != null)
		{
			item5.SetUIActive(!Data.CanClaim);
		}
	}

	public void SetSelectCallback(Action<ITotalTopUpPickRoleRewardItemData> callback)
	{
		OnSelectCallback = callback;
	}

	public void SetSelected(bool selected)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(selected ? 1 : 0);
		UUIExtendToggle? extendToggle = ExtendToggle;
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	public void SelectItem()
	{
		OnSelectItem((EToggleState)1);
	}

	private void OnSelectItem(EToggleState state)
	{
		if (OnSelectCallback != null)
		{
			OnSelectCallback(Data);
		}
	}
}
