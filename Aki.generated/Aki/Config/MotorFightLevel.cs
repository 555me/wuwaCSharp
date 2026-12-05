using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MotorFightLevel : IFlatbufferObject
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

	public int InstId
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

	public int InstType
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

	public int PreIdLength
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

	public int OpenDay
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

	public string LevelName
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

	public string LevelDesc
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

	public string LevelTexture
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SerialNumber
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

	public int RewardId
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RecommnedRoleListLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Column
	{
		get
		{
			int num = __p.__offset(28);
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
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string LevelBg
	{
		get
		{
			int num = __p.__offset(32);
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

	public static MotorFightLevel GetRootAsMotorFightLevel(ByteBuffer _bb)
	{
		return GetRootAsMotorFightLevel(_bb, default);
	}

	public static MotorFightLevel GetRootAsMotorFightLevel(ByteBuffer _bb, MotorFightLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MotorFightLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PreId(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPreIdBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetPreIdArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public Span<byte> GetLevelNameBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetLevelNameArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelDescBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetLevelDescArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelTextureBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetLevelTextureArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSerialNumberBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetSerialNumberArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public int RecommnedRoleList(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommnedRoleListBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetRecommnedRoleListArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public Span<byte> GetLevelBgBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetLevelBgArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public int[] PreId()
	{
		return GetPreIdArray();
	}

	public IEnumerable<int> PreIdIter()
	{
		int length = PreIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return PreId(i);
		}
	}

	public int[] RecommnedRoleList()
	{
		return GetRecommnedRoleListArray();
	}

	public IEnumerable<int> RecommnedRoleListIter()
	{
		int length = RecommnedRoleListLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommnedRoleList(i);
		}
	}
}
