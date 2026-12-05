using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class MotorcycleDiyPartTabItem : CommonTabItemBase
{
	private class EMotorDiyPartTabItemComponent
	{
		public const int TexIcon = 0;

		public const int TogItem = 1;

		public const int RedDotItem = 2;

		public const int NewItem = 3;

		public const int LineItem = 4;

		public const int PreviewItem = 5;

		public const int PresetChangeItem = 6;
	}

	private ERedDotName? RedDotName;

	private int TypePart;

	private ERedDotName? PreviewRedDotName;

	private int PreviewTypePart;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIExtendToggle)),
			(0, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnClickToggle)) };
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		bool flag = (int)toggleState == 1;
		ChangeTabIcon((int)toggleState == 1);
		if (flag)
		{
			SelectedCallBack?.Invoke(GridIndex);
		}
	}

	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (!(data is MotorcycleDiyPartTabItemData { OutlookType: var outlookType, PartId: var partId } motorcycleDiyPartTabItemData))
		{
			return;
		}
		string text = null;
		switch (outlookType)
		{
		case EOutlookType.Sticker:
		{
			Nullable motorStickerPartConfig = MotorDiyConfig.Instance.GetMotorStickerPartConfig(partId);
			if (motorStickerPartConfig.HasValue)
			{
				MotorStickerPart value2 = motorStickerPartConfig.Value;
				text = value2.Icon;
			}
			break;
		}
		case EOutlookType.Decoration:
		{
			Nullable motorDecorationPartConfig = MotorDiyConfig.Instance.GetMotorDecorationPartConfig(partId);
			if (motorDecorationPartConfig.HasValue)
			{
				MotorDecorationsPart value = motorDecorationPartConfig.Value;
				text = value.Icon;
			}
			break;
		}
		}
		if (text != null)
		{
			SetTextureByPath(text, GetTexture(0));
		}
		GetItem(4).SetUIActive(motorcycleDiyPartTabItemData.IsShowLine);
		SetPresetRedDotVisible(isVisible: false);
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
	}

	protected override void OnSetToggleState(EToggleState state, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		GetExtendToggle(1).SetToggleStateForce(state, bFire, false, false);
		ChangeTabIcon((int)state == 1);
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(1);
	}

	private void ChangeTabIcon(bool selected)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (!(CurrentData is MotorcycleDiyPartTabItemData { OutlookType: var outlookType, PartId: var partId }))
		{
			return;
		}
		string text = null;
		switch (outlookType)
		{
		case EOutlookType.Sticker:
		{
			Nullable motorStickerPartConfig = MotorDiyConfig.Instance.GetMotorStickerPartConfig(partId);
			if (motorStickerPartConfig.HasValue)
			{
				MotorStickerPart value2;
				string text3;
				if (!selected)
				{
					value2 = motorStickerPartConfig.Value;
					text3 = value2.Icon;
				}
				else
				{
					value2 = motorStickerPartConfig.Value;
					text3 = value2.IconSelect;
				}
				text = text3;
			}
			break;
		}
		case EOutlookType.Decoration:
		{
			Nullable motorDecorationPartConfig = MotorDiyConfig.Instance.GetMotorDecorationPartConfig(partId);
			if (motorDecorationPartConfig.HasValue)
			{
				MotorDecorationsPart value;
				string text2;
				if (!selected)
				{
					value = motorDecorationPartConfig.Value;
					text2 = value.Icon;
				}
				else
				{
					value = motorDecorationPartConfig.Value;
					text2 = value.IconSelect;
				}
				text = text2;
			}
			break;
		}
		}
		if (text != null)
		{
			SetTextureByPath(text, GetTexture(0));
		}
	}

	public void BindRedDot(ERedDotName redDotName, int typePart)
	{
		UnBindRedDot();
		UUIItem item = GetItem(3);
		RedDotName = redDotName;
		TypePart = typePart;
		RedDotController.Instance.BindRedDot(redDotName, item, null, typePart);
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, GetItem(3), TypePart);
			RedDotName = null;
			TypePart = 0;
		}
	}

	public void BindPreviewRedDot(ERedDotName redDotName, int typePart)
	{
		UnBindPreviewRedDot();
		UUIItem item = GetItem(5);
		PreviewRedDotName = redDotName;
		PreviewTypePart = typePart;
		RedDotController.Instance.BindRedDot(redDotName, item, null, typePart);
	}

	public void UnBindPreviewRedDot()
	{
		if (PreviewRedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(PreviewRedDotName.Value, GetItem(5), PreviewTypePart);
			PreviewRedDotName = null;
			PreviewTypePart = 0;
		}
	}

	public void SetPreviewRedDotVisible(bool isVisible)
	{
		GetItem(5).SetUIActive(isVisible);
	}

	public void SetPresetRedDotVisible(bool isVisible)
	{
		GetItem(6).SetUIActive(isVisible);
	}
}
