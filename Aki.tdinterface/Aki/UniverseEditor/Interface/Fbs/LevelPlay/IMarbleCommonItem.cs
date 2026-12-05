using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IMarbleCommonItem : IFlatbufferObject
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

	public int AwakenWave
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DestroyWave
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

	public static IMarbleCommonItem GetRootAsIMarbleCommonItem(ByteBuffer _bb)
	{
		return GetRootAsIMarbleCommonItem(_bb, default);
	}

	public static IMarbleCommonItem GetRootAsIMarbleCommonItem(ByteBuffer _bb, IMarbleCommonItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMarbleCommonItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMarbleCommonItem> CreateIMarbleCommonItem(FlatBufferBuilder builder, int Id = 0, ETwoDimensionLevelType Type = ETwoDimensionLevelType.Marble, Offset<ITwoDimensionTransform> TransformOffset = default(Offset<ITwoDimensionTransform>), EMarbleItemType SubType = EMarbleItemType.CommonItem, int DataId = 0, int AwakenWave = 0, int DestroyWave = 0)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddDestroyWave(builder, DestroyWave);
		AddAwakenWave(builder, AwakenWave);
		AddDataId(builder, DataId);
		AddTransform(builder, TransformOffset);
		AddId(builder, Id);
		AddSubType(builder, SubType);
		AddType(builder, Type);
		return EndIMarbleCommonItem(builder);
	}

	public static void StartIMarbleCommonItem(FlatBufferBuilder builder)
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

	public static void AddSubType(FlatBufferBuilder builder, EMarbleItemType subType)
	{
		builder.AddByte(3, (byte)subType, (byte)0);
	}

	public static void AddDataId(FlatBufferBuilder builder, int dataId)
	{
		builder.AddInt(4, dataId, 0);
	}

	public static void AddAwakenWave(FlatBufferBuilder builder, int awakenWave)
	{
		builder.AddInt(5, awakenWave, 0);
	}

	public static void AddDestroyWave(FlatBufferBuilder builder, int destroyWave)
	{
		builder.AddInt(6, destroyWave, 0);
	}

	public static Offset<IMarbleCommonItem> EndIMarbleCommonItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMarbleCommonItem>(builder.EndTable());
	}

	public IMarbleCommonItemT UnPack()
	{
		IMarbleCommonItemT marbleCommonItemT = new IMarbleCommonItemT();
		UnPackTo(marbleCommonItemT);
		return marbleCommonItemT;
	}

	public void UnPackTo(IMarbleCommonItemT _o)
	{
		_o.Id = Id;
		_o.Type = Type;
		_o.Transform = (Transform.HasValue ? Transform.Value.UnPack() : null);
		_o.SubType = SubType;
		_o.DataId = DataId;
		_o.AwakenWave = AwakenWave;
		_o.DestroyWave = DestroyWave;
	}

	public static Offset<IMarbleCommonItem> Pack(FlatBufferBuilder builder, IMarbleCommonItemT _o)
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
		return CreateIMarbleCommonItem(builder, _o.Id, _o.Type, transformOffset, _o.SubType, _o.DataId, _o.AwakenWave, _o.DestroyWave);
	}
}
