using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDangoBrawlObjectTemplate : IFlatbufferObject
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

	public EDangoBrawlObjectType SubType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDangoBrawlObjectType.Bag;
			}
			return (EDangoBrawlObjectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DataId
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

	public IVector2? LinkCenterOffset
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ShapeCellsLength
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

	public int StarCellsLength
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

	public static IDangoBrawlObjectTemplate GetRootAsIDangoBrawlObjectTemplate(ByteBuffer _bb)
	{
		return GetRootAsIDangoBrawlObjectTemplate(_bb, default);
	}

	public static IDangoBrawlObjectTemplate GetRootAsIDangoBrawlObjectTemplate(ByteBuffer _bb, IDangoBrawlObjectTemplate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDangoBrawlObjectTemplate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IIntVector2? ShapeCells(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IIntVector2).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IIntVector2? StarCells(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IIntVector2).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
