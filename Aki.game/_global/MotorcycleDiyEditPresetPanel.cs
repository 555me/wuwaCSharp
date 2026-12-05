using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleDiyEditPresetPanel : UiPanelBase
{
	private class EPresetInfoComponent
	{
		public const int PnlFrame = 0;

		public const int TexFramePartIcon = 1;

		public const int PnlFrameTag = 2;

		public const int TexFrameIcon = 3;

		public const int PnlSticker = 4;

		public const int StickerScroll = 5;

		public const int StickerItem = 6;

		public const int PnlDecoration = 7;

		public const int DecorationScroll = 8;

		public const int DecorationItem = 9;
	}

	private GenericScrollViewNew<MotorcycleDiyPresetStickerItem, MotorcycleDiyEditStickerDecoItemData>? StickerScrollView;

	private GenericScrollViewNew<MotorcycleDiyPresetDecorationItem, MotorcycleDiyEditStickerDecoItemData>? DecorateScrollView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIScrollViewWithScrollbarComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIScrollViewWithScrollbarComponent)),
			(9, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		StickerScrollView = new GenericScrollViewNew<MotorcycleDiyPresetStickerItem, MotorcycleDiyEditStickerDecoItemData>(GetScrollViewWithScrollbar(5), InitStickerScrollItem);
		DecorateScrollView = new GenericScrollViewNew<MotorcycleDiyPresetDecorationItem, MotorcycleDiyEditStickerDecoItemData>(GetScrollViewWithScrollbar(8), InitDecorateScrollItem);
	}

	private MotorcycleDiyPresetStickerItem InitStickerScrollItem()
	{
		return new MotorcycleDiyPresetStickerItem
		{
			OnClickToggleBack = OnClickStickerItem
		};
	}

	private MotorcycleDiyPresetDecorationItem InitDecorateScrollItem()
	{
		return new MotorcycleDiyPresetDecorationItem
		{
			OnClickToggleBack = OnClickDecorationItem
		};
	}

	public void Refresh(int selectFrame, List<int> selectStickers, List<int> selectDecorations, MotorcycleDiyPresetData? presetData = null)
	{
		bool isChange = presetData != null && presetData.FrameId != selectFrame;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (presetData != null)
		{
			isChange = presetData.FrameId != selectFrame;
			for (int i = 0; i < presetData.StickerIds.Length; i++)
			{
				int? num = ((i < selectStickers.Count) ? new int?(selectStickers[i]) : ((int?)null));
				if (presetData.StickerIds[i] != num)
				{
					list.Add(i + 1);
				}
			}
			for (int j = 0; j < presetData.DecorateIds.Length; j++)
			{
				int? num2 = ((j < selectDecorations.Count) ? new int?(selectDecorations[j]) : ((int?)null));
				if (presetData.DecorateIds[j] != num2)
				{
					list2.Add(j + 1);
				}
			}
		}
		RefreshFrameList(selectFrame, isChange);
		RefreshStickerList(selectStickers, list);
		RefreshDecorationList(selectDecorations, list2);
	}

	private void RefreshFrameList(int frameId, bool isChange)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (frameId > 0)
		{
			Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(frameId);
			Nullable motorFramePartConfig = MotorDiyConfig.Instance.GetMotorFramePartConfig();
			if (motorFrameConfig.HasValue && motorFramePartConfig.HasValue)
			{
				MotorFramePart value = motorFramePartConfig.Value;
				SetTextureByPath(value.Icon, GetTexture(1));
				MotorFrame value2 = motorFrameConfig.Value;
				SetTextureByPath(value2.ModelIconPath, GetTexture(3));
			}
		}
		GetItem(2).SetUIActive(isChange);
	}

	private void RefreshStickerList(List<int> showStickerIds, List<int> changeParts)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		List<MotorcycleDiyEditStickerDecoItemData> list = new List<MotorcycleDiyEditStickerDecoItemData>();
		Nullable val = null;
		for (int i = 0; i < showStickerIds.Count; i++)
		{
			int num = showStickerIds[i];
			if (num > 0)
			{
				val = MotorDiyConfig.Instance.GetMotorStickerConfig(num);
			}
			MotorcycleDiyEditStickerDecoItemData motorcycleDiyEditStickerDecoItemData = new MotorcycleDiyEditStickerDecoItemData
			{
				Part = i + 1,
				ItemId = num
			};
			int qualityId;
			MotorSticker value;
			if (!val.HasValue)
			{
				qualityId = 0;
			}
			else
			{
				value = val.Value;
				qualityId = value.QualityId;
			}
			motorcycleDiyEditStickerDecoItemData.QualityId = qualityId;
			int sortIndex;
			if (!val.HasValue)
			{
				sortIndex = 0;
			}
			else
			{
				value = val.Value;
				sortIndex = value.SortIndex;
			}
			motorcycleDiyEditStickerDecoItemData.SortIndex = sortIndex;
			motorcycleDiyEditStickerDecoItemData.IsSticker = true;
			motorcycleDiyEditStickerDecoItemData.HasChange = changeParts.Contains(i + 1);
			MotorcycleDiyEditStickerDecoItemData item = motorcycleDiyEditStickerDecoItemData;
			list.Add(item);
		}
		StickerScrollView?.RefreshByData(list, () =>
		{
			List<MotorcycleDiyPresetStickerItem> list2 = StickerScrollView?.GetScrollItemList();
			if (list2 == null)
			{
				return;
			}
			foreach (MotorcycleDiyPresetStickerItem item2 in list2)
			{
				item2.SetEnableClick(isEnable: true);
			}
		});
	}

	private void RefreshDecorationList(List<int> showDecorationIds, List<int> changeParts)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		List<MotorcycleDiyEditStickerDecoItemData> list = new List<MotorcycleDiyEditStickerDecoItemData>();
		Nullable val = null;
		for (int i = 0; i < showDecorationIds.Count; i++)
		{
			int num = showDecorationIds[i];
			if (num > 0)
			{
				val = MotorDiyConfig.Instance.GetMotorDecorationConfig(num);
			}
			MotorcycleDiyEditStickerDecoItemData motorcycleDiyEditStickerDecoItemData = new MotorcycleDiyEditStickerDecoItemData
			{
				Part = i + 1,
				ItemId = num
			};
			int qualityId;
			MotorDecorations value;
			if (!val.HasValue)
			{
				qualityId = 0;
			}
			else
			{
				value = val.Value;
				qualityId = value.QualityId;
			}
			motorcycleDiyEditStickerDecoItemData.QualityId = qualityId;
			int sortIndex;
			if (!val.HasValue)
			{
				sortIndex = 0;
			}
			else
			{
				value = val.Value;
				sortIndex = value.SortIndex;
			}
			motorcycleDiyEditStickerDecoItemData.SortIndex = sortIndex;
			motorcycleDiyEditStickerDecoItemData.IsSticker = false;
			motorcycleDiyEditStickerDecoItemData.HasChange = changeParts.Contains(i + 1);
			MotorcycleDiyEditStickerDecoItemData item = motorcycleDiyEditStickerDecoItemData;
			list.Add(item);
		}
		DecorateScrollView?.RefreshByData(list, () =>
		{
			List<MotorcycleDiyPresetDecorationItem> list2 = DecorateScrollView?.GetScrollItemList();
			if (list2 == null)
			{
				return;
			}
			foreach (MotorcycleDiyPresetDecorationItem item2 in list2)
			{
				item2.SetEnableClick(isEnable: true);
			}
		});
	}

	private void OnClickStickerItem(MotorcycleDiyEditStickerDecoItemData data)
	{
		JumpToEditTab(EUiTabViewName.MotorcycleDiyEditStickerTabView, data.Part);
	}

	private void OnClickDecorationItem(MotorcycleDiyEditStickerDecoItemData data)
	{
		JumpToEditTab(EUiTabViewName.MotorcycleDiyEditDecorationTabView, data.Part);
	}

	private void JumpToEditTab(EUiTabViewName tabViewName, int partTabIndex)
	{
		(UiManager.Instance.GetViewByName(EUiViewName.MotorcycleDiyEditRootView) as MotorcycleDiyEditRootView)?.SwitchToTabPart(tabViewName, partTabIndex);
	}
}
