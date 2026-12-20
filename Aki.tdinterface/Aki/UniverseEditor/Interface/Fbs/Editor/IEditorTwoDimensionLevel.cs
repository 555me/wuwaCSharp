using Aki.UniverseEditor.Interface.Fbs.LevelPlay;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IEditorTwoDimensionLevel : IFlatbufferObject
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

	public ETwoDimensionLevelType Type
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ETwoDimensionLevelType.Marble;
			}
			return (ETwoDimensionLevelType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ItemListTypeLength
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

	public int ItemListLength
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

	public static IEditorTwoDimensionLevel GetRootAsIEditorTwoDimensionLevel(ByteBuffer _bb)
	{
		return GetRootAsIEditorTwoDimensionLevel(_bb, default);
	}

	public static IEditorTwoDimensionLevel GetRootAsIEditorTwoDimensionLevel(ByteBuffer _bb, IEditorTwoDimensionLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEditorTwoDimensionLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTwoDimensionItem ItemListType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TTwoDimensionItem.NONE;
		}
		return (TTwoDimensionItem)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? ItemList<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
