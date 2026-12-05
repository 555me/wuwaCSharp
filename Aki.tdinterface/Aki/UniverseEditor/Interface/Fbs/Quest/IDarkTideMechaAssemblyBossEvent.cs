using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDarkTideMechaAssemblyBossEvent : IFlatbufferObject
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

	public static IDarkTideMechaAssemblyBossEvent GetRootAsIDarkTideMechaAssemblyBossEvent(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideMechaAssemblyBossEvent(_bb, default);
	}

	public static IDarkTideMechaAssemblyBossEvent GetRootAsIDarkTideMechaAssemblyBossEvent(ByteBuffer _bb, IDarkTideMechaAssemblyBossEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideMechaAssemblyBossEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideMechaAssemblyBossEvent> CreateIDarkTideMechaAssemblyBossEvent(FlatBufferBuilder builder, EDarkTideBossEventType Type = EDarkTideBossEventType.XinjilemuChase)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDarkTideMechaAssemblyBossEvent(builder);
	}

	public static void StartIDarkTideMechaAssemblyBossEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDarkTideBossEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDarkTideMechaAssemblyBossEvent> EndIDarkTideMechaAssemblyBossEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideMechaAssemblyBossEvent>(builder.EndTable());
	}

	public IDarkTideMechaAssemblyBossEventT UnPack()
	{
		IDarkTideMechaAssemblyBossEventT darkTideMechaAssemblyBossEventT = new IDarkTideMechaAssemblyBossEventT();
		UnPackTo(darkTideMechaAssemblyBossEventT);
		return darkTideMechaAssemblyBossEventT;
	}

	public void UnPackTo(IDarkTideMechaAssemblyBossEventT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDarkTideMechaAssemblyBossEvent> Pack(FlatBufferBuilder builder, IDarkTideMechaAssemblyBossEventT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideMechaAssemblyBossEvent(builder, _o.Type);
	}
}
