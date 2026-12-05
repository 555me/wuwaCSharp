using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEntityVarContext : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVarContext Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVarContext.None;
			}
			return (EVarContext)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public EEntityVarMatchType MatchType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EEntityVarMatchType.EntityId;
			}
			return (EEntityVarMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityVarContext GetRootAsIEntityVarContext(ByteBuffer _bb)
	{
		return GetRootAsIEntityVarContext(_bb, default);
	}

	public static IEntityVarContext GetRootAsIEntityVarContext(ByteBuffer _bb, IEntityVarContext obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityVarContext __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityVarContext> CreateIEntityVarContext(FlatBufferBuilder builder, EVarContext Type = EVarContext.None, int Id = 0, EEntityVarMatchType MatchType = EEntityVarMatchType.EntityId, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddMatchType(builder, MatchType);
		AddType(builder, Type);
		return EndIEntityVarContext(builder);
	}

	public static void StartIEntityVarContext(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EVarContext type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddMatchType(FlatBufferBuilder builder, EEntityVarMatchType matchType)
	{
		builder.AddByte(2, (byte)matchType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IEntityVarContext> EndIEntityVarContext(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityVarContext>(builder.EndTable());
	}

	public IEntityVarContextT UnPack()
	{
		IEntityVarContextT entityVarContextT = new IEntityVarContextT();
		UnPackTo(entityVarContextT);
		return entityVarContextT;
	}

	public void UnPackTo(IEntityVarContextT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.MatchType = MatchType;
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityVarContext> Pack(FlatBufferBuilder builder, IEntityVarContextT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEntityVarContext(builder, _o.Type, _o.Id, _o.MatchType, _o.NullMask);
	}
}
