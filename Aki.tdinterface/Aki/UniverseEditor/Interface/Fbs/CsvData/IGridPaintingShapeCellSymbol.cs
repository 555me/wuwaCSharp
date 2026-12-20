using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct IGridPaintingShapeCellSymbol : IFlatbufferObject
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

	public EGridPaintingCellType Type
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EGridPaintingCellType.Number;
			}
			return (EGridPaintingCellType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CellsLength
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

	public static IGridPaintingShapeCellSymbol GetRootAsIGridPaintingShapeCellSymbol(ByteBuffer _bb)
	{
		return GetRootAsIGridPaintingShapeCellSymbol(_bb, default);
	}

	public static IGridPaintingShapeCellSymbol GetRootAsIGridPaintingShapeCellSymbol(ByteBuffer _bb, IGridPaintingShapeCellSymbol obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGridPaintingShapeCellSymbol __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IGridPaintingShapeCellSymbol_CellsRow? Cells(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IGridPaintingShapeCellSymbol_CellsRow).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
