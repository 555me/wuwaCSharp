using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikePropCardItem : RoverlikeMultiUseGridProxyAbstract<IRoverlikePropItemData>
{
	private class EComponents
	{
		public const int TogItem = 0;

		public const int TexQualityBg = 1;

		public const int TexItemIcon = 2;

		public const int TxtInfo = 3;

		public const int TxtName = 4;

		public const int TxtTipsOutGame = 5;

		public const int TxtTipsRemainRound = 6;

		public const int PanelOutGame = 7;

		public const int PanelTipsActive = 8;

		public const int PanelTipsExpired = 9;
	}

	private IRoverlikePropItemData? CurrentData;

	private Action<IRoverlikePropItemData>? OnItemSelect;

	public void BindOnItemSelect(Action<IRoverlikePropItemData> callback)
	{
		OnItemSelect = callback;
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnTogItemStateChanged));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ITermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(3),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.Roverlike
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
		((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(false);
	}

	public override void Refresh(IRoverlikePropItemData data, bool isSelected, int gridIndex)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		Nullable itemConfig = RoverlikeConfig.Instance.GetItemConfig(data.ConfigId);
		if (!itemConfig.HasValue)
		{
			return;
		}
		RoverlikeConfig instance = RoverlikeConfig.Instance;
		RoverRogueItem value = itemConfig.Value;
		Nullable qualityConfig = instance.GetQualityConfig(value.Quality);
		if (qualityConfig.HasValue)
		{
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(4);
			value = itemConfig.Value;
			instance2.SetLocalTextNew(text, value.Name);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text2 = GetText(3);
			value = itemConfig.Value;
			string desc = value.Desc;
			value = itemConfig.Value;
			instance3.SetLocalTextNew(text2, desc, value.DescParams());
			LguiUtil instance4 = LguiUtil.Instance;
			UUIText? text3 = GetText(5);
			value = itemConfig.Value;
			instance4.SetLocalTextNew(text3, "RoverRogue_ItemDurationOutGame", new _003C_003Ez__ReadOnlySingleElementList<object>(value.RoomPassedRequired));
			value = itemConfig.Value;
			SetTextureShowUntilLoaded(value.Icon, GetTexture(2));
			RoverRogueQuality value2 = qualityConfig.Value;
			SetTextureByPath(value2.ItemCard, GetTexture(1));
			if (data.IsInGame)
			{
				RefreshInGameMode(data);
			}
			else
			{
				RefreshOutGameMode();
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	private void RefreshOutGameMode()
	{
		GetItem(7).SetUIActive(true);
		GetItem(8).SetUIActive(false);
		GetItem(9).SetUIActive(false);
	}

	private void RefreshInGameMode(IRoverlikePropItemData data)
	{
		GetItem(7).SetUIActive(false);
		int num = (RoverlikeModel.Instance.InstanceData?.GetGainByIncId(data.IncId.GetValueOrDefault()))?.ItemRemainingRooms ?? 0;
		bool flag = num <= 0;
		GetItem(8).SetUIActive(!flag);
		GetItem(9).SetUIActive(flag);
		if (!flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(6), "RoverRogue_ItemDurationInGame", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		}
	}

	private void OnTogItemStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && CurrentData != null)
		{
			OnItemSelect?.Invoke(CurrentData);
		}
	}
}
