using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct IGridPaintingGreaterEdgeSymbol : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int X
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

	public int Y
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

	public EGridPaintingEdgeDirection Dir
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EGridPaintingEdgeDirection.Right;
			}
			return (EGridPaintingEdgeDirection)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EGridPaintingEdgeType Type
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EGridPaintingEdgeType.Separator;
			}
			return (EGridPaintingEdgeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EGridPaintingSmallerSide Smaller
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EGridPaintingSmallerSide.A;
			}
			return (EGridPaintingSmallerSide)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IGridPaintingGreaterEdgeSymbol GetRootAsIGridPaintingGreaterEdgeSymbol(ByteBuffer _bb)
	{
		return GetRootAsIGridPaintingGreaterEdgeSymbol(_bb, default);
	}

	public static IGridPaintingGreaterEdgeSymbol GetRootAsIGridPaintingGreaterEdgeSymbol(ByteBuffer _bb, IGridPaintingGreaterEdgeSymbol obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGridPaintingGreaterEdgeSymbol __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
