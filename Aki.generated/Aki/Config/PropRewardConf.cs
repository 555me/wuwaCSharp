using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PropRewardConf : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, int>? TipsCache;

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

	public int PropsLength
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

	public int TipsLength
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

	public bool IsFormation
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PropRewardConf GetRootAsPropRewardConf(ByteBuffer _bb)
	{
		return GetRootAsPropRewardConf(_bb, default);
	}

	public static PropRewardConf GetRootAsPropRewardConf(ByteBuffer _bb, PropRewardConf obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PropRewardConf __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ConfigPropValue? Props(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ConfigPropValue).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringInt? Tips(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ConfigPropValue[] Props()
	{
		return PropsIter().ToArray();
	}

	public IEnumerable<ConfigPropValue> PropsIter()
	{
		int length = PropsLength;
		for (int i = 0; i < length; i++)
		{
			ConfigPropValue? configPropValue = Props(i);
			if (configPropValue.HasValue)
			{
				yield return configPropValue.Value;
			}
		}
	}

	public Dictionary<string, int> Tips()
	{
		return TipsIter().ToDictionary((DicStringInt element) => element.Key, (DicStringInt element) => element.Value);
	}

	public IEnumerable<DicStringInt> TipsIter()
	{
		int length = TipsLength;
		for (int i = 0; i < length; i++)
		{
			DicStringInt? dicStringInt = Tips(i);
			if (dicStringInt.HasValue)
			{
				yield return dicStringInt.Value;
			}
		}
	}

	public int? GetTips(string key)
	{
		EnsureTipsCacheIfNeeded();
		if (!TipsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureTipsCacheIfNeeded()
	{
		if (TipsCache == null)
		{
			TipsCache = TipsIter().ToFrozenDictionary((DicStringInt kvp) => kvp.Key, (DicStringInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, int> GetTipsFrozenDict()
	{
		EnsureTipsCacheIfNeeded();
		return TipsCache;
	}
}
