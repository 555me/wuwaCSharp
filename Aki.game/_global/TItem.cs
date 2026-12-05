using System;
using CSharpScript.Game.Module.Inventory;

public struct TItem(InventoryDefine.IGetItemData itemData, int count) : IEquatable<TItem>
{
	public InventoryDefine.IGetItemData ItemData = itemData;

	public int Count = count;

	public readonly bool Equals(TItem other)
	{
		if (ItemData.ItemId == other.ItemData.ItemId && ItemData.IncId == other.ItemData.IncId)
		{
			return Count == other.Count;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(ItemData.ItemId, ItemData.IncId, Count);
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is TItem other)
		{
			return Equals(other);
		}
		return false;
	}

	public static bool operator ==(TItem left, TItem right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(TItem left, TItem right)
	{
		return !left.Equals(right);
	}
}
