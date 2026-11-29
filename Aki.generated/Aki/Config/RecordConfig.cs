using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RecordConfig : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, string>? LimitParamsCache;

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

	public int LimitParamsLength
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

	public int ProgressNeed
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool SaveRecord
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RecordConfig GetRootAsRecordConfig(ByteBuffer _bb)
	{
		return GetRootAsRecordConfig(_bb, default);
	}

	public static RecordConfig GetRootAsRecordConfig(ByteBuffer _bb, RecordConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RecordConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicStringString? LimitParams(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<string, string> LimitParams()
	{
		return LimitParamsIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> LimitParamsIter()
	{
		int length = LimitParamsLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = LimitParams(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public string? GetLimitParams(string key)
	{
		EnsureLimitParamsCacheIfNeeded();
		if (!LimitParamsCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureLimitParamsCacheIfNeeded()
	{
		if (LimitParamsCache == null)
		{
			LimitParamsCache = LimitParamsIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, string> GetLimitParamsFrozenDict()
	{
		EnsureLimitParamsCacheIfNeeded();
		return LimitParamsCache;
	}
}
