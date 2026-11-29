using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ExploreRouletteReplace : IFlatbufferObject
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

	public int TagsInForceLength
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

	public int Priority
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

	public int RouletteSkillIdListLength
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

	public int RouletteItemId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ReplaceSkillId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ExploreRouletteReplace GetRootAsExploreRouletteReplace(ByteBuffer _bb)
	{
		return GetRootAsExploreRouletteReplace(_bb, default);
	}

	public static ExploreRouletteReplace GetRootAsExploreRouletteReplace(ByteBuffer _bb, ExploreRouletteReplace obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ExploreRouletteReplace __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string TagsInForce(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int RouletteSkillIdList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRouletteSkillIdListBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetRouletteSkillIdListArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int[] RouletteSkillIdList()
	{
		return GetRouletteSkillIdListArray();
	}

	public IEnumerable<int> RouletteSkillIdListIter()
	{
		int length = RouletteSkillIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return RouletteSkillIdList(i);
		}
	}

	public string[] TagsInForce()
	{
		return TagsInForceIter().ToArray();
	}

	public IEnumerable<string> TagsInForceIter()
	{
		int length = TagsInForceLength;
		for (int i = 0; i < length; i++)
		{
			string text = TagsInForce(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
