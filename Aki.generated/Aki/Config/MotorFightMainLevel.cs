using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MotorFightMainLevel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LevelId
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

	public int InstId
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

	public int PreLevelId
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

	public int LevelType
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

	public int SubLevelsLength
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

	public int PlayerHp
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

	public float BaseWorldSpeed
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 100f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float SceneSegmentLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 10000f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int EffectsLength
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

	public int BigScore
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 20;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SkillEnable
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string NormalMusic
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

	public string BossMusic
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

	public string StopMusic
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MotorFightMainLevel GetRootAsMotorFightMainLevel(ByteBuffer _bb)
	{
		return GetRootAsMotorFightMainLevel(_bb, default);
	}

	public static MotorFightMainLevel GetRootAsMotorFightMainLevel(ByteBuffer _bb, MotorFightMainLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MotorFightMainLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int SubLevels(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSubLevelsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetSubLevelsArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int Effects(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEffectsBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetEffectsArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public Span<byte> GetNormalMusicBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetNormalMusicArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBossMusicBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetBossMusicArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetStopMusicBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetStopMusicArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public int[] Effects()
	{
		return GetEffectsArray();
	}

	public IEnumerable<int> EffectsIter()
	{
		int length = EffectsLength;
		for (int i = 0; i < length; i++)
		{
			yield return Effects(i);
		}
	}

	public int[] SubLevels()
	{
		return GetSubLevelsArray();
	}

	public IEnumerable<int> SubLevelsIter()
	{
		int length = SubLevelsLength;
		for (int i = 0; i < length; i++)
		{
			yield return SubLevels(i);
		}
	}
}
