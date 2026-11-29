using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct BossPilingLevels : IFlatbufferObject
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

	public int InstIdsLength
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

	public int RareBuffGroupLength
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

	public int BuffGroupLength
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

	public int BuffShowLength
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

	public int RecommendFetterLength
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

	public int RecommendLevel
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

	public int AchievementLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string LevelName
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

	public string Bg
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

	public string ToggleLock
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

	public string ToggleUnlock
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

	public string TaskIndexTex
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

	public string LevelMechanism1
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

	public string LevelMechanism2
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

	public string LevelMonsterDesc1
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

	public string LevelDesc1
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

	public string LevelMonsterDesc2
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LevelDesc2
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

	public static BossPilingLevels GetRootAsBossPilingLevels(ByteBuffer _bb)
	{
		return GetRootAsBossPilingLevels(_bb, default);
	}

	public static BossPilingLevels GetRootAsBossPilingLevels(ByteBuffer _bb, BossPilingLevels obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BossPilingLevels __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int InstIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInstIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetInstIdsArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int RareBuffGroup(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRareBuffGroupBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetRareBuffGroupArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int BuffGroup(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBuffGroupBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetBuffGroupArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int BuffShow(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBuffShowBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetBuffShowArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int RecommendFetter(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendFetterBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetRecommendFetterArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int Achievement(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAchievementBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetAchievementArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public Span<byte> GetLevelNameBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetLevelNameArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetBgArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetToggleLockBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetToggleLockArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetToggleUnlockBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetToggleUnlockArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTaskIndexTexBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetTaskIndexTexArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelMechanism1Bytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetLevelMechanism1Array()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelMechanism2Bytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetLevelMechanism2Array()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelMonsterDesc1Bytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetLevelMonsterDesc1Array()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelDesc1Bytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetLevelDesc1Array()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelMonsterDesc2Bytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetLevelMonsterDesc2Array()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelDesc2Bytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetLevelDesc2Array()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public int[] Achievement()
	{
		return GetAchievementArray();
	}

	public IEnumerable<int> AchievementIter()
	{
		int length = AchievementLength;
		for (int i = 0; i < length; i++)
		{
			yield return Achievement(i);
		}
	}

	public int[] BuffGroup()
	{
		return GetBuffGroupArray();
	}

	public IEnumerable<int> BuffGroupIter()
	{
		int length = BuffGroupLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffGroup(i);
		}
	}

	public int[] BuffShow()
	{
		return GetBuffShowArray();
	}

	public IEnumerable<int> BuffShowIter()
	{
		int length = BuffShowLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffShow(i);
		}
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

	public int[] RareBuffGroup()
	{
		return GetRareBuffGroupArray();
	}

	public IEnumerable<int> RareBuffGroupIter()
	{
		int length = RareBuffGroupLength;
		for (int i = 0; i < length; i++)
		{
			yield return RareBuffGroup(i);
		}
	}

	public int[] RecommendFetter()
	{
		return GetRecommendFetterArray();
	}

	public IEnumerable<int> RecommendFetterIter()
	{
		int length = RecommendFetterLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendFetter(i);
		}
	}
}
