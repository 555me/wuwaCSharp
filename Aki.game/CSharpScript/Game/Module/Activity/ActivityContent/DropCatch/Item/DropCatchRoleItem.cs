using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Item;

public class DropCatchRoleItem : GridProxyAbstract<IDropCatchRoleItemData>
{
	private int CfgId;

	private int BookCfgId;

	private bool IsUnlock;

	private Action<int, int> ClickCallback = (int configId, int index) =>
	{
	};

	private const string ROME_ICON_PATH = "/Game/Aki/UI/UIResources/Common/Atlas/Num/Roman/RomanB/SP_RomanA0{0}.SP_RomanA0{1}";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClicked)) };
	}

	public override void Refresh(IDropCatchRoleItemData data, bool isSelected, int gridIndex)
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			return;
		}
		CfgId = data.RoleCfgId;
		BookCfgId = data.BookCfgId;
		IsUnlock = data.IsUnlock;
		SetToggleSelect(isSelected);
		Nullable dropCatchRoleById = DropCatchConfig.Instance.GetDropCatchRoleById(CfgId);
		if (dropCatchRoleById.HasValue)
		{
			UUITexture? texture = GetTexture(2);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(IsUnlock);
			}
			UUITexture? texture2 = GetTexture(3);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(!IsUnlock);
			}
			DropCatchRole value;
			if (IsUnlock)
			{
				value = dropCatchRoleById.Value;
				SetTextureByPath(value.RoleTexturePath, GetTexture(2));
				UUIText? text = GetText(1);
				if (text != null)
				{
					value = dropCatchRoleById.Value;
					text.ShowTextNew(value.Name);
				}
			}
			else
			{
				value = dropCatchRoleById.Value;
				SetTextureByPath(value.SilhouettePath, GetTexture(6));
				UUIText? text2 = GetText(1);
				if (text2 != null)
				{
					text2.ShowTextNew("CoinCatch_Character_UnlockName");
				}
			}
		}
		string text3 = (gridIndex + 1).ToString();
		SetSpriteByPath(StringUtils.Format("/Game/Aki/UI/UIResources/Common/Atlas/Num/Roman/RomanB/SP_RomanA0{0}.SP_RomanA0{1}", new string[2] { text3, text3 }), GetSprite(4), setSize: false);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!IsUnlock);
		}
		bool uIActive = IsUnlock && DropCatchActivityController.Instance.IsNewRoleClicked(CfgId);
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive);
		}
	}

	public void SetClickCallback(Action<int, int> callback)
	{
		ClickCallback = callback;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleSelect(select: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleSelect(select: false);
	}

	private void OnClicked(EToggleState state)
	{
		if (IsUnlock)
		{
			DropCatchActivityController.Instance.SetNewRoleClicked(CfgId);
			bool uIActive = DropCatchActivityController.Instance.IsNewRoleClicked(CfgId);
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
		}
		ClickCallback?.Invoke(BookCfgId, GridIndex);
	}

	public void SetToggleSelect(bool select)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(select ? 1 : 0), false, false, false);
		}
	}
}
