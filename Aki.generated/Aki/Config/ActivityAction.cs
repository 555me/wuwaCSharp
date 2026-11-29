using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ActivityAction : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, string>? ActionParamsCache;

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

	public int ActionType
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

	public int ActionParamsLength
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

	public int Priority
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ActivityAction GetRootAsActivityAction(ByteBuffer _bb)
	{
		return GetRootAsActivityAction(_bb, default);
	}

	public static ActivityAction GetRootAsActivityAction(ByteBuffer _bb, ActivityAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ActivityAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicStringString? ActionParams(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<string, string> ActionParams()
	{
		return ActionParamsIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> ActionParamsIter()
	{
		int length = ActionParamsLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = ActionParams(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public string? GetActionParams(string key)
	{
		EnsureActionParamsCacheIfNeeded();
		if (!ActionParamsCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureActionParamsCacheIfNeeded()
	{
		if (ActionParamsCache == null)
		{
			ActionParamsCache = ActionParamsIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, string> GetActionParamsFrozenDict()
	{
		EnsureActionParamsCacheIfNeeded();
		return ActionParamsCache;
	}
}
