using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AiBase : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, string>? SubBehaviorConfigsCache;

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

	public string StateMachine
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AiController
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

	public string BehaviorTree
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

	public int SubBehaviorConfigsLength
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

	public bool Team
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int MonsterType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 4;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static AiBase GetRootAsAiBase(ByteBuffer _bb)
	{
		return GetRootAsAiBase(_bb, default);
	}

	public static AiBase GetRootAsAiBase(ByteBuffer _bb, AiBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AiBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateMachineBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetStateMachineArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAiControllerBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetAiControllerArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBehaviorTreeBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetBehaviorTreeArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public DicStringString? SubBehaviorConfigs(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<string, string> SubBehaviorConfigs()
	{
		return SubBehaviorConfigsIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> SubBehaviorConfigsIter()
	{
		int length = SubBehaviorConfigsLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = SubBehaviorConfigs(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public string? GetSubBehaviorConfigs(string key)
	{
		EnsureSubBehaviorConfigsCacheIfNeeded();
		if (!SubBehaviorConfigsCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureSubBehaviorConfigsCacheIfNeeded()
	{
		if (SubBehaviorConfigsCache == null)
		{
			SubBehaviorConfigsCache = SubBehaviorConfigsIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, string> GetSubBehaviorConfigsFrozenDict()
	{
		EnsureSubBehaviorConfigsCacheIfNeeded();
		return SubBehaviorConfigsCache;
	}
}
