using System;
using Aki.Config;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeEntrySmallGridItem : LoopScrollSmallItemGrid<IRoverlikeEntrySmallGridData>
{
	private Action<IRoverlikeEntrySmallGridData, int>? OnItemClick;

	public void BindOnItemClick(Action<IRoverlikeEntrySmallGridData, int> callback)
	{
		OnItemClick = callback;
	}

	protected override void OnStart()
	{
	}

	protected override void OnRefresh(IRoverlikeEntrySmallGridData data, bool isSelected, int gridIndex)
	{
		PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid
		{
			Data = data
		};
		FillGridParams(propSmallItemGrid, data);
		Apply(propSmallItemGrid);
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		if (Data is IRoverlikeEntrySmallGridData arg)
		{
			OnItemClick?.Invoke(arg, GridIndex);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, bForce: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	private void FillGridParams(PropSmallItemGrid params_, IRoverlikeEntrySmallGridData data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		RoverRogueGainDataType type = data.Type;
		if ((int)type != 2)
		{
			if ((int)type != 4)
			{
				return;
			}
			Nullable itemConfig = RoverlikeConfig.Instance.GetItemConfig(data.ConfigId);
			if (itemConfig.HasValue)
			{
				RoverlikeConfig instance = RoverlikeConfig.Instance;
				RoverRogueItem value = itemConfig.Value;
				Nullable qualityConfig = instance.GetQualityConfig(value.Quality);
				if (qualityConfig.HasValue)
				{
					value = itemConfig.Value;
					params_.IconPath = value.Icon;
					RoverRogueQuality value2 = qualityConfig.Value;
					params_.QualityIcon = value2.ItemGridSprite;
				}
			}
		}
		else
		{
			Nullable roleEnhanceConfig = RoverlikeConfig.Instance.GetRoleEnhanceConfig(data.ConfigId);
			if (roleEnhanceConfig.HasValue)
			{
				RoverRogueRoleEnhance value3 = roleEnhanceConfig.Value;
				params_.SpriteIconPath = value3.Icon;
				params_.IsQualityHidden = true;
			}
		}
	}
}
