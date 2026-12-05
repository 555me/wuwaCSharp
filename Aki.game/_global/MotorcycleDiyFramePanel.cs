using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleDiyFramePanel : UiPanelBase
{
	private class EMotorFrameComponent
	{
		public const int BtnEnter = 0;

		public const int TxtTitle = 1;

		public const int TexIconBig = 2;

		public const int TexIconSmall = 3;

		public const int NewItem = 4;

		public const int LockItem = 5;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnEnterClick)) };
	}

	protected override void OnStart()
	{
		SetEditable(isEditable: true);
	}

	public void Refresh(int frameId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(frameId);
		if (motorFrameConfig.HasValue)
		{
			MotorFrame value = motorFrameConfig.Value;
			SetTextureByPath(value.ModelIconPath, GetTexture(2));
			GetItem(4).SetUIActive(MotorcycleDiyModel.Instance.RedDotHasNewFrameVisible());
		}
	}

	public void SetEditable(bool isEditable)
	{
		GetItem(5).SetUIActive(!isEditable);
		((UUIItem)GetTexture(2)).SetUIActive(isEditable);
		((UUIItem)GetTexture(3)).SetUIActive(isEditable);
	}

	private void OnBtnEnterClick()
	{
		MotorcycleDiyModel.Instance.ResetSelectedItemInfo();
		OpenMotorcycleDiyRootViewData param = new OpenMotorcycleDiyRootViewData
		{
			OpenTabView = EUiTabViewName.MotorcycleDiyFrameTabView,
			PartTabIndex = 1,
			IsNeedResetMotor = true
		};
		UiManager.Instance.OpenView(EUiViewName.MotorcycleDiyRootView, param);
	}
}
