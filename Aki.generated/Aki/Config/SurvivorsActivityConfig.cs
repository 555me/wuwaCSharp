using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SurvivorsActivityConfig : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? TaskTypeCache;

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

	public int CurrencyItemId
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

	public int ScoreItemId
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

	public int TalentTreeItemId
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

	public int MaxTalentTreeItemCount
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 999;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TaskDisplayItemId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TaskTypeLength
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

	public int HelpId
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AreaBoundLevelIdLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SurvivorsActivityConfig GetRootAsSurvivorsActivityConfig(ByteBuffer _bb)
	{
		return GetRootAsSurvivorsActivityConfig(_bb, default);
	}

	public static SurvivorsActivityConfig GetRootAsSurvivorsActivityConfig(ByteBuffer _bb, SurvivorsActivityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SurvivorsActivityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntString? TaskType(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int AreaBoundLevelId(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAreaBoundLevelIdBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetAreaBoundLevelIdArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public int[] AreaBoundLevelId()
	{
		return GetAreaBoundLevelIdArray();
	}

	public IEnumerable<int> AreaBoundLevelIdIter()
	{
		int length = AreaBoundLevelIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return AreaBoundLevelId(i);
		}
	}

	public Dictionary<int, string> TaskType()
	{
		return TaskTypeIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> TaskTypeIter()
	{
		int length = TaskTypeLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = TaskType(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public string? GetTaskType(int key)
	{
		EnsureTaskTypeCacheIfNeeded();
		if (!TaskTypeCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureTaskTypeCacheIfNeeded()
	{
		if (TaskTypeCache == null)
		{
			TaskTypeCache = TaskTypeIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetTaskTypeFrozenDict()
	{
		EnsureTaskTypeCacheIfNeeded();
		return TaskTypeCache;
	}
}
