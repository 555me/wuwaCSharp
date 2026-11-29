using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhotoFilterSetItem : GridProxyAbstract<FilterSetting>
{
	private enum EComponents
	{
		ToggleItem,
		ItemNormalState,
		ItemContent,
		TextureBg,
		TextTitle,
		BtnEditHold,
		SpriteRedDot
	}

	private FilterSetting Data;

	public Action<FilterSetting> OnFilterClick = (FilterSetting data) =>
	{
	};

	public Action<FilterSetting> OnEditClick = (FilterSetting data) =>
	{
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action<EToggleState>(OnToggleClick)),
			(5, new Action(OnEditHoldClick))
		};
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
	}

	public override void Refresh(FilterSetting data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		SetTextureByPath(data.SpritePath, GetTexture(3));
		LguiUtil.Instance.SetLocalTextNew(GetText(4), data.NameTextId);
		RefreshRedDot(data);
		SetEditBtnActive(isSelected);
		SetToggleState(isSelected, fireEvent: false);
	}

	public void SetToggleState(bool isSelect, bool fireEvent)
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
		SetEditBtnActive(active: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(isSelect: false, fireEvent);
		SetEditBtnActive(active: false);
	}

	public override object GetKey(FilterSetting data, int displayIndex)
	{
		return data.Id;
	}

	private void RefreshRedDot(FilterSetting data)
	{
		bool uIActive = MenuModel.Instance.FilterChangedMap.TryGetValue(data.Id, out var value) & value;
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(uIActive);
		}
	}

	private void SetEditBtnActive(bool active)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(active);
			}
		}
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			OnFilterClick(Data);
		}
	}

	private void OnEditHoldClick()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		OnEditClick(Data);
	}
}
