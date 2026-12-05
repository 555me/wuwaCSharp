using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MotorcycleDiyPresetItem : GridProxyAbstract<MotorcycleDiyPresetData>
{
	private class EMotorDiyPresetItemComponent
	{
		public const int TogItem = 0;

		public const int TexIcon = 1;

		public const int TxtName = 2;

		public const int PresetLayout = 3;

		public const int PresetItem = 4;

		public const int ArtTxtCustomId = 5;
	}

	private class EMotorDiyPresetIconComponent
	{
		public const int TexIcon = 0;
	}

	private MotorcycleDiyPresetData? Data;

	public Action<MotorcycleDiyPresetData, int, UUIExtendToggle>? OnClickToggleBack;

	private GenericLayout<MotorcycleDiyPresetIconItem, string>? PresetLayout;

	private int ListIndex = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIArtText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickItem)) };
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(3);
		Func<MotorcycleDiyPresetIconItem> gridProxyCreateFunction = InitPresetIconItem;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		PresetLayout = new GenericLayout<MotorcycleDiyPresetIconItem, string>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private MotorcycleDiyPresetIconItem InitPresetIconItem()
	{
		return new MotorcycleDiyPresetIconItem();
	}

	public override void Refresh(MotorcycleDiyPresetData data, bool isSelected, int gridIndex)
	{
		ListIndex = gridIndex;
		RefreshPresetInfo(data);
	}

	public void RefreshPresetInfo(MotorcycleDiyPresetData data)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		UUIText? text = GetText(2);
		UUIArtText artText = GetArtText(5);
		text.SetText(data.Name, true);
		bool flag = !data.IsCurEquipped;
		int value = ListIndex + 1;
		artText.SetText(flag ? $"0{value}" : "");
		if (data.OfficialId > 0)
		{
			Nullable motorPresetConfig = MotorDiyConfig.Instance.GetMotorPresetConfig(data.OfficialId);
			if (motorPresetConfig.HasValue)
			{
				MotorLoadProject value2 = motorPresetConfig.Value;
				SetTextureByPath(value2.Icon, GetTexture(1));
			}
			PresetLayout?.RefreshByData(new List<string>());
			return;
		}
		Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(data.FrameId);
		if (motorFrameConfig.HasValue)
		{
			MotorFrame value3 = motorFrameConfig.Value;
			SetTextureByPath(value3.PresetIcon, GetTexture(1));
		}
		List<string> list = new List<string>();
		int[] stickerIds = data.StickerIds;
		foreach (int num in stickerIds)
		{
			if (num > 0)
			{
				Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(num);
				if (motorStickerConfig.HasValue)
				{
					MotorSticker value4 = motorStickerConfig.Value;
					list.Add(value4.StickerIconPath);
				}
			}
		}
		stickerIds = data.DecorateIds;
		foreach (int num2 in stickerIds)
		{
			if (num2 > 0)
			{
				Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(num2);
				if (motorDecorationConfig.HasValue)
				{
					MotorDecorations value5 = motorDecorationConfig.Value;
					list.Add(value5.DecorationsIconPath);
				}
			}
		}
		PresetLayout?.RefreshByData(list);
	}

	public override void OnSelected(bool fireEvent)
	{
		OnClickItem((EToggleState)1);
	}

	public void SetToggleState(EToggleState state, bool isFireEvent = true)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState(state, isFireEvent, false, false);
	}

	private void OnClickItem(EToggleState toggleState)
	{
		if (Data != null)
		{
			OnClickToggleBack?.Invoke(Data, ListIndex, GetExtendToggle(0));
		}
	}
}
