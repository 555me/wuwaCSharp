using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RiskHarvestBuffGroup : IFlatbufferObject
{
	private Table __p;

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

	public int BuffLength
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

	public string BuffName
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

	public string BuffDesc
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

	public int BuffFactorsLength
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

	public int BuffType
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

	public int BuffProgress
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string BuffIcon
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Reward
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string RewardDesc
	{
		get
		{
			int num = __p.__offset(24);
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

	public static RiskHarvestBuffGroup GetRootAsRiskHarvestBuffGroup(ByteBuffer _bb)
	{
		return GetRootAsRiskHarvestBuffGroup(_bb, default);
	}

	public static RiskHarvestBuffGroup GetRootAsRiskHarvestBuffGroup(ByteBuffer _bb, RiskHarvestBuffGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RiskHarvestBuffGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long Buff(int j)
	{
		int num = __p.__offset(8);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetBuffBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(8, 8));
	}

	public long[] GetBuffArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(8) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public Span<byte> GetBuffNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetBuffNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuffDescBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetBuffDescArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public string BuffFactors(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetBuffIconBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetBuffIconArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRewardDescBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetRewardDescArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public long[] Buff()
	{
		return GetBuffArray();
	}

	public IEnumerable<long> BuffIter()
	{
		int length = BuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return Buff(i);
		}
	}

	public string[] BuffFactors()
	{
		return BuffFactorsIter().ToArray();
	}

	public IEnumerable<string> BuffFactorsIter()
	{
		int length = BuffFactorsLength;
		for (int i = 0; i < length; i++)
		{
			string text = BuffFactors(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
