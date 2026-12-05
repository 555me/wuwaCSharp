using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using UnrealEngine;

public class ShipTowerBuffData
{
	public int Id;

	public List<long> BuffIds;

	public int ItemId;

	public int Quality;

	public string ItemNameKey;

	public string ObtainedShowDescKey;

	public string BgDescKey;

	public bool IsSelected;

	private bool Unlimited;

	public int Season;

	public int CanUseCount => TotalUseCount - UsedCount;

	public int CanUseCountNoEdit => TotalUseCount - UsedCountNoEdit;

	public bool IsUnlock => TotalUseCount > 0;

	public int TotalUseCount => InventoryModel.Instance.GetItemCountByConfigId(ItemId);

	public int UsedCount
	{
		get
		{
			IReadOnlyList<ShipTowerStageData> towerStageDataList = ShipTowerModel.Instance.TowerStageDataList;
			if (towerStageDataList.Count != 0)
			{
				ShipTowerStageData shipTowerStageData = towerStageDataList[0];
				if (shipTowerStageData != null && shipTowerStageData.IsHaveProtoData)
				{
					int num = 0;
					{
						foreach (ShipTowerStageData item in towerStageDataList)
						{
							if (item.IsEndLess || !item.IsUnLocked())
							{
								continue;
							}
							foreach (ShipTowerTeamData teamData in item.TeamDataList)
							{
								if (teamData.BuffDataEdit?.Id == Id)
								{
									num++;
								}
							}
						}
						return num;
					}
				}
			}
			return 0;
		}
	}

	public int UsedCountNoEdit
	{
		get
		{
			IReadOnlyList<ShipTowerStageData> towerStageDataList = ShipTowerModel.Instance.TowerStageDataList;
			if (towerStageDataList.Count != 0)
			{
				ShipTowerStageData shipTowerStageData = towerStageDataList[0];
				if (shipTowerStageData != null && shipTowerStageData.IsHaveProtoData)
				{
					int num = 0;
					{
						foreach (ShipTowerStageData item in towerStageDataList)
						{
							if (item.IsEndLess || !item.IsUnLocked())
							{
								continue;
							}
							foreach (ShipTowerTeamData teamData in item.TeamDataList)
							{
								if (teamData.BuffData?.Id == Id)
								{
									num++;
								}
							}
						}
						return num;
					}
				}
			}
			return 0;
		}
	}

	public ShipTowerBuffData()
	{
		BuffIds = new List<long>();
		ItemNameKey = "";
		ObtainedShowDescKey = "";
		BgDescKey = "";
	}

	public void Init(SlashBuffToItem cfg)
	{
		Id = cfg.Id;
		ItemId = cfg.ItemId;
		Unlimited = cfg.Unlimited;
		BuffIds = new List<long>(cfg.BuffIds());
		Season = cfg.Season;
		UpdateItemInfo();
	}

	private void UpdateItemInfo()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ItemConfig.Instance.GetConfig(ItemId);
		if (config.HasValue)
		{
			ItemInfo value = config.Value;
			Quality = value.QualityId;
			value = config.Value;
			ItemNameKey = value.Name;
			value = config.Value;
			ObtainedShowDescKey = value.ObtainedShowDescription;
			value = config.Value;
			BgDescKey = value.BgDescription;
		}
	}

	public void SetSelected(bool isSelected)
	{
		if (isSelected)
		{
			ShipTowerModel.Instance.CurSelectBuffData?.SetSelected(isSelected: false);
			ShipTowerModel.Instance.CurSelectBuffData = this;
		}
		IsSelected = isSelected;
	}

	public void ClearSelected()
	{
		IsSelected = false;
	}

	public string CanUseCountStr(int? stageId = null)
	{
		if (!IsUnlimited(stageId))
		{
			return CanUseCount.ToString();
		}
		return "∞";
	}

	public bool IsUnlimited(int? stageId = null)
	{
		if (Unlimited)
		{
			return true;
		}
		if (stageId.HasValue)
		{
			ShipTowerStageData? stageDataById = ShipTowerModel.Instance.GetStageDataById(stageId.Value);
			if (stageDataById != null && stageDataById.IsEndLess)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsShowNumTextCallback(int? stageId = null)
	{
		return !IsUnlimited(stageId);
	}

	public FColor GetQualityColor()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable qualityConfig = ItemConfig.Instance.GetQualityConfig(Quality);
		if (qualityConfig.HasValue)
		{
			QualityInfo value = qualityConfig.Value;
			return FColor.FromHex(value.DropColor);
		}
		return new FColor();
	}

	public bool IsCanUse(int? stageId = null)
	{
		ShipTowerModel instance = ShipTowerModel.Instance;
		if (instance != null && instance.IsOldSeason(Season))
		{
			return false;
		}
		if (!IsUnlock)
		{
			return false;
		}
		if (IsUnlimited(stageId))
		{
			return true;
		}
		return CanUseCount > 0;
	}

	public string GetQualityTitle()
	{
		return $"GhostShipItemQuality_Text{Quality}";
	}

	public bool IsFirstGet()
	{
		if (!IsUnlock)
		{
			return false;
		}
		if (ShipTowerModel.Instance.PlayerGetBuffSet.Contains(Id))
		{
			return false;
		}
		return true;
	}

	public bool AddToGetState()
	{
		if (!IsFirstGet())
		{
			return false;
		}
		ShipTowerModel.Instance.AddPlayerGetBuff(Id);
		return true;
	}
}
