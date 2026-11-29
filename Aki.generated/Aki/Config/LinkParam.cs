using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct LinkParam : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ChangeGenderMapCache;

	private FrozenDictionary<int, int>? LinkBuffRoleMapCache;

	private FrozenDictionary<int, string>? LinkEnergyButtonMapCache;

	private FrozenDictionary<int, int>? MorphModelIdMapCache;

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

	public int InstSubTypeListLength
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

	public int InstIdListLength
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

	public int LinkBuffRoleMapLength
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

	public int ChangeGenderMapLength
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

	public int MorphModelIdMapLength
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

	public int LinkEnergyButtonMapLength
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

	public static LinkParam GetRootAsLinkParam(ByteBuffer _bb)
	{
		return GetRootAsLinkParam(_bb, default);
	}

	public static LinkParam GetRootAsLinkParam(ByteBuffer _bb, LinkParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public LinkParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int InstSubTypeList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInstSubTypeListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetInstSubTypeListArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int InstIdList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInstIdListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetInstIdListArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public DicIntInt? LinkBuffRoleMap(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? ChangeGenderMap(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? MorphModelIdMap(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? LinkEnergyButtonMap(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> ChangeGenderMap()
	{
		return ChangeGenderMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ChangeGenderMapIter()
	{
		int length = ChangeGenderMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ChangeGenderMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] InstIdList()
	{
		return GetInstIdListArray();
	}

	public IEnumerable<int> InstIdListIter()
	{
		int length = InstIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return InstIdList(i);
		}
	}

	public int[] InstSubTypeList()
	{
		return GetInstSubTypeListArray();
	}

	public IEnumerable<int> InstSubTypeListIter()
	{
		int length = InstSubTypeListLength;
		for (int i = 0; i < length; i++)
		{
			yield return InstSubTypeList(i);
		}
	}

	public Dictionary<int, int> LinkBuffRoleMap()
	{
		return LinkBuffRoleMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> LinkBuffRoleMapIter()
	{
		int length = LinkBuffRoleMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = LinkBuffRoleMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, string> LinkEnergyButtonMap()
	{
		return LinkEnergyButtonMapIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> LinkEnergyButtonMapIter()
	{
		int length = LinkEnergyButtonMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = LinkEnergyButtonMap(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public Dictionary<int, int> MorphModelIdMap()
	{
		return MorphModelIdMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> MorphModelIdMapIter()
	{
		int length = MorphModelIdMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = MorphModelIdMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetChangeGenderMap(int key)
	{
		EnsureChangeGenderMapCacheIfNeeded();
		if (!ChangeGenderMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetLinkBuffRoleMap(int key)
	{
		EnsureLinkBuffRoleMapCacheIfNeeded();
		if (!LinkBuffRoleMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetLinkEnergyButtonMap(int key)
	{
		EnsureLinkEnergyButtonMapCacheIfNeeded();
		if (!LinkEnergyButtonMapCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public int? GetMorphModelIdMap(int key)
	{
		EnsureMorphModelIdMapCacheIfNeeded();
		if (!MorphModelIdMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureChangeGenderMapCacheIfNeeded()
	{
		if (ChangeGenderMapCache == null)
		{
			ChangeGenderMapCache = ChangeGenderMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureLinkBuffRoleMapCacheIfNeeded()
	{
		if (LinkBuffRoleMapCache == null)
		{
			LinkBuffRoleMapCache = LinkBuffRoleMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureLinkEnergyButtonMapCacheIfNeeded()
	{
		if (LinkEnergyButtonMapCache == null)
		{
			LinkEnergyButtonMapCache = LinkEnergyButtonMapIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureMorphModelIdMapCacheIfNeeded()
	{
		if (MorphModelIdMapCache == null)
		{
			MorphModelIdMapCache = MorphModelIdMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetChangeGenderMapFrozenDict()
	{
		EnsureChangeGenderMapCacheIfNeeded();
		return ChangeGenderMapCache;
	}

	public FrozenDictionary<int, int> GetLinkBuffRoleMapFrozenDict()
	{
		EnsureLinkBuffRoleMapCacheIfNeeded();
		return LinkBuffRoleMapCache;
	}

	public FrozenDictionary<int, string> GetLinkEnergyButtonMapFrozenDict()
	{
		EnsureLinkEnergyButtonMapCacheIfNeeded();
		return LinkEnergyButtonMapCache;
	}

	public FrozenDictionary<int, int> GetMorphModelIdMapFrozenDict()
	{
		EnsureMorphModelIdMapCacheIfNeeded();
		return MorphModelIdMapCache;
	}
}
