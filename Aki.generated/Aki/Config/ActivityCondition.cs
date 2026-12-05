using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ActivityCondition : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, string>? ParamsCache;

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

	public int Type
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

	public int ParamsLength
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

	public string Description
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ActivityCondition GetRootAsActivityCondition(ByteBuffer _bb)
	{
		return GetRootAsActivityCondition(_bb, default);
	}

	public static ActivityCondition GetRootAsActivityCondition(ByteBuffer _bb, ActivityCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ActivityCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicStringString? Params(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Dictionary<string, string> Params()
	{
		return ParamsIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> ParamsIter()
	{
		int length = ParamsLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Params(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public string? GetParams(string key)
	{
		EnsureParamsCacheIfNeeded();
		if (!ParamsCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureParamsCacheIfNeeded()
	{
		if (ParamsCache == null)
		{
			ParamsCache = ParamsIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, string> GetParamsFrozenDict()
	{
		EnsureParamsCacheIfNeeded();
		return ParamsCache;
	}
}
