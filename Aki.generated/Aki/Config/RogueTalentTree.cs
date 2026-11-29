using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueTalentTree : IFlatbufferObject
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

	public int SeasonId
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

	public int TalentType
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

	public int Column
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Row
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

	public int PostIdLength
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

	public int Condition
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ConsuleLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Describe
	{
		get
		{
			int num = __p.__offset(20);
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

	public static RogueTalentTree GetRootAsRogueTalentTree(ByteBuffer _bb)
	{
		return GetRootAsRogueTalentTree(_bb, default);
	}

	public static RogueTalentTree GetRootAsRogueTalentTree(ByteBuffer _bb, RogueTalentTree obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueTalentTree __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PostId(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPostIdBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetPostIdArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int Consule(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetConsuleBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetConsuleArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int[] Consule()
	{
		return GetConsuleArray();
	}

	public IEnumerable<int> ConsuleIter()
	{
		int length = ConsuleLength;
		for (int i = 0; i < length; i++)
		{
			yield return Consule(i);
		}
	}

	public int[] PostId()
	{
		return GetPostIdArray();
	}

	public IEnumerable<int> PostIdIter()
	{
		int length = PostIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return PostId(i);
		}
	}
}
