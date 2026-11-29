using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TrailPhantomProp : IFlatbufferObject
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

	public int Level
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

	public ConfigPropValue? MainProp
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ConfigPropValue).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ConfigPropValue? BreachProp
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ConfigPropValue).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int SubPropLength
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

	public int MainPropsLength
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

	public int MainPropGrowth
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SubPropsLength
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

	public int SubPropListLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FetterGroupId
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SkinItemId
	{
		get
		{
			int num = __p.__offset(24);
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

	public static TrailPhantomProp GetRootAsTrailPhantomProp(ByteBuffer _bb)
	{
		return GetRootAsTrailPhantomProp(_bb, default);
	}

	public static TrailPhantomProp GetRootAsTrailPhantomProp(ByteBuffer _bb, TrailPhantomProp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TrailPhantomProp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ConfigPropValue? SubProp(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(ConfigPropValue).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int MainProps(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMainPropsBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetMainPropsArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public IntArray? SubProps(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int SubPropList(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSubPropListBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetSubPropListArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int[] MainProps()
	{
		return GetMainPropsArray();
	}

	public IEnumerable<int> MainPropsIter()
	{
		int length = MainPropsLength;
		for (int i = 0; i < length; i++)
		{
			yield return MainProps(i);
		}
	}

	public ConfigPropValue[] SubProp()
	{
		return SubPropIter().ToArray();
	}

	public IEnumerable<ConfigPropValue> SubPropIter()
	{
		int length = SubPropLength;
		for (int i = 0; i < length; i++)
		{
			ConfigPropValue? configPropValue = SubProp(i);
			if (configPropValue.HasValue)
			{
				yield return configPropValue.Value;
			}
		}
	}

	public int[] SubPropList()
	{
		return GetSubPropListArray();
	}

	public IEnumerable<int> SubPropListIter()
	{
		int length = SubPropListLength;
		for (int i = 0; i < length; i++)
		{
			yield return SubPropList(i);
		}
	}

	public IntArray[] SubProps()
	{
		return SubPropsIter().ToArray();
	}

	public IEnumerable<IntArray> SubPropsIter()
	{
		int length = SubPropsLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = SubProps(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}
}
