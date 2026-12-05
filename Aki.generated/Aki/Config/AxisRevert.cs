using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AxisRevert : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, int>? RevertInfoCache;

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

	public int RevertType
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

	public string AxisName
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

	public int RevertInfoLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static AxisRevert GetRootAsAxisRevert(ByteBuffer _bb)
	{
		return GetRootAsAxisRevert(_bb, default);
	}

	public static AxisRevert GetRootAsAxisRevert(ByteBuffer _bb, AxisRevert obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AxisRevert __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAxisNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetAxisNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public DicStringInt? RevertInfo(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<string, int> RevertInfo()
	{
		return RevertInfoIter().ToDictionary((DicStringInt element) => element.Key, (DicStringInt element) => element.Value);
	}

	public IEnumerable<DicStringInt> RevertInfoIter()
	{
		int length = RevertInfoLength;
		for (int i = 0; i < length; i++)
		{
			DicStringInt? dicStringInt = RevertInfo(i);
			if (dicStringInt.HasValue)
			{
				yield return dicStringInt.Value;
			}
		}
	}

	public int? GetRevertInfo(string key)
	{
		EnsureRevertInfoCacheIfNeeded();
		if (!RevertInfoCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureRevertInfoCacheIfNeeded()
	{
		if (RevertInfoCache == null)
		{
			RevertInfoCache = RevertInfoIter().ToFrozenDictionary((DicStringInt kvp) => kvp.Key, (DicStringInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, int> GetRevertInfoFrozenDict()
	{
		EnsureRevertInfoCacheIfNeeded();
		return RevertInfoCache;
	}
}
