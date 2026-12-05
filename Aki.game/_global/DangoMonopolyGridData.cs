using System;
using System.Diagnostics;
using Aki.Config;

public class DangoMonopolyGridData
{
	public int Id;

	public int GroupId;

	public int Index;

	public int AddPropertyId;

	public int RemovePropertyId;

	public int[] GridInfo = Array.Empty<int>();

	public EDangoMonopolyGridType GridType;

	public int DangoId;

	public int ItemId;

	public int ItemCount;

	public DangoMonopolyBoardData BelongBoard;

	public int MoveFinishBuffId;

	public static DangoMonopolyGridData Create(DangoMonopolyGrid config, int index, DangoMonopolyBoardData board)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		DangoMonopolyGridData dangoMonopolyGridData = new DangoMonopolyGridData(config.GridId, index, board);
		dangoMonopolyGridData.Init(config);
		return dangoMonopolyGridData;
	}

	private DangoMonopolyGridData(int id, int index, DangoMonopolyBoardData board)
	{
		Id = id;
		Index = index;
		BelongBoard = board;
	}

	private void Init(DangoMonopolyGrid config)
	{
		GroupId = config.GridGroupId;
		AddPropertyId = config.AddPropertyId;
		RemovePropertyId = config.RemovePropertyId;
		GridInfo = config.GridInfo();
		if (GridInfo.Length != 0)
		{
			GridType = (EDangoMonopolyGridType)GridInfo[0];
			switch (GridType)
			{
			case EDangoMonopolyGridType.Dango:
				DangoId = ((GridInfo.Length > 1) ? GridInfo[1] : 0);
				break;
			case EDangoMonopolyGridType.Item:
				ItemId = ((GridInfo.Length > 1) ? GridInfo[1] : 0);
				ItemCount = ((GridInfo.Length > 2) ? GridInfo[2] : 0);
				break;
			case EDangoMonopolyGridType.Empty:
				break;
			}
		}
	}

	public bool IsGreaterIndex(int index)
	{
		return Index > index;
	}

	public bool IsEqualIndex(int index)
	{
		return Index == index;
	}

	public bool IsLessIndex(int index)
	{
		return Index < index;
	}

	public bool IsExistDango()
	{
		return GridType == EDangoMonopolyGridType.Dango;
	}

	public bool IsExistItem()
	{
		return GridType == EDangoMonopolyGridType.Item;
	}

	public bool IsExistEmpty()
	{
		return GridType == EDangoMonopolyGridType.Empty;
	}

	public int GetPosition()
	{
		return Index + 1;
	}

	public DangoData? GetDangoData()
	{
		if (IsExistDango())
		{
			return DangoManager.Instance.GetDangoData(DangoId);
		}
		return null;
	}

	public Nullable GetAddPropertyConfig()
	{
		if (AddPropertyId != 0)
		{
			return ActivityDangoMonopolyConfig.Instance?.GetProperty(AddPropertyId);
		}
		return null;
	}

	public EDangoMonopolyBuffType GetAddPropertyType()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable addPropertyConfig = GetAddPropertyConfig();
		if (!addPropertyConfig.HasValue)
		{
			return EDangoMonopolyBuffType.None;
		}
		DangoMonopolyProperty value = addPropertyConfig.Value;
		return (EDangoMonopolyBuffType)value.PropertyInfo()[0];
	}

	public bool IsAddPropertyType(EDangoMonopolyBuffType buffType)
	{
		return GetAddPropertyType() == buffType;
	}

	public bool PropertyIsDouble()
	{
		return IsAddPropertyType(EDangoMonopolyBuffType.RewardDouble);
	}

	public bool IsFinish()
	{
		return BelongBoard.GetFinishGridNum() >= GetPosition();
	}

	public bool IsActiveDouble()
	{
		DangoMonopolyGridData firstDoubleGrid = BelongBoard.GetFirstDoubleGrid();
		if (firstDoubleGrid == null)
		{
			return false;
		}
		if (IsLessIndex(firstDoubleGrid.Index))
		{
			return false;
		}
		if (!firstDoubleGrid.IsFinish())
		{
			return false;
		}
		return true;
	}

	public int GetDangoRunningGridId()
	{
		if (!IsExistDango())
		{
			return Id;
		}
		if (!IsFinish())
		{
			return Id;
		}
		return BelongBoard.GetCurrentGridData()?.Id ?? Id;
	}

	public void UpdateMoveFinishBuffId(int id)
	{
		MoveFinishBuffId = id;
	}

	public bool IsNeedTriggerBuff()
	{
		return GetFireBuffId() > 0;
	}

	public int GetFireBuffId()
	{
		if (MoveFinishBuffId != 0)
		{
			return MoveFinishBuffId;
		}
		if (AddPropertyId != 0)
		{
			return AddPropertyId;
		}
		return 0;
	}

	[Conditional("DEBUG")]
	public void LogInfo()
	{
	}
}
