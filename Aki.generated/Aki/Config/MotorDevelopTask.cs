using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MotorDevelopTask : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? TaskRewardCache;

	private FrozenDictionary<int, int>? TaskRewardShowCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TaskId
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

	public string TaskName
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

	public int TaskRewardLength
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

	public int TaskRewardShowLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MotorDevelopTask GetRootAsMotorDevelopTask(ByteBuffer _bb)
	{
		return GetRootAsMotorDevelopTask(_bb, default);
	}

	public static MotorDevelopTask GetRootAsMotorDevelopTask(ByteBuffer _bb, MotorDevelopTask obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MotorDevelopTask __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTaskNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTaskNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public DicIntInt? TaskReward(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? TaskRewardShow(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> TaskReward()
	{
		return TaskRewardIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> TaskRewardIter()
	{
		int length = TaskRewardLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = TaskReward(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> TaskRewardShow()
	{
		return TaskRewardShowIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> TaskRewardShowIter()
	{
		int length = TaskRewardShowLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = TaskRewardShow(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetTaskReward(int key)
	{
		EnsureTaskRewardCacheIfNeeded();
		if (!TaskRewardCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetTaskRewardShow(int key)
	{
		EnsureTaskRewardShowCacheIfNeeded();
		if (!TaskRewardShowCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureTaskRewardCacheIfNeeded()
	{
		if (TaskRewardCache == null)
		{
			TaskRewardCache = TaskRewardIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureTaskRewardShowCacheIfNeeded()
	{
		if (TaskRewardShowCache == null)
		{
			TaskRewardShowCache = TaskRewardShowIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetTaskRewardFrozenDict()
	{
		EnsureTaskRewardCacheIfNeeded();
		return TaskRewardCache;
	}

	public FrozenDictionary<int, int> GetTaskRewardShowFrozenDict()
	{
		EnsureTaskRewardShowCacheIfNeeded();
		return TaskRewardShowCache;
	}
}
