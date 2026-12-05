using System;
using Aki.Protocol;
using CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryPickupBoxData : HonamiStoryBackpackData
{
	private const int PICKUP_EXTRA_ROW = 3;

	public void ShaveCapacity()
	{
		int num = 0;
		foreach (HonamiStoryItemDataBase item in ItemList)
		{
			num = Math.Max(num, (int)Math.Floor((double)item.GetPosition() / (double)Width) + item.GetGridHeight());
		}
		int capacity = HonamiStoryModel.Instance.GetBackPackData(2).GetCapacity();
		int num2 = (num + 3) * Width + capacity;
		int capacity2 = GetCapacity();
		if (num2 < capacity2)
		{
			for (int i = num2; i < capacity2; i++)
			{
				EmptyGridSet.Remove(i);
			}
		}
		else
		{
			for (int j = capacity2; j < num2; j++)
			{
				EmptyGridSet.Add(j);
			}
		}
		SetCapacity((num + 3) * Width + capacity);
	}

	public override bool PushItemData(HonamiStoryItemDataBase itemData)
	{
		itemData.SetBackpackWidth(Width);
		IHonamiStoryAvailablePosInfo honamiStoryAvailablePosInfo = HonamiStoryUtil.FindFirstAvailablePosition(EmptyGridSet, itemData, Width);
		if (honamiStoryAvailablePosInfo.Position == -1)
		{
			int num = itemData.GetGridHeight() + 1;
			int capacity = GetCapacity();
			SetCapacity(capacity + num * GetWidthCount());
			for (int i = capacity; i < GetCapacity(); i++)
			{
				EmptyGridSet.Add(i);
			}
			honamiStoryAvailablePosInfo = HonamiStoryUtil.FindFirstAvailablePosition(EmptyGridSet, itemData, Width);
		}
		HonamiStoryPosInfo val = HonamiStoryPosInfo.Create();
		val.Position = honamiStoryAvailablePosInfo.Position;
		val.IsCross = honamiStoryAvailablePosInfo.IsCross;
		itemData.UpdatePositionInfo(val);
		RefreshItemMapByAddItem(itemData);
		return true;
	}
}
