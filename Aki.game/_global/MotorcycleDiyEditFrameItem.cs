using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MotorcycleDiyEditFrameItem : GridProxyAbstract<MotorcycleDiyEditFrameItemData>
{
	private class EEditFrameItemComponent
	{
		public const int TogFrame = 0;

		public const int TexIcon = 1;

		public const int TexQuality1 = 2;

		public const int TexQuality2 = 3;

		public const int PnlSelect = 4;

		public const int Pnllock = 5;

		public const int NewItem = 6;

		public const int BanItem = 7;

		public const int PreviewItem = 8;
	}

	private int FrameId;

	public Action<int, UUIExtendToggle, UUIItem>? OnClickToggleBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickItem)) };
	}

	public override void Refresh(MotorcycleDiyEditFrameItemData data, bool isSelected, int gridIndex)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		FrameId = data.ItemId;
		UUITexture texture = GetTexture(1);
		UUITexture texture2 = GetTexture(2);
		UUITexture texture3 = GetTexture(3);
		UUIItem? item = GetItem(4);
		UUIItem? item2 = GetItem(5);
		UUIItem item3 = GetItem(6);
		UUIItem item4 = GetItem(7);
		UUIItem? item5 = GetItem(8);
		item3.SetUIActive(false);
		item4.SetUIActive(false);
		item5.SetUIActive(false);
		item2.SetUIActive(false);
		bool flag = MotorcycleDiyModel.Instance.GetSelectedFrameId() == data.ItemId;
		item.SetUIActive(flag);
		if (MotorcycleDiyModel.Instance.GetFrameState(data.ItemId) == EOutLookState.IsBan)
		{
			item4.SetUIActive(true);
		}
		Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(data.ItemId);
		if (motorFrameConfig.HasValue)
		{
			MotorDiyConfig instance = MotorDiyConfig.Instance;
			MotorFrame value = motorFrameConfig.Value;
			Nullable motorQualityConfig = instance.GetMotorQualityConfig(value.QualityId);
			if (motorQualityConfig.HasValue)
			{
				value = motorFrameConfig.Value;
				SetTextureByPath(value.ModelIconPath, texture);
				MotorQuality value2 = motorQualityConfig.Value;
				SetTextureByPath(value2.FramePath, texture2);
				value2 = motorQualityConfig.Value;
				SetTextureByPath(value2.FrameShinePath, texture3);
				EToggleState val = (EToggleState)(flag ? 1 : 0);
				GetExtendToggle(0).SetToggleState(val, false, false, false);
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		OnClickItem((EToggleState)1);
	}

	private void OnClickItem(EToggleState toggleState)
	{
		if (FrameId != 0)
		{
			OnClickToggleBack?.Invoke(FrameId, GetExtendToggle(0), GetItem(6));
		}
	}
}
