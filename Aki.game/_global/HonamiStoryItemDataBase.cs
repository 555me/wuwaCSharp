using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryItemDataBase : IHonamiStoryGridItemData
{
	private int IncId;

	private int ItemId;

	private EHonamiStoryItemType ItemType = EHonamiStoryItemType.Normal;

	protected int Position;

	protected int QualityId = -1;

	protected int SubType = -1;

	protected int SellPrice = -1;

	protected bool IsCross;

	protected bool OldCross;

	protected bool IsDragCross;

	protected List<int> FillPositionList = new List<int>();

	protected int BackpackWidth;

	protected int FuncValue;

	protected bool IsSelected;

	protected int BaseWidth = -1;

	protected int BaseHeight = -1;

	protected bool IsNewInBackpack;

	public virtual void Init(HonamiStoryItemInfo itemInfo)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		IncId = itemInfo.IncrId;
		ItemId = itemInfo.HonamiStoryItemId;
		FuncValue = itemInfo.FuncValue;
		Nullable baseConfig = GetBaseConfig(ItemId);
		HonamiStoryItem value = baseConfig.Value;
		ItemType = (EHonamiStoryItemType)value.ItemType;
	}

	public bool IsLock()
	{
		return (FuncValue & 1) > 0;
	}

	public void SetIsLock(bool value)
	{
		if (value)
		{
			FuncValue |= 1;
		}
		else
		{
			FuncValue &= -2;
		}
	}

	public Nullable GetBaseConfig(int id)
	{
		return HonamiStoryConfig.Instance.GetHonamiStoryItem(ItemId);
	}

	public void UpdatePositionInfo(HonamiStoryPosInfo? posInfo)
	{
		if (posInfo == null)
		{
			Position = -1;
			IsCross = false;
			IsDragCross = false;
			FillPositionList.Clear();
		}
		else
		{
			Position = posInfo.Position;
			IsCross = posInfo.IsCross;
			IsDragCross = IsCross;
			FillPositionList.Clear();
		}
	}

	private void InitGridFillPositionList()
	{
		FillPositionList = GetGridFillPositionByPosition(Position, IsCross);
	}

	public void SetBackpackWidth(int width)
	{
		BackpackWidth = width;
	}

	public int GetItemId()
	{
		return ItemId;
	}

	public int GetIncId()
	{
		return IncId;
	}

	public string GetName()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryItem value = GetBaseConfig(ItemId).Value;
		return value.Name;
	}

	public int GetQuality()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (QualityId == -1)
		{
			Nullable baseConfig = GetBaseConfig(ItemId);
			HonamiStoryItem value = baseConfig.Value;
			QualityId = value.QualityId;
		}
		return QualityId;
	}

	public Nullable GetQualityConfig()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable baseConfig = GetBaseConfig(ItemId);
		HonamiStoryConfig instance = HonamiStoryConfig.Instance;
		HonamiStoryItem value = baseConfig.Value;
		return instance.GetHonamiStoryQuality(value.QualityId);
	}

	public string GetDesc()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryItem value = GetBaseConfig(ItemId).Value;
		return value.AttributesDescription;
	}

	public EHonamiStoryItemType GetItemType()
	{
		return ItemType;
	}

	public int GetSellPrice()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (SellPrice == -1)
		{
			Nullable baseConfig = GetBaseConfig(ItemId);
			HonamiStoryItem value = baseConfig.Value;
			SellPrice = value.SellPrice;
		}
		return SellPrice;
	}

	public string GetItemTypeText()
	{
		if (HonamiStoryDefine.Instance.honamiItemTypeMap.TryGetValue(ItemType, out string value))
		{
			return value;
		}
		return "";
	}

	public int GetSubType()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (SubType == -1)
		{
			Nullable baseConfig = GetBaseConfig(ItemId);
			HonamiStoryItem value = baseConfig.Value;
			SubType = value.SubType;
		}
		return SubType;
	}

	public int GetPosition()
	{
		return Position;
	}

	public bool GetIsCross()
	{
		return IsCross;
	}

	public bool GetIsDragCross()
	{
		return IsDragCross;
	}

	public void SetIsDragCross(bool value)
	{
		IsDragCross = value;
	}

	public bool GetOldCross()
	{
		return OldCross;
	}

	public void SetOldCross(bool value)
	{
		OldCross = value;
	}

	public int GetGridHeight()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (BaseWidth == -1 || BaseHeight == -1)
		{
			Nullable baseConfig = GetBaseConfig(ItemId);
			HonamiStoryItem value = baseConfig.Value;
			BaseWidth = value.GridOccupy(0);
			value = baseConfig.Value;
			BaseHeight = value.GridOccupy(1);
		}
		if (!IsCross)
		{
			return BaseHeight;
		}
		return BaseWidth;
	}

	public int GetGridWidth()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (BaseWidth == -1 || BaseHeight == -1)
		{
			Nullable baseConfig = GetBaseConfig(ItemId);
			HonamiStoryItem value = baseConfig.Value;
			BaseWidth = value.GridOccupy(0);
			value = baseConfig.Value;
			BaseHeight = value.GridOccupy(1);
		}
		if (!IsCross)
		{
			return BaseWidth;
		}
		return BaseHeight;
	}

	public int GetBaseGridHeight(bool isCross)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (BaseWidth == -1 || BaseHeight == -1)
		{
			Nullable baseConfig = GetBaseConfig(ItemId);
			HonamiStoryItem value = baseConfig.Value;
			BaseWidth = value.GridOccupy(0);
			value = baseConfig.Value;
			BaseHeight = value.GridOccupy(1);
		}
		if (!isCross)
		{
			return BaseHeight;
		}
		return BaseWidth;
	}

	public int GetBaseGridWidth(bool isCross)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (BaseWidth == -1 || BaseHeight == -1)
		{
			Nullable baseConfig = GetBaseConfig(ItemId);
			HonamiStoryItem value = baseConfig.Value;
			BaseWidth = value.GridOccupy(0);
			value = baseConfig.Value;
			BaseHeight = value.GridOccupy(1);
		}
		if (!isCross)
		{
			return BaseWidth;
		}
		return BaseHeight;
	}

	public int GetRow()
	{
		return (int)Math.Floor((double)GetPosition() / (double)BackpackWidth);
	}

	public int GetColumn()
	{
		return GetPosition() % BackpackWidth;
	}

	public List<int> GetGridFillPositionList()
	{
		if (FillPositionList.Count <= 0)
		{
			InitGridFillPositionList();
		}
		return FillPositionList;
	}

	public List<int> GetGridFillPositionByPosition(int position, bool isCross)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < GetBaseGridWidth(isCross); i++)
		{
			for (int j = 0; j < GetBaseGridHeight(isCross); j++)
			{
				list.Add(position + i + j * BackpackWidth);
			}
		}
		return list;
	}

	public string GetIconTexture()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryItem value = GetBaseConfig(ItemId).Value;
		return value.Icon;
	}

	public string GetIconBackpack()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryItem value = GetBaseConfig(ItemId).Value;
		return value.IconBackpack;
	}

	public bool GetIsSelected()
	{
		return IsSelected;
	}

	public void SetIsSelected(bool value)
	{
		IsSelected = value;
	}

	public bool GetNewInBackpack()
	{
		return IsNewInBackpack;
	}

	public void SetNewInBackpack(bool value)
	{
		IsNewInBackpack = value;
	}

	public int GetTransPosIndex(int oldIndex)
	{
		bool isDragCross = IsDragCross;
		int num = (int)Math.Floor((double)oldIndex / (double)GetBaseGridHeight(isDragCross));
		return oldIndex % GetBaseGridHeight(isDragCross) * GetBaseGridWidth(isDragCross) + num;
	}
}
