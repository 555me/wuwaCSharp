using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoleTowerBranch : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? BranchTokenListCache;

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

	public int AddTime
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

	public string BranchTitle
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

	public string BranchDes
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

	public int BranchDesParamLength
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

	public int BranchTokenListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoleTowerBranch GetRootAsRoleTowerBranch(ByteBuffer _bb)
	{
		return GetRootAsRoleTowerBranch(_bb, default);
	}

	public static RoleTowerBranch GetRootAsRoleTowerBranch(ByteBuffer _bb, RoleTowerBranch obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleTowerBranch __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBranchTitleBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetBranchTitleArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBranchDesBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetBranchDesArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public string BranchDesParam(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public DicIntInt? BranchTokenList(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string[] BranchDesParam()
	{
		return BranchDesParamIter().ToArray();
	}

	public IEnumerable<string> BranchDesParamIter()
	{
		int length = BranchDesParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = BranchDesParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<int, int> BranchTokenList()
	{
		return BranchTokenListIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> BranchTokenListIter()
	{
		int length = BranchTokenListLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = BranchTokenList(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetBranchTokenList(int key)
	{
		EnsureBranchTokenListCacheIfNeeded();
		if (!BranchTokenListCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureBranchTokenListCacheIfNeeded()
	{
		if (BranchTokenListCache == null)
		{
			BranchTokenListCache = BranchTokenListIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetBranchTokenListFrozenDict()
	{
		EnsureBranchTokenListCacheIfNeeded();
		return BranchTokenListCache;
	}
}
