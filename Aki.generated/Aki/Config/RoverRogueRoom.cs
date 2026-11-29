using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoverRogueRoom : IFlatbufferObject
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

	public string RoomTypeId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SubLevelsLength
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

	public int BornEntityId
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

	public bool EnableRepeat
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int RoleBuffListLength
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

	public int EnemyBuffListLength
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

	public string MusicState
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

	public static RoverRogueRoom GetRootAsRoverRogueRoom(ByteBuffer _bb)
	{
		return GetRootAsRoverRogueRoom(_bb, default);
	}

	public static RoverRogueRoom GetRootAsRoverRogueRoom(ByteBuffer _bb, RoverRogueRoom obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoverRogueRoom __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRoomTypeIdBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetRoomTypeIdArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public string SubLevels(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public long RoleBuffList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetRoleBuffListBytes()
	{
		return __p.__vector_as_span<long>(14, 8);
	}

	public long[] GetRoleBuffListArray()
	{
		return __p.__vector_as_array<long>(14) ?? Array.Empty<long>();
	}

	public long EnemyBuffList(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetEnemyBuffListBytes()
	{
		return __p.__vector_as_span<long>(16, 8);
	}

	public long[] GetEnemyBuffListArray()
	{
		return __p.__vector_as_array<long>(16) ?? Array.Empty<long>();
	}

	public Span<byte> GetMusicStateBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetMusicStateArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public long[] EnemyBuffList()
	{
		return GetEnemyBuffListArray();
	}

	public IEnumerable<long> EnemyBuffListIter()
	{
		int length = EnemyBuffListLength;
		for (int i = 0; i < length; i++)
		{
			yield return EnemyBuffList(i);
		}
	}

	public long[] RoleBuffList()
	{
		return GetRoleBuffListArray();
	}

	public IEnumerable<long> RoleBuffListIter()
	{
		int length = RoleBuffListLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoleBuffList(i);
		}
	}

	public string[] SubLevels()
	{
		return SubLevelsIter().ToArray();
	}

	public IEnumerable<string> SubLevelsIter()
	{
		int length = SubLevelsLength;
		for (int i = 0; i < length; i++)
		{
			string text = SubLevels(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
