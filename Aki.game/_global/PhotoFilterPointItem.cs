using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhotoFilterPointItem : UiPanelBase
{
	private enum EComponents
	{
		TextureFilter,
		TexturePointSele,
		ItemUpLeft,
		ItemUpRight,
		ItemDownLeft,
		ItemDownRight,
		TextNum,
		BtnReset,
		TextTitle
	}

	private FilterSettingViewModel? ViewModel;

	private bool IsPointSubTab;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnResetClick)) };
	}

	public void SetViewModel(FilterSettingViewModel? viewModel)
	{
		ViewModel = viewModel;
	}

	protected override void OnStart()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel != null)
		{
			FilterSettingViewModel? viewModel = ViewModel;
			UUIItem? item = GetItem(2);
			viewModel.UpLeftPos = ((item != null) ? new Nullable(((USceneComponent)item).K2_GetComponentLocation()) : ((Nullable)null));
			FilterSettingViewModel? viewModel2 = ViewModel;
			UUIItem? item2 = GetItem(3);
			viewModel2.UpRightPos = ((item2 != null) ? new Nullable(((USceneComponent)item2).K2_GetComponentLocation()) : ((Nullable)null));
			FilterSettingViewModel? viewModel3 = ViewModel;
			UUIItem? item3 = GetItem(4);
			viewModel3.DownLeftPos = ((item3 != null) ? new Nullable(((USceneComponent)item3).K2_GetComponentLocation()) : ((Nullable)null));
		}
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetRaycastTarget(true);
		}
		RefreshResetBtn();
		BindAxes();
	}

	private void BindAxes()
	{
		InputDistributeController instance = InputDistributeController.Instance;
		instance.BindAxis("UiMoveForward", OnInputUiMoveForward);
		instance.BindAxis("UiMoveRight", OnInputUiMoveRight);
	}

	public void OnPointTick(float delta)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		ViewModel.OnPadChangeStop?.Invoke();
		if (LguiEventSystemManager.Instance.GetNowHitComponentName() == "TexFilter")
		{
			ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
			if (pointerEventData != null)
			{
				EPointerEventType eventType = ((ULGUIBaseEventData)pointerEventData).eventType;
				if ((int)eventType == 3 || eventType - 5 <= 1)
				{
					FVector worldPointInPlane = pointerEventData.GetWorldPointInPlane();
					ViewModel.HorizontalReal = worldPointInPlane.X;
					ViewModel.VerticalReal = worldPointInPlane.Z;
					ViewModel.OnPadChanged?.Invoke();
				}
			}
		}
		if (!ViewModel.IsDirty)
		{
			return;
		}
		if (ViewModel.IsPropertyDirty(4) || ViewModel.IsPropertyDirty(8))
		{
			UUITexture? texture = GetTexture(1);
			if (texture != null)
			{
				FVector val = new FVector(MathUtils.Instance.Lerp(ViewModel.UpLeftPos?.X ?? 0f, ViewModel.UpRightPos?.X ?? 0f, ViewModel.HorizontalNormalized), 0f, MathUtils.Instance.Lerp(ViewModel.DownLeftPos?.Z ?? 0f, ViewModel.UpLeftPos?.Z ?? 0f, ViewModel.VerticalNormalized));
				((UUIItem)texture).SetUIWorldLocation(ref val);
			}
			LguiUtil.Instance.TrySetLocalTextNew(GetText(6), ViewModel.CoordinateTextId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { ViewModel.HorizontalString, ViewModel.VerticalString }));
			RefreshResetBtn();
		}
		if (ViewModel.IsPropertyDirty(64) && !ViewModel.IsHideByPad)
		{
			AudioSystem.Instance.PostEvent("play_ui_ia_com_click_small");
		}
		if (ViewModel.IsPropertyDirty(32))
		{
			TrySetTextureByPath(ViewModel.FilterPadTexturePath, GetTexture(0));
		}
		if (ViewModel.IsPropertyDirty(16))
		{
			RefreshTitle();
		}
		ViewModel.CleanDirty();
	}

	protected override void OnBeforeDestroy()
	{
		UnBindAxes();
	}

	private void UnBindAxes()
	{
		InputDistributeController instance = InputDistributeController.Instance;
		instance.UnBindAxis("UiMoveForward", OnInputUiMoveForward);
		instance.UnBindAxis("UiMoveRight", OnInputUiMoveRight);
	}

	private bool IsFilterNavigationFocused()
	{
		if (!IsPointSubTab)
		{
			return false;
		}
		return UiNavigationNewController.Instance.GetCurrentNavigationFocusListener()?.GetNavigationGroup()?.GroupName == "GroupFilter";
	}

	private void OnInputUiMoveForward(string axisName, float value, InputIdentification _)
	{
		if (IsFilterNavigationFocused())
		{
			ViewModel?.OnInputUiMoveForward?.Invoke(axisName, value);
		}
	}

	private void OnInputUiMoveRight(string axisName, float value, InputIdentification _)
	{
		if (IsFilterNavigationFocused())
		{
			ViewModel?.OnInputUiMoveRight?.Invoke(axisName, value);
		}
	}

	public void SetPointSubTabActive(bool isPoint)
	{
		IsPointSubTab = isPoint;
	}

	public void RefreshTitle()
	{
		if (ViewModel?.FilterNameTextId != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(8), ViewModel.FilterNameTextId);
		}
	}

	private void OnResetClick()
	{
		ViewModel?.OnResetPointClick?.Invoke();
		RefreshResetBtn();
	}

	public void RefreshResetBtn()
	{
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(FilterSettingController.Instance.IsFilterPointChanged());
		}
	}
}
