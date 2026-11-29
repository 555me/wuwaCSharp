using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhotoCameraTempItem : GridProxyAbstract<PhotoTemplate>
{
	private enum EComponents
	{
		ToggleItem,
		ItemNormalState,
		ItemTemp,
		TextureBg
	}

	public Action<int> OnTemplateClick = (int gridIndex) =>
	{
	};

	private PhotoMainViewModel ViewModel;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleStateChanged)) };
	}

	public void SetViewModel(PhotoMainViewModel viewModel)
	{
		ViewModel = viewModel;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
		PhotoMainViewModel viewModel = ViewModel;
		viewModel.OnSwitchingModeChanged = (Action<bool>)Delegate.Combine(viewModel.OnSwitchingModeChanged, new Action<bool>(OnSwitchingModeChanged));
		ApplyInteractive();
	}

	protected override void OnBeforeDestroy()
	{
		PhotoMainViewModel viewModel = ViewModel;
		viewModel.OnSwitchingModeChanged = (Action<bool>)Delegate.Remove(viewModel.OnSwitchingModeChanged, new Action<bool>(OnSwitchingModeChanged));
	}

	private void OnSwitchingModeChanged(bool switching)
	{
		ApplyInteractive();
	}

	public override void Refresh(PhotoTemplate data, bool isSelected, int gridIndex)
	{
		SetToggleSelected(isSelected);
		if (data.IsDefault)
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			return;
		}
		UUIItem? item3 = GetItem(1);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIItem? item4 = GetItem(2);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female;
		SetTextureByPath(flag ? data.TextureFemale : data.TextureMale, GetTexture(3));
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleSelected(isSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleSelected(isSelected: false);
	}

	private void ApplyInteractive()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(!ViewModel.IsSwitchingMode);
		}
	}

	private void SetToggleSelected(bool isSelected)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	public override object GetKey(PhotoTemplate data, int displayIndex)
	{
		return data.Id;
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnTemplateClick(GridIndex);
		}
	}
}
