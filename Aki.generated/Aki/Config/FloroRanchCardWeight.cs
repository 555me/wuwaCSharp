using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FloroRanchCardWeight : IFlatbufferObject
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

	public int ShopRate1Length
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ShopRate2Length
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

	public int ShopRate3Length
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

	public int ShopRate4Length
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

	public int ShopRate5Length
	{
		get
		{
			int num = __p.__offset(14);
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

	public static FloroRanchCardWeight GetRootAsFloroRanchCardWeight(ByteBuffer _bb)
	{
		return GetRootAsFloroRanchCardWeight(_bb, default);
	}

	public static FloroRanchCardWeight GetRootAsFloroRanchCardWeight(ByteBuffer _bb, FloroRanchCardWeight obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FloroRanchCardWeight __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ShopRate1(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShopRate1Bytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetShopRate1Array()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int ShopRate2(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShopRate2Bytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetShopRate2Array()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int ShopRate3(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShopRate3Bytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetShopRate3Array()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int ShopRate4(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShopRate4Bytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetShopRate4Array()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int ShopRate5(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShopRate5Bytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetShopRate5Array()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int[] ShopRate1()
	{
		return GetShopRate1Array();
	}

	public IEnumerable<int> ShopRate1Iter()
	{
		int length = ShopRate1Length;
		for (int i = 0; i < length; i++)
		{
			yield return ShopRate1(i);
		}
	}

	public int[] ShopRate2()
	{
		return GetShopRate2Array();
	}

	public IEnumerable<int> ShopRate2Iter()
	{
		int length = ShopRate2Length;
		for (int i = 0; i < length; i++)
		{
			yield return ShopRate2(i);
		}
	}

	public int[] ShopRate3()
	{
		return GetShopRate3Array();
	}

	public IEnumerable<int> ShopRate3Iter()
	{
		int length = ShopRate3Length;
		for (int i = 0; i < length; i++)
		{
			yield return ShopRate3(i);
		}
	}

	public int[] ShopRate4()
	{
		return GetShopRate4Array();
	}

	public IEnumerable<int> ShopRate4Iter()
	{
		int length = ShopRate4Length;
		for (int i = 0; i < length; i++)
		{
			yield return ShopRate4(i);
		}
	}

	public int[] ShopRate5()
	{
		return GetShopRate5Array();
	}

	public IEnumerable<int> ShopRate5Iter()
	{
		int length = ShopRate5Length;
		for (int i = 0; i < length; i++)
		{
			yield return ShopRate5(i);
		}
	}
}
