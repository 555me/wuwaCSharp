using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhotoLightItem : GridProxyAbstract<PhotoLight>
{
	private enum EComponents
	{
		ToggleItem,
		ItemNormalState,
		ItemContent,
		TextureBg,
		TextTitle,
		SpriteRedDot,
		ItemLockPanel
	}

	private PhotoLight Data;

	public Action<int> OnLightClick = (int gridIndex) =>
	{
	};

	private bool IsUnlock = true;

	private readonly PhotoUnlockAnimPlayer UnlockAnimPlayer = new PhotoUnlockAnimPlayer();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClick)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
	}

	public override void Refresh(PhotoLight data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		bool isDefault = data.IsDefault;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(isDefault);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!isDefault);
		}
		if (!isDefault)
		{
			bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female;
			SetTextureByPath(flag ? data.IconFemale : data.IconMale, GetTexture(3));
			LguiUtil.Instance.SetLocalTextNew(GetText(4), data.Name.ToString());
		}
		IsUnlock = PhotoUnlockAnimPlayer.IsUnlockByItem(data.RelativeItem);
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(!IsUnlock);
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		SetToggleState(isSelected, fireEvent: false);
		UnlockAnimPlayer.TryPlay(RootItem, data.RelativeItem);
	}

	private void SetToggleState(bool isSelect, bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelect ? 1 : 0), fireEvent, false, false);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(isSelect: true, fireEvent);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(isSelect: false, fireEvent);
	}

	public override object GetKey(PhotoLight data, int displayIndex)
	{
		return data.Id;
	}

	protected override void OnBeforeDestroy()
	{
		UnlockAnimPlayer.Clear();
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state != 1)
		{
			return;
		}
		if (!IsUnlock)
		{
			SetToggleState(isSelect: false, fireEvent: false);
			if (Data.RelativeItem != 0)
			{
				ItemController.Instance.OpenItemTipsByItemId(Data.RelativeItem);
			}
		}
		else
		{
			OnLightClick(GridIndex);
		}
	}
}
