using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFrequencyPaintConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EntityState
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TFrequencyPaintLineOption LineTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TFrequencyPaintLineOption.NONE;
			}
			return (TFrequencyPaintLineOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RangesTypeLength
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

	public int RangesLength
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

	public int SuccessActionsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IFrequencyPaintConfig GetRootAsIFrequencyPaintConfig(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyPaintConfig(_bb, default);
	}

	public static IFrequencyPaintConfig GetRootAsIFrequencyPaintConfig(ByteBuffer _bb, IFrequencyPaintConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyPaintConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? LineType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFrequencyPaintConnectLine LineTypeAsIFrequencyPaintConnectLine()
	{
		return this.LineType<IFrequencyPaintConnectLine>().Value;
	}

	public IFrequencyPaintEncloseLine LineTypeAsIFrequencyPaintEncloseLine()
	{
		return this.LineType<IFrequencyPaintEncloseLine>().Value;
	}

	public IFrequencyPaintStraightLine LineTypeAsIFrequencyPaintStraightLine()
	{
		return this.LineType<IFrequencyPaintStraightLine>().Value;
	}

	public IFrequencyPaintStrokeLine LineTypeAsIFrequencyPaintStrokeLine()
	{
		return this.LineType<IFrequencyPaintStrokeLine>().Value;
	}

	public TFrequencyPaintRange RangesType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TFrequencyPaintRange.NONE;
		}
		return (TFrequencyPaintRange)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? Ranges<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public IActionInfo? SuccessActions(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
