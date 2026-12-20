using System;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.WorldMap;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class TeleportMarkItem : ConfigMarkItem
{
	public bool IsDirty;

	public override bool IsFogUnlock
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			MapMark value = MarkConfig.Value;
			if (value.ObjectType == 6)
			{
				if (IsLocked)
				{
					return base.IsFogUnlock;
				}
				return true;
			}
			return base.IsFogUnlock;
		}
	}

	public override string IconPath
	{
		get
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			MapMark value;
			if (!IsLocked)
			{
				value = MarkConfig.Value;
				return value.UnlockMarkPic;
			}
			value = MarkConfig.Value;
			return value.LockMarkPic;
		}
		set
		{
		}
	}

	public override bool IsGamePlayFinishWithReward => false;

	public bool IsActivity
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			MapMark value = MarkConfig.Value;
			if (value.ObjectType == 13)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsDungeonEntrance
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			MapMark value = MarkConfig.Value;
			if (value.RelativeType != 2)
			{
				return InstanceDungeonEntranceConfig.Instance.CheckMarkIdLinkDungeonEntrance(MarkConfigId);
			}
			return true;
		}
	}

	public bool IsTowerEntrance => InstanceDungeonEntranceConfig.Instance.CheckMarkIdIsTowerEntrance(MarkConfigId);

	public bool IsRoguelike => InstanceDungeonEntranceConfig.Instance.CheckMarkIdIsRoguelike(MarkConfigId);

	public bool IsWeeklyRogue
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			Nullable dungeonConfig = WorldMapConfig.Instance.GetDungeonConfig(MarkConfigId);
			if (!dungeonConfig.HasValue)
			{
				return false;
			}
			InstanceDungeon value = dungeonConfig.Value;
			return value.InstSubType == 29;
		}
	}

	public bool IsRogueRes => InstanceDungeonEntranceConfig.Instance.CheckMarkIdIsRogueRes(MarkConfigId);

	public bool IsShipTowerEntrance => InstanceDungeonEntranceConfig.Instance.CheckMarkIdIsShipTowerEntrance(MarkConfigId);

	public bool IsWheelTowerEntrance => InstanceDungeonEntranceConfig.Instance.CheckMarkIdIsWheelTower(MarkConfigId);

	public TeleportMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.TeleportMarkItemView;
	}

	protected override TeleportMarkItemView CreateView()
	{
		return new TeleportMarkItemView(this);
	}

	public override bool IsMultiMap()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		MapMark value = MarkConfig.Value;
		return value.MultiMapFloorId != 0;
	}

	public override int GetMultiMapId()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		MapMark value = MarkConfig.Value;
		return value.MultiMapFloorId;
	}

	public override ESecondaryPanel GetSecondaryUiType()
	{
		if (IsActivity)
		{
			return base.GetSecondaryUiType();
		}
		if (IsDungeonEntrance)
		{
			if (IsTowerEntrance)
			{
				return ESecondaryPanel.TowerEntrancePanel;
			}
			if (IsRoguelike)
			{
				return ESecondaryPanel.RoguelikePanel;
			}
			if (IsWeeklyRogue)
			{
				return ESecondaryPanel.WeeklyRoguePanel;
			}
			if (IsRogueRes)
			{
				return ESecondaryPanel.RogueResPanel;
			}
			if (IsShipTowerEntrance)
			{
				return ESecondaryPanel.ShipTowerEntrancePanel;
			}
			if (IsWheelTowerEntrance)
			{
				return ESecondaryPanel.WheelTowerEntrancePanel;
			}
			return ESecondaryPanel.InstanceDungeonEntrancePanel;
		}
		return ESecondaryPanel.TeleportPanel;
	}
}
