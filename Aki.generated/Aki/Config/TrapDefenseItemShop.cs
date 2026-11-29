using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TrapDefenseItemShop : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RefreshCount
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BdDrawActionQuantitiesLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ItemInfosLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TieredRefreshPricesLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TrapDefenseItemShop GetRootAsTrapDefenseItemShop(ByteBuffer _bb)
	{
		return GetRootAsTrapDefenseItemShop(_bb, default);
	}

	public static TrapDefenseItemShop GetRootAsTrapDefenseItemShop(ByteBuffer _bb, TrapDefenseItemShop obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TrapDefenseItemShop __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IntArray? BdDrawActionQuantities(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IntArray? ItemInfos(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int TieredRefreshPrices(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTieredRefreshPricesBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetTieredRefreshPricesArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public IntArray[] BdDrawActionQuantities()
	{
		return BdDrawActionQuantitiesIter().ToArray();
	}

	public IEnumerable<IntArray> BdDrawActionQuantitiesIter()
	{
		int length = BdDrawActionQuantitiesLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = BdDrawActionQuantities(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public IntArray[] ItemInfos()
	{
		return ItemInfosIter().ToArray();
	}

	public IEnumerable<IntArray> ItemInfosIter()
	{
		int length = ItemInfosLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = ItemInfos(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public int[] TieredRefreshPrices()
	{
		return GetTieredRefreshPricesArray();
	}

	public IEnumerable<int> TieredRefreshPricesIter()
	{
		int length = TieredRefreshPricesLength;
		for (int i = 0; i < length; i++)
		{
			yield return TieredRefreshPrices(i);
		}
	}
}
