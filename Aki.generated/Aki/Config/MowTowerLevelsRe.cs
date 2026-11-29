using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MowTowerLevelsRe : IFlatbufferObject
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

	public int GroupId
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

	public int InstIdsLength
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

	public int SortId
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

	public int BuffCount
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

	public int OptionalBuffLength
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

	public int OpenDay
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PreLevel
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

	public int PassScore
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string LevelRewardDesc
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int MowTowerLevelLength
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

	public string RewardName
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

	public string RewardTexture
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

	public string LevelDesc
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

	public string NormalTexture
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LockTexture
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LevelTips
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsInfinite
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string MonsterDes
	{
		get
		{
			int num = __p.__offset(42);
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

	public static MowTowerLevelsRe GetRootAsMowTowerLevelsRe(ByteBuffer _bb)
	{
		return GetRootAsMowTowerLevelsRe(_bb, default);
	}

	public static MowTowerLevelsRe GetRootAsMowTowerLevelsRe(ByteBuffer _bb, MowTowerLevelsRe obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MowTowerLevelsRe __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int InstIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInstIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetInstIdsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int OptionalBuff(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetOptionalBuffBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetOptionalBuffArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public Span<byte> GetLevelRewardDescBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetLevelRewardDescArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public int MowTowerLevel(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMowTowerLevelBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetMowTowerLevelArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public Span<byte> GetRewardNameBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetRewardNameArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRewardTextureBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetRewardTextureArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelDescBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetLevelDescArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNormalTextureBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetNormalTextureArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLockTextureBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetLockTextureArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelTipsBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetLevelTipsArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMonsterDesBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetMonsterDesArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public int[] InstIds()
	{
		return GetInstIdsArray();
	}

	public IEnumerable<int> InstIdsIter()
	{
		int length = InstIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return InstIds(i);
		}
	}

	public int[] MowTowerLevel()
	{
		return GetMowTowerLevelArray();
	}

	public IEnumerable<int> MowTowerLevelIter()
	{
		int length = MowTowerLevelLength;
		for (int i = 0; i < length; i++)
		{
			yield return MowTowerLevel(i);
		}
	}

	public int[] OptionalBuff()
	{
		return GetOptionalBuffArray();
	}

	public IEnumerable<int> OptionalBuffIter()
	{
		int length = OptionalBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return OptionalBuff(i);
		}
	}
}
