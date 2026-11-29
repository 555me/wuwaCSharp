using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct NewTowerRole : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? EnhanceSkillDescCache;

	private FrozenDictionary<int, StringArray>? EnhanceSkillDescParamCache;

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

	public int AddBuffsLength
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

	public int TemplateRoleId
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

	public int EnhanceSkillDescLength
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

	public int EnhanceSkillDescParamLength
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

	public string TemplateDesc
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static NewTowerRole GetRootAsNewTowerRole(ByteBuffer _bb)
	{
		return GetRootAsNewTowerRole(_bb, default);
	}

	public static NewTowerRole GetRootAsNewTowerRole(ByteBuffer _bb, NewTowerRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public NewTowerRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public LongArray? AddBuffs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(LongArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? EnhanceSkillDesc(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntStringArray? EnhanceSkillDescParam(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntStringArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetTemplateDescBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetTemplateDescArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public LongArray[] AddBuffs()
	{
		return AddBuffsIter().ToArray();
	}

	public IEnumerable<LongArray> AddBuffsIter()
	{
		int length = AddBuffsLength;
		for (int i = 0; i < length; i++)
		{
			LongArray? longArray = AddBuffs(i);
			if (longArray.HasValue)
			{
				yield return longArray.Value;
			}
		}
	}

	public Dictionary<int, string> EnhanceSkillDesc()
	{
		return EnhanceSkillDescIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> EnhanceSkillDescIter()
	{
		int length = EnhanceSkillDescLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = EnhanceSkillDesc(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public Dictionary<int, StringArray> EnhanceSkillDescParam()
	{
		return EnhanceSkillDescParamIter().ToDictionary((DicIntStringArray element) => element.Key, (DicIntStringArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntStringArray> EnhanceSkillDescParamIter()
	{
		int length = EnhanceSkillDescParamLength;
		for (int i = 0; i < length; i++)
		{
			DicIntStringArray? dicIntStringArray = EnhanceSkillDescParam(i);
			if (dicIntStringArray.HasValue)
			{
				yield return dicIntStringArray.Value;
			}
		}
	}

	public string? GetEnhanceSkillDesc(int key)
	{
		EnsureEnhanceSkillDescCacheIfNeeded();
		if (!EnhanceSkillDescCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public StringArray? GetEnhanceSkillDescParam(int key)
	{
		EnsureEnhanceSkillDescParamCacheIfNeeded();
		if (!EnhanceSkillDescParamCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureEnhanceSkillDescCacheIfNeeded()
	{
		if (EnhanceSkillDescCache == null)
		{
			EnhanceSkillDescCache = EnhanceSkillDescIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsureEnhanceSkillDescParamCacheIfNeeded()
	{
		if (EnhanceSkillDescParamCache == null)
		{
			EnhanceSkillDescParamCache = EnhanceSkillDescParamIter().ToFrozenDictionary((DicIntStringArray kvp) => kvp.Key, (DicIntStringArray kvp) => kvp.Value.Value);
		}
	}

	public FrozenDictionary<int, string> GetEnhanceSkillDescFrozenDict()
	{
		EnsureEnhanceSkillDescCacheIfNeeded();
		return EnhanceSkillDescCache;
	}

	public FrozenDictionary<int, StringArray> GetEnhanceSkillDescParamFrozenDict()
	{
		EnsureEnhanceSkillDescParamCacheIfNeeded();
		return EnhanceSkillDescParamCache;
	}
}
