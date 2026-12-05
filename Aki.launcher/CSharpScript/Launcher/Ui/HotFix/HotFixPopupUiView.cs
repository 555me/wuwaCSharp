using System;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixPopupUiView : LaunchComponentsAction
{
	private static class EComponents
	{
		public const int BtnMask = 0;

		public const int BtnRoot = 1;

		public const int BtnBack = 2;

		public const int CostItem = 3;

		public const int TxtTitle = 4;

		public const int LeftBtnItem = 5;

		public const int RightBtnItem = 6;

		public const int MiddleBtnItem = 7;

		public const int TxtContent = 8;

		public const int ToggleUploadLog = 9;

		public const int ToggleText = 10;
	}

	protected override void OnStart()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		AttachElement<HotFixBtnUiItem>(5);
		AttachElement<HotFixBtnUiItem>(6);
		AttachElement<HotFixBtnUiItem>(7);
		UUIExtendToggle extendToggle = GetExtendToggle(9);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
		}
		HotFixManager.SetLocalText(GetText(10), "PrefabTextItem_136241376_Text");
	}

	public void SetConfirmationTitle(string tableId)
	{
		HotFixManager.SetLocalText(GetText(4), tableId);
	}

	public void SetConfirmationContent(string tableId, params string[] args)
	{
		HotFixManager.SetLocalText(GetText(8), tableId, args);
	}

	public void SetConfirmationLeftButtonCallBack(Action callback)
	{
		GetElement<HotFixBtnUiItem>(5).BindClickCallback(callback);
	}

	public void SetConfirmationRightButtonCallBack(Action callback)
	{
		GetElement<HotFixBtnUiItem>(6).BindClickCallback(callback);
	}

	public void SetConfirmationMiddleButtonCallBack(Action callback)
	{
		GetElement<HotFixBtnUiItem>(7).BindClickCallback(callback);
	}

	public void SetConfirmationCloseButtonCallBack(Action callback)
	{
		((FScriptDelegate)GetButton(2).OnClickCallBack).Unbind();
		GetButton(2).OnClickCallBack.Bind(callback);
	}

	public void SetConfirmationLeftButtonText(string? tableId)
	{
		GetElement<HotFixBtnUiItem>(5).SetText(tableId);
	}

	public void SetConfirmationRightButtonText(string? tableId)
	{
		GetElement<HotFixBtnUiItem>(6).SetText(tableId);
	}

	public void SetConfirmationMiddleButtonText(string? tableId)
	{
		GetElement<HotFixBtnUiItem>(7).SetText(tableId);
	}

	public void SetConfirmationLeftButtonActive(bool value)
	{
		GetElement<HotFixBtnUiItem>(5).SetActive(value);
	}

	public void SetConfirmationRightButtonActive(bool value)
	{
		GetElement<HotFixBtnUiItem>(6).SetActive(value);
	}

	public void SetConfirmationMiddleButtonActive(bool value)
	{
		GetElement<HotFixBtnUiItem>(7).SetActive(value);
	}

	public void SetConfirmationCloseButtonActive(bool value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(value);
	}

	public void SetUploadLogToggleActive(bool active)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(9);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(active);
		}
	}

	public bool GetUploadLogToggleOn()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		UUIExtendToggle extendToggle = GetExtendToggle(9);
		if (extendToggle == null)
		{
			return false;
		}
		return (int)extendToggle.GetToggleState() == 1;
	}
}
