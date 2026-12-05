using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IMarbleItemLevelBase : IFlatbufferObject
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

	public EMarbleItemType SubType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EMarbleItemType.CommonItem;
			}
			return (EMarbleItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMarbleItemLevelBase GetRootAsIMarbleItemLevelBase(ByteBuffer _bb)
	{
		return GetRootAsIMarbleItemLevelBase(_bb, default);
	}

	public static IMarbleItemLevelBase GetRootAsIMarbleItemLevelBase(ByteBuffer _bb, IMarbleItemLevelBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMarbleItemLevelBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMarbleItemLevelBase> CreateIMarbleItemLevelBase(FlatBufferBuilder builder, int Id = 0, ETwoDimensionLevelType Type = ETwoDimensionLevelType.Marble, Offset<ITwoDimensionTransform> TransformOffset = default(Offset<ITwoDimensionTransform>), EMarbleItemType SubType = EMarbleItemType.CommonItem)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTransform(builder, TransformOffset);
		AddId(builder, Id);
		AddSubType(builder, SubType);
		AddType(builder, Type);
		return EndIMarbleItemLevelBase(builder);
	}

	public static void StartIMarbleItemLevelBase(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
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

	public static void AddSubType(FlatBufferBuilder builder, EMarbleItemType subType)
	{
		builder.AddByte(3, (byte)subType, (byte)0);
	}

	public static Offset<IMarbleItemLevelBase> EndIMarbleItemLevelBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMarbleItemLevelBase>(builder.EndTable());
	}

	public IMarbleItemLevelBaseT UnPack()
	{
		IMarbleItemLevelBaseT marbleItemLevelBaseT = new IMarbleItemLevelBaseT();
		UnPackTo(marbleItemLevelBaseT);
		return marbleItemLevelBaseT;
	}

	public void UnPackTo(IMarbleItemLevelBaseT _o)
	{
		_o.Id = Id;
		_o.Type = Type;
		_o.Transform = (Transform.HasValue ? Transform.Value.UnPack() : null);
		_o.SubType = SubType;
	}

	public static Offset<IMarbleItemLevelBase> Pack(FlatBufferBuilder builder, IMarbleItemLevelBaseT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITwoDimensionTransform> transformOffset = ((_o.Transform == null) ? default(Offset<ITwoDimensionTransform>) : ITwoDimensionTransform.Pack(builder, _o.Transform));
		return CreateIMarbleItemLevelBase(builder, _o.Id, _o.Type, transformOffset, _o.SubType);
	}
}
