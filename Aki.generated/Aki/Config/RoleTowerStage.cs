using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoleTowerStage : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? TokenPreviewCache;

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

	public int Stage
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

	public int LevelPlayId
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

	public string RoleTowerStageName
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

	public string RoleTowerStageIcon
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

	public string RoleTowerStageIconBg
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

	public string RoleTowerStageDesc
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

	public int RoleTowerStageDescParamLength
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

	public int StarUpPreviewLength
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

	public int RecommendTokenIdsLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FatigueCost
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

	public int TokenPreviewLength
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

	public int NextTokenDes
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

	public int NextStarDes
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoleTowerStage GetRootAsRoleTowerStage(ByteBuffer _bb)
	{
		return GetRootAsRoleTowerStage(_bb, default);
	}

	public static RoleTowerStage GetRootAsRoleTowerStage(ByteBuffer _bb, RoleTowerStage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleTowerStage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRoleTowerStageNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetRoleTowerStageNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleTowerStageIconBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetRoleTowerStageIconArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleTowerStageIconBgBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetRoleTowerStageIconBgArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleTowerStageDescBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetRoleTowerStageDescArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public string RoleTowerStageDescParam(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int StarUpPreview(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetStarUpPreviewBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetStarUpPreviewArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int RecommendTokenIds(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendTokenIdsBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetRecommendTokenIdsArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public DicIntInt? TokenPreview(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] RecommendTokenIds()
	{
		return GetRecommendTokenIdsArray();
	}

	public IEnumerable<int> RecommendTokenIdsIter()
	{
		int length = RecommendTokenIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendTokenIds(i);
		}
	}

	public string[] RoleTowerStageDescParam()
	{
		return RoleTowerStageDescParamIter().ToArray();
	}

	public IEnumerable<string> RoleTowerStageDescParamIter()
	{
		int length = RoleTowerStageDescParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = RoleTowerStageDescParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] StarUpPreview()
	{
		return GetStarUpPreviewArray();
	}

	public IEnumerable<int> StarUpPreviewIter()
	{
		int length = StarUpPreviewLength;
		for (int i = 0; i < length; i++)
		{
			yield return StarUpPreview(i);
		}
	}

	public Dictionary<int, int> TokenPreview()
	{
		return TokenPreviewIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> TokenPreviewIter()
	{
		int length = TokenPreviewLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = TokenPreview(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetTokenPreview(int key)
	{
		EnsureTokenPreviewCacheIfNeeded();
		if (!TokenPreviewCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureTokenPreviewCacheIfNeeded()
	{
		if (TokenPreviewCache == null)
		{
			TokenPreviewCache = TokenPreviewIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetTokenPreviewFrozenDict()
	{
		EnsureTokenPreviewCacheIfNeeded();
		return TokenPreviewCache;
	}
}
