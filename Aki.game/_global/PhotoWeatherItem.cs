using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhotoWeatherItem : GridProxyAbstract<PhotoWeatherData>
{
	private enum EComponents
	{
		ToggleItem,
		ItemNormalPanel,
		ItemWeatherPanel,
		TextName,
		SpriteIcon,
		SpriteRedDot,
		ItemLockState
	}

	private PhotoWeatherData Data;

	public Action<int> OnWeatherClick = (int gridIndex) =>
	{
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClick)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
	}

	public override void Refresh(PhotoWeatherData data, bool isSelected, int gridIndex)
	{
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
			SetSpriteByPath(data.Icon, GetSprite(4), setSize: false);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), data.Name.ToString());
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		SetToggleState(isSelected, fireEvent: false);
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

	public override object GetKey(PhotoWeatherData data, int displayIndex)
	{
		return data.IsDefault ? (-1) : data.WeatherId;
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnWeatherClick(GridIndex);
		}
	}
}
