using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeOutsideEntryGridItem : MediumItemGrid, ISyncGridProxy<RoverlikeGainEntry>, ISyncGridProxy
{
	public RoverlikeGainEntry? CollectData;

	public Action<RoverlikeGainEntry, int>? OnClickCb;

	public Func<RoverlikeGainEntry, int, bool>? IsGridSelected;

	public Func<RoverlikeGainEntry, int, bool>? GetLockState;

	public int GridIndex { get; set; }

	protected override void OnStart()
	{
		GetItemGridExtendToggle().bLockStateOnSelect = true;
		BindOnExtendToggleStateChanged(OnToggleStateChanged);
		SetUseFixedAsync(bUseFixedAsync: true);
	}

	public void Refresh(RoverlikeGainEntry data)
	{
		CollectData = data;
		bool value = GetLockState?.Invoke(data, GridIndex) ?? false;
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data,
			IsLockVisible = value,
			IsDisable = value
		};
		FillGridParams(propMediumItemGrid, data);
		Apply(propMediumItemGrid);
		bool toggleStateInternal = IsGridSelected?.Invoke(data, GridIndex) ?? false;
		SetToggleStateInternal(toggleStateInternal);
	}

	void ISyncGridProxy.Refresh(object data)
	{
		Refresh((RoverlikeGainEntry)data);
	}

	void ISyncGridProxy.CreateByActor(AActor actor)
	{
		CreateByActor(actor);
	}

	void ISyncGridProxy.CreateThenShowByActor(AActor actor)
	{
		CreateThenShowByActor(actor);
	}

	public void Clear()
	{
		CollectData = null;
	}

	public void SetToggleStateInternal(bool selected)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(selected ? 1 : 0);
		GetItemGridExtendToggle().SetToggleState(val, false, false, false);
	}

	private void FillGridParams(PropMediumItemGrid params_, RoverlikeGainEntry data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected I4, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		RoverRogueGainDataType type = data.Type;
		RoverRogueQuality value2;
		switch (type - 1)
		{
		case 0:
		{
			Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(data.ConfigId);
			if (blessConfig.HasValue)
			{
				RoverlikeConfig instance2 = RoverlikeConfig.Instance;
				RoverRogueBless value4 = blessConfig.Value;
				Nullable qualityConfig2 = instance2.GetQualityConfig(value4.Quality);
				if (qualityConfig2.HasValue)
				{
					value4 = blessConfig.Value;
					params_.SpriteIconPath = value4.Icon;
					value4 = blessConfig.Value;
					params_.BottomTextId = value4.Name;
					value2 = qualityConfig2.Value;
					params_.QualityIcon = value2.ItemGridSprite;
				}
			}
			break;
		}
		case 1:
		{
			Nullable roleEnhanceConfig = RoverlikeConfig.Instance.GetRoleEnhanceConfig(data.ConfigId);
			if (roleEnhanceConfig.HasValue)
			{
				RoverRogueRoleEnhance value3 = roleEnhanceConfig.Value;
				params_.SpriteIconPath = value3.Icon;
				value3 = roleEnhanceConfig.Value;
				params_.BottomTextId = value3.Name;
				params_.IsQualityHidden = true;
			}
			break;
		}
		case 3:
		{
			Nullable itemConfig = RoverlikeConfig.Instance.GetItemConfig(data.ConfigId);
			if (itemConfig.HasValue)
			{
				RoverlikeConfig instance = RoverlikeConfig.Instance;
				RoverRogueItem value = itemConfig.Value;
				Nullable qualityConfig = instance.GetQualityConfig(value.Quality);
				if (qualityConfig.HasValue)
				{
					value = itemConfig.Value;
					params_.BottomTextId = value.Name;
					value = itemConfig.Value;
					params_.IconPath = value.Icon;
					value2 = qualityConfig.Value;
					params_.QualityIcon = value2.ItemGridSprite;
				}
			}
			break;
		}
		case 2:
			break;
		}
	}

	private void OnToggleStateChanged(MediumItemGridExtendCallback parameters)
	{
		if (CollectData != null)
		{
			OnClickCb?.Invoke(CollectData, GridIndex);
		}
	}
}
