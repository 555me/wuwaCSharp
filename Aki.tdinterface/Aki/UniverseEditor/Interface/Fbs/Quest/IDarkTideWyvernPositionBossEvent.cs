using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDarkTideWyvernPositionBossEvent : IFlatbufferObject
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

	public static IDarkTideWyvernPositionBossEvent GetRootAsIDarkTideWyvernPositionBossEvent(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideWyvernPositionBossEvent(_bb, default);
	}

	public static IDarkTideWyvernPositionBossEvent GetRootAsIDarkTideWyvernPositionBossEvent(ByteBuffer _bb, IDarkTideWyvernPositionBossEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideWyvernPositionBossEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideWyvernPositionBossEvent> CreateIDarkTideWyvernPositionBossEvent(FlatBufferBuilder builder, EDarkTideBossEventType Type = EDarkTideBossEventType.XinjilemuChase)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDarkTideWyvernPositionBossEvent(builder);
	}

	public static void StartIDarkTideWyvernPositionBossEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDarkTideBossEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDarkTideWyvernPositionBossEvent> EndIDarkTideWyvernPositionBossEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideWyvernPositionBossEvent>(builder.EndTable());
	}

	public IDarkTideWyvernPositionBossEventT UnPack()
	{
		IDarkTideWyvernPositionBossEventT darkTideWyvernPositionBossEventT = new IDarkTideWyvernPositionBossEventT();
		UnPackTo(darkTideWyvernPositionBossEventT);
		return darkTideWyvernPositionBossEventT;
	}

	public void UnPackTo(IDarkTideWyvernPositionBossEventT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDarkTideWyvernPositionBossEvent> Pack(FlatBufferBuilder builder, IDarkTideWyvernPositionBossEventT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideWyvernPositionBossEvent(builder, _o.Type);
	}
}
