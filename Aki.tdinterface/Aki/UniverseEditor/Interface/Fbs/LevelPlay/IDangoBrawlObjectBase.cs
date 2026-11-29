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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IDangoBrawlObjectBase> CreateIDangoBrawlObjectBase(FlatBufferBuilder builder, int Id = 0, ETwoDimensionLevelType Type = ETwoDimensionLevelType.Marble, Offset<ITwoDimensionTransform> TransformOffset = default(Offset<ITwoDimensionTransform>), EDangoBrawlObjectType SubType = EDangoBrawlObjectType.Bag, int DataId = 0, EDangoBrawlDirection Direction = EDangoBrawlDirection.Up, int TemplateId = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddTemplateId(builder, TemplateId);
		AddDataId(builder, DataId);
		AddTransform(builder, TransformOffset);
		AddId(builder, Id);
		AddDirection(builder, Direction);
		AddSubType(builder, SubType);
		AddType(builder, Type);
		return EndIDangoBrawlObjectBase(builder);
	}

	public static void StartIDangoBrawlObjectBase(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddType(FlatBufferBuilder builder, ETwoDimensionLevelType type)
	{
		builder.AddByte(1, (byte)type, (byte)0);
	}

	public static void AddTransform(FlatBufferBuilder builder, Offset<ITwoDimensionTransform> transformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, transformOffset.Value, 0);
	}

	public static void AddSubType(FlatBufferBuilder builder, EDangoBrawlObjectType subType)
	{
		builder.AddByte(3, (byte)subType, (byte)0);
	}

	public static void AddDataId(FlatBufferBuilder builder, int dataId)
	{
		builder.AddInt(4, dataId, 0);
	}

	public static void AddDirection(FlatBufferBuilder builder, EDangoBrawlDirection direction)
	{
		builder.AddByte(5, (byte)direction, (byte)0);
	}

	public static void AddTemplateId(FlatBufferBuilder builder, int templateId)
	{
		builder.AddInt(6, templateId, 0);
	}

	public static Offset<IDangoBrawlObjectBase> EndIDangoBrawlObjectBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDangoBrawlObjectBase>(builder.EndTable());
	}

	public IDangoBrawlObjectBaseT UnPack()
	{
		IDangoBrawlObjectBaseT dangoBrawlObjectBaseT = new IDangoBrawlObjectBaseT();
		UnPackTo(dangoBrawlObjectBaseT);
		return dangoBrawlObjectBaseT;
	}

	public void UnPackTo(IDangoBrawlObjectBaseT _o)
	{
		_o.Id = Id;
		_o.Type = Type;
		_o.Transform = (Transform.HasValue ? Transform.Value.UnPack() : null);
		_o.SubType = SubType;
		_o.DataId = DataId;
		_o.Direction = Direction;
		_o.TemplateId = TemplateId;
	}

	public static Offset<IDangoBrawlObjectBase> Pack(FlatBufferBuilder builder, IDangoBrawlObjectBaseT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITwoDimensionTransform> transformOffset = ((_o.Transform == null) ? default(Offset<ITwoDimensionTransform>) : ITwoDimensionTransform.Pack(builder, _o.Transform));
		return CreateIDangoBrawlObjectBase(builder, _o.Id, _o.Type, transformOffset, _o.SubType, _o.DataId, _o.Direction, _o.TemplateId);
	}
}
