using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MotorcycleDiyEditStickerDecoItem : GridProxyAbstract<MotorcycleDiyEditStickerDecoItemData>
{
	private class EEditStickerDecoItemComponent
	{
		public const int TogItem = 0;

		public const int SprQuality = 1;

		public const int PnlNone = 2;

		public const int TexIcon = 3;

		public const int PnlBan = 4;

		public const int PnlLock = 5;

		public const int PnlSelect = 6;

		public const int NewItem = 7;

		public const int PreviewItem = 8;
	}

	private MotorcycleDiyEditStickerDecoItemData? Data;

	public Action<int, UUIExtendToggle, UUIItem>? OnClickToggleBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickItem)) };
	}

	public override void Refresh(MotorcycleDiyEditStickerDecoItemData data, bool isSelected, int gridIndex)
	{
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			return;
		}
		Data = data;
		UUISprite sprite = GetSprite(1);
		UUIItem item = GetItem(2);
		UUITexture texture = GetTexture(3);
		UUIItem item2 = GetItem(4);
		UUIItem item3 = GetItem(5);
		UUIItem item4 = GetItem(6);
		UUIItem item5 = GetItem(7);
		UUIItem? item6 = GetItem(8);
		((UUIItem)sprite).SetUIActive(false);
		item.SetUIActive(false);
		((UUIItem)texture).SetUIActive(false);
		item2.SetUIActive(false);
		item5.SetUIActive(false);
		item6.SetUIActive(false);
		item3.SetUIActive(false);
		bool flag = (data.IsSticker ? MotorcycleDiyModel.Instance.GetSelectedStickerId(data.Part) : MotorcycleDiyModel.Instance.GetSelectedDecorationId(data.Part)) == data.ItemId;
		item4.SetUIActive(flag);
		if (data.ItemId <= 0)
		{
			string path = (data.IsSticker ? ConfigCommonParamById.GetStringConfig("MotorEmptyStickerIcon") : ConfigCommonParamById.GetStringConfig("MotorEmptyDecorationIcon"));
			item.SetUIActive(true);
			SetTextureByPath(path, texture);
			item3.SetUIActive(false);
		}
		else
		{
			string empty = string.Empty;
			int num = 0;
			if (data.IsSticker)
			{
				Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(data.ItemId);
				if (!motorStickerConfig.HasValue)
				{
					return;
				}
				MotorSticker value = motorStickerConfig.Value;
				empty = value.Icon;
				value = motorStickerConfig.Value;
				num = value.QualityId;
			}
			else
			{
				Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(data.ItemId);
				if (!motorDecorationConfig.HasValue)
				{
					return;
				}
				MotorDecorations value2 = motorDecorationConfig.Value;
				empty = value2.Icon;
				value2 = motorDecorationConfig.Value;
				num = value2.QualityId;
			}
			((UUIItem)sprite).SetUIActive(true);
			((UUIItem)texture).SetUIActive(true);
			SetTextureByPath(empty, texture);
			Nullable motorQualityConfig = MotorDiyConfig.Instance.GetMotorQualityConfig(num);
			if (!motorQualityConfig.HasValue)
			{
				return;
			}
			MotorQuality value3 = motorQualityConfig.Value;
			SetSpriteByPath(value3.Path, sprite, setSize: false);
			if ((data.IsSticker ? MotorcycleDiyModel.Instance.GetStickerState(data.ItemId) : MotorcycleDiyModel.Instance.GetDecorationState(data.ItemId)) == EOutLookState.IsBan)
			{
				item2.SetUIActive(true);
			}
		}
		EToggleState val = (EToggleState)(flag ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		OnClickItem((EToggleState)1);
	}

	private void OnClickItem(EToggleState toggleState)
	{
		if (Data != null)
		{
			OnClickToggleBack?.Invoke(Data.ItemId, GetExtendToggle(0), GetItem(7));
		}
	}
}
