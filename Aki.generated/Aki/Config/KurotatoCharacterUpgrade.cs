using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct KurotatoCharacterUpgrade : IFlatbufferObject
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

	public int RewardItemLength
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

	public int RewardEffectLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static KurotatoCharacterUpgrade GetRootAsKurotatoCharacterUpgrade(ByteBuffer _bb)
	{
		return GetRootAsKurotatoCharacterUpgrade(_bb, default);
	}

	public static KurotatoCharacterUpgrade GetRootAsKurotatoCharacterUpgrade(ByteBuffer _bb, KurotatoCharacterUpgrade obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public KurotatoCharacterUpgrade __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RewardItem(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRewardItemBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetRewardItemArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int RewardEffect(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRewardEffectBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetRewardEffectArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int[] RewardEffect()
	{
		return GetRewardEffectArray();
	}

	public IEnumerable<int> RewardEffectIter()
	{
		int length = RewardEffectLength;
		for (int i = 0; i < length; i++)
		{
			yield return RewardEffect(i);
		}
	}

	public int[] RewardItem()
	{
		return GetRewardItemArray();
	}

	public IEnumerable<int> RewardItemIter()
	{
		int length = RewardItemLength;
		for (int i = 0; i < length; i++)
		{
			yield return RewardItem(i);
		}
	}
}
