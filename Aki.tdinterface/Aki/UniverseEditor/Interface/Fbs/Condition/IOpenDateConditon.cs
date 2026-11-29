using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IOpenDateConditon : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAccessQuestCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAccessQuestCondition.ExploreLevel;
			}
			return (EAccessQuestCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DateId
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

	public EQuestOpenDateType OpenType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EQuestOpenDateType.AfterBeginTime;
			}
			return (EQuestOpenDateType)__p.bb.Get(num + __p.bb_pos);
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

	public static IOpenDateConditon GetRootAsIOpenDateConditon(ByteBuffer _bb)
	{
		return GetRootAsIOpenDateConditon(_bb, default);
	}

	public static IOpenDateConditon GetRootAsIOpenDateConditon(ByteBuffer _bb, IOpenDateConditon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenDateConditon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOpenDateConditon> CreateIOpenDateConditon(FlatBufferBuilder builder, EAccessQuestCondition Type = EAccessQuestCondition.ExploreLevel, int DateId = 0, EQuestOpenDateType OpenType = EQuestOpenDateType.AfterBeginTime, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDateId(builder, DateId);
		AddNullMask(builder, NullMask);
		AddOpenType(builder, OpenType);
		AddType(builder, Type);
		return EndIOpenDateConditon(builder);
	}

	public static void StartIOpenDateConditon(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EAccessQuestCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDateId(FlatBufferBuilder builder, int dateId)
	{
		builder.AddInt(1, dateId, 0);
	}

	public static void AddOpenType(FlatBufferBuilder builder, EQuestOpenDateType openType)
	{
		builder.AddByte(2, (byte)openType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IOpenDateConditon> EndIOpenDateConditon(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenDateConditon>(builder.EndTable());
	}

	public IOpenDateConditonT UnPack()
	{
		IOpenDateConditonT openDateConditonT = new IOpenDateConditonT();
		UnPackTo(openDateConditonT);
		return openDateConditonT;
	}

	public void UnPackTo(IOpenDateConditonT _o)
	{
		_o.Type = Type;
		_o.DateId = DateId;
		_o.OpenType = OpenType;
		_o.NullMask = NullMask;
	}

	public static Offset<IOpenDateConditon> Pack(FlatBufferBuilder builder, IOpenDateConditonT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOpenDateConditon(builder, _o.Type, _o.DateId, _o.OpenType, _o.NullMask);
	}
}
