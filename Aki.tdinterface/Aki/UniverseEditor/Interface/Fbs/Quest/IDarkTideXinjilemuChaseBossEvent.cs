using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDarkTideXinjilemuChaseBossEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDarkTideBossEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDarkTideBossEventType.XinjilemuChase;
			}
			return (EDarkTideBossEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideXinjilemuChaseBossEvent GetRootAsIDarkTideXinjilemuChaseBossEvent(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideXinjilemuChaseBossEvent(_bb, default);
	}

	public static IDarkTideXinjilemuChaseBossEvent GetRootAsIDarkTideXinjilemuChaseBossEvent(ByteBuffer _bb, IDarkTideXinjilemuChaseBossEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideXinjilemuChaseBossEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideXinjilemuChaseBossEvent> CreateIDarkTideXinjilemuChaseBossEvent(FlatBufferBuilder builder, EDarkTideBossEventType Type = EDarkTideBossEventType.XinjilemuChase)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDarkTideXinjilemuChaseBossEvent(builder);
	}

	public static void StartIDarkTideXinjilemuChaseBossEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDarkTideBossEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDarkTideXinjilemuChaseBossEvent> EndIDarkTideXinjilemuChaseBossEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideXinjilemuChaseBossEvent>(builder.EndTable());
	}

	public IDarkTideXinjilemuChaseBossEventT UnPack()
	{
		IDarkTideXinjilemuChaseBossEventT darkTideXinjilemuChaseBossEventT = new IDarkTideXinjilemuChaseBossEventT();
		UnPackTo(darkTideXinjilemuChaseBossEventT);
		return darkTideXinjilemuChaseBossEventT;
	}

	public void UnPackTo(IDarkTideXinjilemuChaseBossEventT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDarkTideXinjilemuChaseBossEvent> Pack(FlatBufferBuilder builder, IDarkTideXinjilemuChaseBossEventT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideXinjilemuChaseBossEvent(builder, _o.Type);
	}
}
