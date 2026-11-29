using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct EncircleChallengeGroup : IFlatbufferObject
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
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ChallengesLength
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

	public int PreviousGroup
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

	public int OpenDay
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

	public string LevelTitle
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ReduceDiffCntLength
	{
		get
		{
			int num = __p.__offset(16);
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

	public static EncircleChallengeGroup GetRootAsEncircleChallengeGroup(ByteBuffer _bb)
	{
		return GetRootAsEncircleChallengeGroup(_bb, default);
	}

	public static EncircleChallengeGroup GetRootAsEncircleChallengeGroup(ByteBuffer _bb, EncircleChallengeGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public EncircleChallengeGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Challenges(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetChallengesBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetChallengesArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public Span<byte> GetLevelTitleBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetLevelTitleArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public int ReduceDiffCnt(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetReduceDiffCntBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetReduceDiffCntArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int[] Challenges()
	{
		return GetChallengesArray();
	}

	public IEnumerable<int> ChallengesIter()
	{
		int length = ChallengesLength;
		for (int i = 0; i < length; i++)
		{
			yield return Challenges(i);
		}
	}

	public int[] ReduceDiffCnt()
	{
		return GetReduceDiffCntArray();
	}

	public IEnumerable<int> ReduceDiffCntIter()
	{
		int length = ReduceDiffCntLength;
		for (int i = 0; i < length; i++)
		{
			yield return ReduceDiffCnt(i);
		}
	}
}
