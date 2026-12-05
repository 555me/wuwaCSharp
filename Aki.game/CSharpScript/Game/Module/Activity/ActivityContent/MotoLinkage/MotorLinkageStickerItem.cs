using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage;

public class MotorLinkageStickerItem : UiPanelBase
{
	private int StickerId;

	public Action? ClickToggleCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	public void Refresh(int stickerId)
	{
		StickerId = stickerId;
		bool uIActive = IsReceived();
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	public bool IsReceived()
	{
		return ActivityMotorLinkageController.Instance.ActivityData.IsStickerReceived(StickerId);
	}

	public void SetToggleSelect(bool isSelected, bool? fireEvent = null)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), fireEvent == true, false, false);
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		if (StickerId != 0)
		{
			ClickToggleCallback?.Invoke();
		}
	}
}
