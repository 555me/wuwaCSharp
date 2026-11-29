using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeEntryGridItem : MediumItemGrid, ISyncGridProxy<RoverlikeGainEntry>, ISyncGridProxy
{
	public RoverlikeGainEntry? CollectData;

	public Action<RoverlikeGainEntry, int>? OnClickCb;

	public Func<RoverlikeGainEntry, int, bool>? IsGridSelected;

	public Func<int, int>? GetSlotId;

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
		if (IsEmptyEntry(data))
		{
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
			{
				Data = data,
				IsQualityHidden = true
			};
			FillEmptyGridParams(propMediumItemGrid);
			Apply(propMediumItemGrid);
		}
		else
		{
			PropMediumItemGrid propMediumItemGrid2 = new PropMediumItemGrid
			{
				Data = data
			};
			FillGridParams(propMediumItemGrid2, data);
			Apply(propMediumItemGrid2);
		}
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

	private bool IsEmptyEntry(RoverlikeGainEntry data)
	{
		return data.ConfigId <= 0;
	}

	private void FillEmptyGridParams(PropMediumItemGrid params_)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = RoverlikeActivityController.Instance?.GetCurrentActivityData()?.GetParamConfig();
		if (!val.HasValue)
		{
			return;
		}
		RoverRogueActivity value = val.Value;
		int num = GetSlotId?.Invoke(GridIndex) ?? 0;
		if (num == 0)
		{
			return;
		}
		string slotName = GetSlotName(value, num);
		if (!string.IsNullOrEmpty(slotName))
		{
			params_.BottomTextId = slotName;
		}
		string slotEmptyIconPath = GetSlotEmptyIconPath(value, num);
		if (!string.IsNullOrEmpty(slotEmptyIconPath))
		{
			if (slotEmptyIconPath.Contains("Atlas"))
			{
				params_.SpriteIconPath = slotEmptyIconPath;
			}
			else
			{
				params_.IconPath = slotEmptyIconPath;
			}
		}
	}

	private string? GetSlotName(RoverRogueActivity activityConfig, int slotId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < activityConfig.SlotNameLength; i++)
		{
			Nullable val = activityConfig.SlotName(i);
			if (val.HasValue)
			{
				DicIntString val2 = val.GetValueOrDefault();
				if (val2.Key == slotId)
				{
					val2 = val.Value;
					return val2.Value;
				}
			}
		}
		return null;
	}

	private string? GetSlotEmptyIconPath(RoverRogueActivity activityConfig, int slotId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < activityConfig.SlotEmptyIconLength; i++)
		{
			Nullable val = activityConfig.SlotEmptyIcon(i);
			if (val.HasValue)
			{
				DicIntString val2 = val.GetValueOrDefault();
				if (val2.Key == slotId)
				{
					val2 = val.Value;
					return val2.Value;
				}
			}
		}
		return null;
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
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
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
					params_.RoundCount = data.ItemRemainingRooms;
					params_.IsDisable = data.ItemRemainingRooms == 0;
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
