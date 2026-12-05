using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct BossRushActivity : IFlatbufferObject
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

	public int GroupId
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

	public int DefaultBuffLength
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

	public int OptionalBuffLength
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

	public int UnlockBuffLength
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

	public int OpenDay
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

	public int Condition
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

	public int PreLevel
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RewardScore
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

	public string LevelRewardDesc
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

	public int RewardId
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BossInfo
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string PreviewTexture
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

	public string StageTexture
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

	public int BossCount
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ScoreBuffCount
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ScoreBuffLength
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int LevelScoreRewardListLength
	{
		get
		{
			int num = __p.__offset(48);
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
			int num = __p.__offset(50);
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
			int num = __p.__offset(52);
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

	public static BossRushActivity GetRootAsBossRushActivity(ByteBuffer _bb)
	{
		return GetRootAsBossRushActivity(_bb, default);
	}

	public static BossRushActivity GetRootAsBossRushActivity(ByteBuffer _bb, BossRushActivity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BossRushActivity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int DefaultBuff(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDefaultBuffBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetDefaultBuffArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int OptionalBuff(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetOptionalBuffBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetOptionalBuffArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int UnlockBuff(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUnlockBuffBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetUnlockBuffArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public Span<byte> GetLevelRewardDescBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetLevelRewardDescArray()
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

	public Span<byte> GetPreviewTextureBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetPreviewTextureArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetStageTextureBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetStageTextureArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public int ScoreBuff(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetScoreBuffBytes()
	{
		return __p.__vector_as_span<int>(46, 4);
	}

	public int[] GetScoreBuffArray()
	{
		return __p.__vector_as_array<int>(46) ?? Array.Empty<int>();
	}

	public IntPair? LevelScoreRewardList(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return null;
		}
		return default(IntPair).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetRewardNameBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetRewardNameArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRewardTextureBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetRewardTextureArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public int[] DefaultBuff()
	{
		return GetDefaultBuffArray();
	}

	public IEnumerable<int> DefaultBuffIter()
	{
		int length = DefaultBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return DefaultBuff(i);
		}
	}

	public IntPair[] LevelScoreRewardList()
	{
		return LevelScoreRewardListIter().ToArray();
	}

	public IEnumerable<IntPair> LevelScoreRewardListIter()
	{
		int length = LevelScoreRewardListLength;
		for (int i = 0; i < length; i++)
		{
			IntPair? intPair = LevelScoreRewardList(i);
			if (intPair.HasValue)
			{
				yield return intPair.Value;
			}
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

	public int[] ScoreBuff()
	{
		return GetScoreBuffArray();
	}

	public IEnumerable<int> ScoreBuffIter()
	{
		int length = ScoreBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return ScoreBuff(i);
		}
	}

	public int[] UnlockBuff()
	{
		return GetUnlockBuffArray();
	}

	public IEnumerable<int> UnlockBuffIter()
	{
		int length = UnlockBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return UnlockBuff(i);
		}
	}
}
