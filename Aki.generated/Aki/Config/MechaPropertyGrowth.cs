using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MechaPropertyGrowth : IFlatbufferObject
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

	public int Lv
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

	public int LifeMaxRatio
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

	public int AtkRatio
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

	public int DefRatio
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

	public int GrowthPropLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MechaPropertyGrowth GetRootAsMechaPropertyGrowth(ByteBuffer _bb)
	{
		return GetRootAsMechaPropertyGrowth(_bb, default);
	}

	public static MechaPropertyGrowth GetRootAsMechaPropertyGrowth(ByteBuffer _bb, MechaPropertyGrowth obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MechaPropertyGrowth __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ConfigPropValue? GrowthProp(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(ConfigPropValue).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ConfigPropValue[] GrowthProp()
	{
		return GrowthPropIter().ToArray();
	}

	public IEnumerable<ConfigPropValue> GrowthPropIter()
	{
		int length = GrowthPropLength;
		for (int i = 0; i < length; i++)
		{
			ConfigPropValue? configPropValue = GrowthProp(i);
			if (configPropValue.HasValue)
			{
				yield return configPropValue.Value;
			}
		}
	}
}
