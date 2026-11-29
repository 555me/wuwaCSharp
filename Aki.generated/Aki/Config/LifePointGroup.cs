using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct LifePointGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int GroupId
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

	public int ChallengeListLength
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

	public string LockEntracneGroupNumResource
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EntracneGroupNumResource
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string HighlightEntranceResource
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

	public string LockHighlightEntranceResource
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

	public string LevelNumResource
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Name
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static LifePointGroup GetRootAsLifePointGroup(ByteBuffer _bb)
	{
		return GetRootAsLifePointGroup(_bb, default);
	}

	public static LifePointGroup GetRootAsLifePointGroup(ByteBuffer _bb, LifePointGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public LifePointGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ChallengeList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetChallengeListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetChallengeListArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public Span<byte> GetLockEntracneGroupNumResourceBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetLockEntracneGroupNumResourceArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEntracneGroupNumResourceBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetEntracneGroupNumResourceArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHighlightEntranceResourceBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetHighlightEntranceResourceArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLockHighlightEntranceResourceBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetLockHighlightEntranceResourceArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelNumResourceBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetLevelNumResourceArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public int[] ChallengeList()
	{
		return GetChallengeListArray();
	}

	public IEnumerable<int> ChallengeListIter()
	{
		int length = ChallengeListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ChallengeList(i);
		}
	}
}
