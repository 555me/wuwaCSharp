using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhotoMontageItem : GridProxyAbstract<PhotoMontageItemData>
{
	private enum EComponents
	{
		Toggle,
		SpriteIcon,
		TextName,
		TextCondition,
		ItemLock
	}

	public Action<int> OnMontageClick = (int gridIndex) =>
	{
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClick)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
	}

	public override void Refresh(PhotoMontageItemData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.Name);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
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

	public override object GetKey(PhotoMontageItemData data, int displayIndex)
	{
		return data.Id;
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnMontageClick(GridIndex);
		}
	}
}
