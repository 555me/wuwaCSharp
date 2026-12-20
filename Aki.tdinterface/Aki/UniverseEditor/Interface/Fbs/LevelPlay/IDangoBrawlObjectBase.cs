using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDangoBrawlObjectBase : IFlatbufferObject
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

	public ITwoDimensionTransform? Transform
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ITwoDimensionTransform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EDangoBrawlObjectType SubType
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EDangoBrawlDirection Direction
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return EDangoBrawlDirection.Up;
			}
			return (EDangoBrawlDirection)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TemplateId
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

	public static IDangoBrawlObjectBase GetRootAsIDangoBrawlObjectBase(ByteBuffer _bb)
	{
		return GetRootAsIDangoBrawlObjectBase(_bb, default);
	}

	public static IDangoBrawlObjectBase GetRootAsIDangoBrawlObjectBase(ByteBuffer _bb, IDangoBrawlObjectBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDangoBrawlObjectBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
