using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct IGridPaintingLevelExport : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Id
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

	public int GroupId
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

	public int LevelId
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

	public int Width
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

	public int Height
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

	public int MaskLength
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

	public int SolutionLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ColorsLength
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

	public int EdgeSymbolsTypeLength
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

	public int EdgeSymbolsLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CellSymbolsTypeLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CellSymbolsLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int GlobalRulesTypeLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int GlobalRulesLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int StartGuideGroupId
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IGridPaintingChase? Chase
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return default(IGridPaintingChase).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IGridPaintingLevelExport GetRootAsIGridPaintingLevelExport(ByteBuffer _bb)
	{
		return GetRootAsIGridPaintingLevelExport(_bb, default);
	}

	public static IGridPaintingLevelExport GetRootAsIGridPaintingLevelExport(ByteBuffer _bb, IGridPaintingLevelExport obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGridPaintingLevelExport __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IGridPaintingLevelExport_MaskRow? Mask(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IGridPaintingLevelExport_MaskRow).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IGridPaintingLevelExport_SolutionRow? Solution(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IGridPaintingLevelExport_SolutionRow).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public EGridPaintingColor Colors(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return EGridPaintingColor.Red;
		}
		return (EGridPaintingColor)__p.bb.Get(__p.__vector(num) + j);
	}

	public TGridPaintingEdgeSymbol EdgeSymbolsType(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return TGridPaintingEdgeSymbol.NONE;
		}
		return (TGridPaintingEdgeSymbol)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? EdgeSymbols<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TGridPaintingCellSymbol CellSymbolsType(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return TGridPaintingCellSymbol.NONE;
		}
		return (TGridPaintingCellSymbol)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? CellSymbols<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TGridPaintingGlobalRule GlobalRulesType(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return TGridPaintingGlobalRule.NONE;
		}
		return (TGridPaintingGlobalRule)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? GlobalRules<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
