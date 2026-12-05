using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct KurotatoItem : IFlatbufferObject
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

	public int ActivityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 3401;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int UnlockConditionId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EffectLength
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

	public string Name
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SortId
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxStackCount
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 999;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string EffectivePeriod
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Type
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Desc
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DescParamsLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string BgDesc
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Icon
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Tag
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Quality
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ShopBasicCost
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float ShopSellMutiply
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0.6f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int TagsLength
	{
		get
		{
			int num = __p.__offset(38);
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

	public static KurotatoItem GetRootAsKurotatoItem(ByteBuffer _bb)
	{
		return GetRootAsKurotatoItem(_bb, default);
	}

	public static KurotatoItem GetRootAsKurotatoItem(ByteBuffer _bb, KurotatoItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public KurotatoItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Effect(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEffectBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetEffectArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEffectivePeriodBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetEffectivePeriodArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public string DescParams(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetBgDescBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetBgDescArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTagBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetTagArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public string Tags(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] DescParams()
	{
		return DescParamsIter().ToArray();
	}

	public IEnumerable<string> DescParamsIter()
	{
		int length = DescParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DescParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] Effect()
	{
		return GetEffectArray();
	}

	public IEnumerable<int> EffectIter()
	{
		int length = EffectLength;
		for (int i = 0; i < length; i++)
		{
			yield return Effect(i);
		}
	}

	public string[] Tags()
	{
		return TagsIter().ToArray();
	}

	public IEnumerable<string> TagsIter()
	{
		int length = TagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = Tags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
