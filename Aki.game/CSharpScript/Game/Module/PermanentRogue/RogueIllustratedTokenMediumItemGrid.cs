using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueIllustratedTokenMediumItemGrid : LoopScrollMediumItemGrid<RogueTokenViewData>
{
	private RogueTokenViewData? TokenViewData;

	private Action<RogueTokenViewData>? OnItemButtonClickedCallback;

	protected override void OnRefresh(RogueTokenViewData data, bool isSelected, int gridIndex)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Invalid comparison between Unknown and I4
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Invalid comparison between Unknown and I4
		TokenViewData = data;
		Nullable config = ConfigRogueResBuffPoolById.GetConfig(data.GetConfigId(), true);
		Nullable config2 = ConfigRogueResCollectionByIdKey.GetConfig(data.GetCollectionIndex(), true);
		ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
		RogueResCollection value = config2.Value;
		SignState collectItemState = instance.GetCollectItemState(value.IdKey);
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data
		};
		int? qualityId;
		RogueResBuffPool valueOrDefault;
		if (!config.HasValue)
		{
			qualityId = null;
		}
		else
		{
			valueOrDefault = config.GetValueOrDefault();
			qualityId = valueOrDefault.Quality;
		}
		propMediumItemGrid.QualityId = qualityId;
		propMediumItemGrid.QualityType = (EQualityIconType)3;
		object bottomTextId;
		if (!config.HasValue)
		{
			bottomTextId = null;
		}
		else
		{
			valueOrDefault = config.GetValueOrDefault();
			bottomTextId = valueOrDefault.BuffName;
		}
		propMediumItemGrid.BottomTextId = (string?)bottomTextId;
		propMediumItemGrid.IsLockVisible = (int)collectItemState == 0;
		propMediumItemGrid.IsRedDotVisible = (int)collectItemState == 1;
		object iconPath;
		if (!config.HasValue)
		{
			iconPath = null;
		}
		else
		{
			valueOrDefault = config.GetValueOrDefault();
			iconPath = valueOrDefault.BuffIcon;
		}
		propMediumItemGrid.IconPath = (string?)iconPath;
		propMediumItemGrid.IsDisable = (int)collectItemState == 0;
		PropMediumItemGrid parameters = propMediumItemGrid;
		Apply(parameters);
		SetSelected(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	public void BindOnItemButtonClickedCallback(Action<RogueTokenViewData> onItemButtonClicked)
	{
		OnItemButtonClickedCallback = onItemButtonClicked;
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		if (OnItemButtonClickedCallback != null)
		{
			OnItemButtonClickedCallback(TokenViewData);
		}
	}
}
