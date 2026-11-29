using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleDiyOutlookBoxItem : GridProxyAbstract<MotorcycleDiyOutlookBoxItemData>
{
	private class EOutlookBoxItemComponent
	{
		public const int TogItem = 0;

		public const int TexIcon = 1;

		public const int ItemEmpty = 2;

		public const int TexPart = 3;

		public const int ItemNone = 4;

		public const int SprQuality = 5;
	}

	private MotorcycleDiyOutlookBoxItemData? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	public override void Refresh(MotorcycleDiyOutlookBoxItemData data, bool isSelected, int gridIndex)
	{
		if (data != null)
		{
			GetItem(4).SetUIActive(false);
			Data = data;
			switch (Data.OutlookType)
			{
			case EOutlookType.Sticker:
				RefreshStickerPartBoxItem();
				break;
			case EOutlookType.Decoration:
				RefreshDecorationPartBoxItem();
				break;
			case EOutlookType.None:
			case EOutlookType.Frame:
				break;
			}
		}
	}

	private void RefreshStickerPartBoxItem()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorStickerPartConfig = MotorDiyConfig.Instance.GetMotorStickerPartConfig(Data.JumpIndex + 1);
		if (!motorStickerPartConfig.HasValue)
		{
			return;
		}
		bool flag = Data.ItemId == 0;
		MotorStickerPart value = motorStickerPartConfig.Value;
		SetTextureByPath(value.Icon, GetTexture(3));
		((UUIItem)GetSprite(5)).SetUIActive(false);
		GetItem(2).SetUIActive(flag);
		((UUIItem)GetTexture(1)).SetUIActive(!flag);
		if (flag)
		{
			return;
		}
		int? num = MotorcycleDiyModel.Instance.GetEquippedStickerId(Data.JumpIndex + 1);
		if (!num.HasValue || num.Value <= 0)
		{
			return;
		}
		Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(num.Value);
		if (motorStickerConfig.HasValue)
		{
			MotorDiyConfig instance = MotorDiyConfig.Instance;
			MotorSticker value2 = motorStickerConfig.Value;
			Nullable motorQualityConfig = instance.GetMotorQualityConfig(value2.QualityId);
			if (motorQualityConfig.HasValue)
			{
				((UUIItem)GetSprite(5)).SetUIActive(true);
				MotorQuality value3 = motorQualityConfig.Value;
				SetSpriteByPath(value3.Path, GetSprite(5), setSize: false);
				value2 = motorStickerConfig.Value;
				SetTextureByPath(value2.StickerIconPath, GetTexture(1));
			}
		}
	}

	private void RefreshDecorationPartBoxItem()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorDecorationPartConfig = MotorDiyConfig.Instance.GetMotorDecorationPartConfig(Data.JumpIndex + 1);
		if (!motorDecorationPartConfig.HasValue)
		{
			return;
		}
		bool flag = Data.ItemId == 0;
		MotorDecorationsPart value = motorDecorationPartConfig.Value;
		SetTextureByPath(value.Icon, GetTexture(3));
		((UUIItem)GetSprite(5)).SetUIActive(false);
		GetItem(2).SetUIActive(flag);
		((UUIItem)GetTexture(1)).SetUIActive(!flag);
		if (flag)
		{
			return;
		}
		int? num = MotorcycleDiyModel.Instance.GetEquippedDecorationId(Data.JumpIndex + 1);
		if (!num.HasValue || num.Value <= 0)
		{
			return;
		}
		Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(num.Value);
		if (motorDecorationConfig.HasValue)
		{
			MotorDiyConfig instance = MotorDiyConfig.Instance;
			MotorDecorations value2 = motorDecorationConfig.Value;
			Nullable motorQualityConfig = instance.GetMotorQualityConfig(value2.QualityId);
			if (motorQualityConfig.HasValue)
			{
				((UUIItem)GetSprite(5)).SetUIActive(true);
				MotorQuality value3 = motorQualityConfig.Value;
				SetSpriteByPath(value3.Path, GetSprite(5), setSize: false);
				value2 = motorDecorationConfig.Value;
				SetTextureByPath(value2.DecorationsIconPath, GetTexture(1));
			}
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (Data != null && Data.JumpIndex != -1)
		{
			switch (Data.OutlookType)
			{
			case EOutlookType.Frame:
				OnClickFrameToggle();
				break;
			case EOutlookType.Sticker:
				OnClickStickerToggle(Data.JumpIndex);
				break;
			case EOutlookType.Decoration:
				OnClickDecorationToggle(Data.JumpIndex);
				break;
			case EOutlookType.None:
				break;
			}
		}
	}

	private void OnClickFrameToggle()
	{
		OpenMotorcycleDiyRootViewData param = new OpenMotorcycleDiyRootViewData
		{
			OpenTabView = EUiTabViewName.MotorcycleDiyFrameTabView,
			IsNeedResetMotor = true
		};
		UiManager.Instance.OpenView(EUiViewName.MotorcycleDiyRootView, param);
	}

	private void OnClickStickerToggle(int index)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		OpenMotorcycleDiyRootViewData param = new OpenMotorcycleDiyRootViewData
		{
			OpenTabView = EUiTabViewName.MotorcycleDiyStickerTabView,
			PartTabIndex = index + 1,
			IsNeedResetMotor = true
		};
		UiManager.Instance.OpenView(EUiViewName.MotorcycleDiyRootView, param);
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	private void OnClickDecorationToggle(int index)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		OpenMotorcycleDiyRootViewData param = new OpenMotorcycleDiyRootViewData
		{
			OpenTabView = EUiTabViewName.MotorcycleDiyDecorationTabView,
			PartTabIndex = index + 1,
			IsNeedResetMotor = true
		};
		UiManager.Instance.OpenView(EUiViewName.MotorcycleDiyRootView, param);
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}
}
