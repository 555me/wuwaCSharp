using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.ChessGameplay.StackableChess;

public class StackableChessboardPoint : ChessboardPoint
{
	private StackableChessItem? HeadItem;

	private StackableChessItem? TailItem;

	private int Length;

	public override (Vector, Rotator) GetMoveLocationAndRotator(bool rotationIsForward = true)
	{
		Vector val = TailItem?.GetStackableLocation();
		Rotator val2 = TailItem?.GetStackableRotator(rotationIsForward);
		if (val == null || val2 == null)
		{
			return base.GetMoveLocationAndRotator(rotationIsForward);
		}
		return (val, val2);
	}

	public override void ItemEnter(ChessItem chessItem)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (!(chessItem is StackableChessItem stackableChessItem))
		{
			return;
		}
		int num = 1;
		stackableChessItem.SetCurrentPoint(this);
		StackableChessItem tailItem = stackableChessItem;
		for (StackableChessItem nextItem = stackableChessItem.GetNextItem(); nextItem != null; nextItem = nextItem.GetNextItem())
		{
			if (hashSet.Contains(nextItem.GetId()))
			{
				Log.Instance.Error((ELogModule)263, (ELogAuthor)49, "ItemEnter 发生循环，数据错误", default(ReadOnlySpan<(string, object)>));
				break;
			}
			num++;
			nextItem.SetCurrentPoint(this);
			tailItem = nextItem;
			hashSet.Add(nextItem.GetId());
		}
		if (TailItem != null)
		{
			TailItem.SetNextItem(stackableChessItem);
			TailItem = tailItem;
		}
		else
		{
			HeadItem = stackableChessItem;
			TailItem = tailItem;
		}
		Length += num;
	}

	public override void ItemLeave(ChessItem chessItem)
	{
		if (!(chessItem is StackableChessItem stackableChessItem))
		{
			return;
		}
		if (stackableChessItem == HeadItem)
		{
			HeadItem = null;
			TailItem = null;
			Length = 0;
			return;
		}
		StackableChessItem tailItem = null;
		int i = 0;
		StackableChessItem stackableChessItem2 = HeadItem;
		for (; i < Length; i++)
		{
			if (stackableChessItem2 == stackableChessItem)
			{
				break;
			}
			tailItem = stackableChessItem2;
			stackableChessItem2 = stackableChessItem2?.GetNextItem();
		}
		if (i != Length)
		{
			TailItem = tailItem;
			TailItem?.SetNextItem(null);
			Length = i;
		}
	}

	public override void ChangeItemToMaxPriority(ChessItem chessItem)
	{
		if (Length <= 1 || HeadItem == null || TailItem == null || !(chessItem is StackableChessItem stackableChessItem))
		{
			return;
		}
		int id = stackableChessItem.GetId();
		if (id == TailItem.GetId())
		{
			return;
		}
		StackableChessItem nextItem = stackableChessItem.GetNextItem();
		if (nextItem == null)
		{
			return;
		}
		Vector pointLocation = GetPointLocation();
		Rotator pointRotator = GetPointRotator(stackableChessItem.RotationIsForward());
		if (id == HeadItem.GetId())
		{
			stackableChessItem.SetNextItem(null);
			Vector stackableLocation = TailItem.GetStackableLocation();
			stackableChessItem.Teleport((stackableLocation != null) ? stackableLocation : pointLocation, pointRotator);
			TailItem.SetNextItem(stackableChessItem);
			TailItem = stackableChessItem;
			nextItem.Teleport(pointLocation, pointRotator);
			HeadItem = nextItem;
			return;
		}
		int i = 0;
		StackableChessItem stackableChessItem2 = HeadItem;
		for (; i < Length; i++)
		{
			StackableChessItem nextItem2 = stackableChessItem2.GetNextItem();
			if (nextItem2 == null)
			{
				return;
			}
			if (nextItem2.GetId() == id)
			{
				break;
			}
			stackableChessItem2 = nextItem2;
		}
		stackableChessItem2.SetNextItem(null);
		stackableChessItem.SetNextItem(null);
		Vector stackableLocation2 = TailItem.GetStackableLocation();
		stackableChessItem.Teleport((stackableLocation2 != null) ? stackableLocation2 : pointLocation, pointRotator);
		TailItem.SetNextItem(stackableChessItem);
		TailItem = stackableChessItem;
		Vector stackableLocation3 = stackableChessItem2.GetStackableLocation();
		nextItem.Teleport((stackableLocation3 != null) ? stackableLocation3 : pointLocation, pointRotator);
		stackableChessItem2.SetNextItem(nextItem);
	}

	public override int ComparePriority(ChessItem a, ChessItem b)
	{
		int id = a.GetId();
		int id2 = b.GetId();
		int num = 0;
		StackableChessItem stackableChessItem = HeadItem;
		while (stackableChessItem != null && num < Length)
		{
			int id3 = stackableChessItem.GetId();
			if (id3 == id)
			{
				return 1;
			}
			if (id3 == id2)
			{
				return -1;
			}
			stackableChessItem = stackableChessItem.GetNextItem();
			num++;
		}
		return 0;
	}

	public bool HasItem()
	{
		return Length > 0;
	}

	public StackableChessItem? FindPreviousItem(StackableChessItem targetItem)
	{
		if (HeadItem == null || targetItem == HeadItem)
		{
			return null;
		}
		for (StackableChessItem stackableChessItem = HeadItem; stackableChessItem != null; stackableChessItem = stackableChessItem.GetNextItem())
		{
			if (stackableChessItem.GetNextItem() == targetItem)
			{
				return stackableChessItem;
			}
		}
		return null;
	}

	public StackableChessItem? GetHeadItem()
	{
		return HeadItem;
	}
}
