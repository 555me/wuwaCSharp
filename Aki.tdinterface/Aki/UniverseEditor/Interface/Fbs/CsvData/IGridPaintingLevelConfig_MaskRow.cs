using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct IGridPaintingLevelConfig_MaskRow : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ItemsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IGridPaintingLevelConfig_MaskRow GetRootAsIGridPaintingLevelConfig_MaskRow(ByteBuffer _bb)
	{
		return GetRootAsIGridPaintingLevelConfig_MaskRow(_bb, default);
	}

	public static IGridPaintingLevelConfig_MaskRow GetRootAsIGridPaintingLevelConfig_MaskRow(ByteBuffer _bb, IGridPaintingLevelConfig_MaskRow obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGridPaintingLevelConfig_MaskRow __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public bool Items(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return false;
		}
		return __p.bb.Get(__p.__vector(num) + j) != 0;
	}
}
