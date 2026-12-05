using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardItemBlockData
{
	private List<List<int>> TempPosData = new List<List<int>>();

	public FishingItemRotate Rotate;

	public readonly IPanelPos LeftTopPosInPanel = new PanelPos
	{
		RowIndex = -1,
		ColIndex = -1
	};

	public readonly IPanelPosRange PanelRange = new PanelPosRange
	{
		RowStartIndex = -1,
		RowEndIndex = -1,
		ColStartIndex = -1,
		ColEndIndex = -1
	};

	public readonly IPanelPosRange LastPanelRange = new PanelPosRange
	{
		RowStartIndex = -1,
		RowEndIndex = -1,
		ColStartIndex = -1,
		ColEndIndex = -1
	};

	private readonly Vector2D OriginalPivot;

	private Vector2D TempPivot;

	private readonly Vector2D TempOffset;

	public readonly Vector2D LeftTopAnchorOffset;

	public DockyardItemBlockOriginalData Data;

	private List<List<int>> OriginalPosData => Data.PosDoublyList;

	public DockyardItemBlockData(DockyardItemBlockOriginalData data)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		OriginalPivot = Vector2D.Create();
		TempPivot = Vector2D.Create();
		TempOffset = Vector2D.Create();
		LeftTopAnchorOffset = Vector2D.Create();
		TempPosData = new List<List<int>>(DockyardPanelUtil.RotateOriginalPosData(OriginalPosData, data.Rotate));
		LeftTopPosInPanel.ColIndex = data.PosX;
		LeftTopPosInPanel.RowIndex = data.PosY;
		Rotate = data.Rotate;
		CalculatePanelRange(PanelRange, LeftTopPosInPanel);
		RecordLastPanelRange();
		CalculateOriginalPivot();
	}

	public void RefreshData(DockyardItemBlockOriginalData data)
	{
		Data = data;
	}

	public bool IsInUpOrDown()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if ((int)Rotate != 0)
		{
			return (int)Rotate == 2;
		}
		return true;
	}

	private void CalculateOriginalPivot()
	{
		OriginalPivot.DeepCopy(DockyardPanelUtil.CalculateOriginalPivot(OriginalPosData.Count, OriginalPosData[0].Count));
	}

	private void CalculatePanelRange(IPanelPosRange panelRange, IPanelPos panelPos)
	{
		int num = 0;
		int num2 = 0;
		if (IsInUpOrDown())
		{
			num = OriginalPosData.Count;
			num2 = OriginalPosData[0].Count;
		}
		else
		{
			num = OriginalPosData[0].Count;
			num2 = OriginalPosData.Count;
		}
		panelRange.RowStartIndex = panelPos.RowIndex;
		panelRange.RowEndIndex = panelPos.RowIndex + num - 1;
		panelRange.ColStartIndex = panelPos.ColIndex;
		panelRange.ColEndIndex = panelPos.ColIndex + num2 - 1;
	}

	private int GetLeftTopColIndexInPanel(double positionX, float gridWidth)
	{
		int num = 0;
		if (positionX < 0.0)
		{
			return (Math.Abs(positionX % (double)gridWidth) > (double)(gridWidth * 1f / 2f)) ? ((int)Math.Floor(positionX / (double)gridWidth)) : ((int)Math.Ceiling(positionX / (double)gridWidth));
		}
		return (positionX % (double)gridWidth > (double)(gridWidth * 1f / 2f)) ? ((int)Math.Ceiling(positionX / (double)gridWidth)) : ((int)Math.Floor(positionX / (double)gridWidth));
	}

	private int GetLeftTopRowIndexInPanel(double positionY, float gridWidth)
	{
		int num = 0;
		if (positionY > 0.0)
		{
			return (Math.Abs((0.0 - positionY) % (double)gridWidth) > (double)(gridWidth * 1f / 2f)) ? ((int)Math.Floor((0.0 - positionY) / (double)gridWidth)) : ((int)Math.Ceiling((0.0 - positionY) / (double)gridWidth));
		}
		return ((0.0 - positionY) % (double)gridWidth > (double)(gridWidth * 1f / 2f)) ? ((int)Math.Ceiling((0.0 - positionY) / (double)gridWidth)) : ((int)Math.Floor((0.0 - positionY) / (double)gridWidth));
	}

	private void CalculateLeftTopPosInPanel(Vector2D position, float gridWidth)
	{
		int leftTopColIndexInPanel = GetLeftTopColIndexInPanel(position.X, gridWidth);
		int leftTopRowIndexInPanel = GetLeftTopRowIndexInPanel(position.Y, gridWidth);
		LeftTopPosInPanel.ColIndex = leftTopColIndexInPanel;
		LeftTopPosInPanel.RowIndex = leftTopRowIndexInPanel;
		CalculatePanelRange(PanelRange, LeftTopPosInPanel);
	}

	private void RecordLastPanelRange()
	{
		LastPanelRange.RowStartIndex = PanelRange.RowStartIndex;
		LastPanelRange.RowEndIndex = PanelRange.RowEndIndex;
		LastPanelRange.ColStartIndex = PanelRange.ColStartIndex;
		LastPanelRange.ColEndIndex = PanelRange.ColEndIndex;
	}

	private Vector2D GetCenterPivotByRotate()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		FishingItemRotate rotate = Rotate;
		switch ((int)rotate)
		{
		case 0:
			TempPivot.Set(OriginalPivot.X, OriginalPivot.Y);
			break;
		case 1:
			TempPivot.Set(OriginalPivot.Y, 1.0 - OriginalPivot.X);
			break;
		case 2:
			TempPivot.Set(1.0 - OriginalPivot.X, 1.0 - OriginalPivot.Y);
			break;
		case 3:
			TempPivot.Set(1.0 - OriginalPivot.Y, OriginalPivot.X);
			break;
		}
		return TempPivot;
	}

	public Vector2D GetTopLeftOffsetByRotate()
	{
		TempOffset.Set(0.0, 1.0);
		TempPivot = GetCenterPivotByRotate();
		return TempOffset.SubtractionEqual(TempPivot);
	}

	public void RotateData()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		(TempPosData, Rotate) = DockyardPanelUtil.RotateItemGridData(TempPosData, Rotate);
	}

	public List<List<int>> GetGridDataDoubleList()
	{
		return TempPosData;
	}

	public IEnumerable<IPanelPos> GetPosDataList()
	{
		return Data.PosDataList;
	}

	public float GetRotateValue()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		FishingItemRotate rotate = Rotate;
		return (int)rotate switch
		{
			0 => 0f, 
			1 => -90f, 
			2 => -180f, 
			3 => -270f, 
			_ => 0f, 
		};
	}

	public Vector2D GetOriginalPivot()
	{
		return OriginalPivot;
	}

	public void RefreshLeftTopPosInBackpack(Vector2D anchorOffset, float blockWidth, float blockHeight, float gridWidth)
	{
		Vector2D topLeftOffsetByRotate = GetTopLeftOffsetByRotate();
		if (IsInUpOrDown())
		{
			topLeftOffsetByRotate.X *= (double)blockWidth;
			topLeftOffsetByRotate.Y *= (double)blockHeight;
		}
		else
		{
			topLeftOffsetByRotate.X *= (double)blockHeight;
			topLeftOffsetByRotate.Y *= (double)blockWidth;
		}
		anchorOffset.Addition(topLeftOffsetByRotate, topLeftOffsetByRotate);
		LeftTopAnchorOffset.DeepCopy(topLeftOffsetByRotate);
		RecordLastPanelRange();
		CalculateLeftTopPosInPanel(topLeftOffsetByRotate, gridWidth);
	}

	public IPanelPosRange GetLeftTopPosRangeByLeftTopPos(Vector2D offset, float gridWidth)
	{
		LeftTopAnchorOffset.DeepCopy(offset);
		RecordLastPanelRange();
		CalculateLeftTopPosInPanel(offset, gridWidth);
		return PanelRange;
	}

	public bool IsValidGridPos(int rowIndex, int colIndex)
	{
		int index = rowIndex - LeftTopPosInPanel.RowIndex;
		int index2 = colIndex - LeftTopPosInPanel.ColIndex;
		return TempPosData[index][index2] == 1;
	}

	public Vector2D GetCenterPosInBackpack(int rowStartIndex, int colStartIndex)
	{
		TempPivot = GetCenterPivotByRotate();
		double num = (double)colStartIndex + TempPivot.X * (double)TempPosData[0].Count;
		double num2 = (double)rowStartIndex + (1.0 - TempPivot.Y) * (double)TempPosData.Count;
		return Vector2D.Create(num, num2);
	}
}
