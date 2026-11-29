using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MotorcycleDiyPresetDecorationItem : GridProxyAbstract<MotorcycleDiyEditStickerDecoItemData>
{
	private class EDecorationItemComponent
	{
		public const int TogItem = 0;

		public const int TexIcon = 1;

		public const int EmptyItem = 2;

		public const int TexIconPart = 3;

		public const int NoneItem = 4;

		public const int SprQuality = 5;

		public const int ChangeTagItem = 6;
	}

	private MotorcycleDiyEditStickerDecoItemData? Data;

	public Action<MotorcycleDiyEditStickerDecoItemData>? OnClickToggleBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickItem)) };
	}

	public void SetEnableClick(bool isEnable)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)((!isEnable) ? 2 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	public override void Refresh(MotorcycleDiyEditStickerDecoItemData data, bool isSelected, int gridIndex)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		UUITexture texture = GetTexture(1);
		UUITexture texture2 = GetTexture(3);
		UUIItem item = GetItem(2);
		UUIItem item2 = GetItem(4);
		UUISprite sprite = GetSprite(5);
		UUIItem? item3 = GetItem(6);
		extendToggle.SetToggleState((EToggleState)2, false, false, false);
		((UUIItem)texture).SetUIActive(false);
		item.SetUIActive(false);
		item2.SetUIActive(false);
		((UUIItem)sprite).SetUIActive(false);
		item3.SetUIActive(data.HasChange);
		Nullable motorDecorationPartConfig = MotorDiyConfig.Instance.GetMotorDecorationPartConfig(data.Part);
		if (!motorDecorationPartConfig.HasValue)
		{
			return;
		}
		MotorDecorationsPart value = motorDecorationPartConfig.Value;
		SetTextureByPath(value.Icon, texture2);
		if (data.ItemId <= 0)
		{
			item2.SetUIActive(true);
			return;
		}
		Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(data.ItemId);
		if (motorDecorationConfig.HasValue)
		{
			MotorDecorations value2 = motorDecorationConfig.Value;
			int qualityId = value2.QualityId;
			Nullable motorQualityConfig = MotorDiyConfig.Instance.GetMotorQualityConfig(qualityId);
			if (motorQualityConfig.HasValue)
			{
				((UUIItem)texture).SetUIActive(true);
				((UUIItem)sprite).SetUIActive(true);
				MotorQuality value3 = motorQualityConfig.Value;
				SetSpriteByPath(value3.Path, sprite, setSize: false);
				value2 = motorDecorationConfig.Value;
				SetTextureByPath(value2.DecorationsIconPath, texture);
			}
		}
	}

	private void OnClickItem(EToggleState state)
	{
		if (Data != null)
		{
			OnClickToggleBack?.Invoke(Data);
		}
	}
}
