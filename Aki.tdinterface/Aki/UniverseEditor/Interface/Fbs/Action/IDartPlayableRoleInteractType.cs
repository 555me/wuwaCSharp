using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDartPlayableRoleInteractType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartInteractType.Machine;
			}
			return (EDartInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CompetitorId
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

	public int TargetEntityId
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

	public static IDartPlayableRoleInteractType GetRootAsIDartPlayableRoleInteractType(ByteBuffer _bb)
	{
		return GetRootAsIDartPlayableRoleInteractType(_bb, default);
	}

	public static IDartPlayableRoleInteractType GetRootAsIDartPlayableRoleInteractType(ByteBuffer _bb, IDartPlayableRoleInteractType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartPlayableRoleInteractType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDartPlayableRoleInteractType> CreateIDartPlayableRoleInteractType(FlatBufferBuilder builder, EDartInteractType Type = EDartInteractType.Machine, int CompetitorId = 0, int TargetEntityId = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTargetEntityId(builder, TargetEntityId);
		AddCompetitorId(builder, CompetitorId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIDartPlayableRoleInteractType(builder);
	}

	public static void StartIDartPlayableRoleInteractType(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EDartInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompetitorId(FlatBufferBuilder builder, int competitorId)
	{
		builder.AddInt(1, competitorId, 0);
	}

	public static void AddTargetEntityId(FlatBufferBuilder builder, int targetEntityId)
	{
		builder.AddInt(2, targetEntityId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDartPlayableRoleInteractType> EndIDartPlayableRoleInteractType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartPlayableRoleInteractType>(builder.EndTable());
	}

	public IDartPlayableRoleInteractTypeT UnPack()
	{
		IDartPlayableRoleInteractTypeT dartPlayableRoleInteractTypeT = new IDartPlayableRoleInteractTypeT();
		UnPackTo(dartPlayableRoleInteractTypeT);
		return dartPlayableRoleInteractTypeT;
	}

	public void UnPackTo(IDartPlayableRoleInteractTypeT _o)
	{
		_o.Type = Type;
		_o.CompetitorId = CompetitorId;
		_o.TargetEntityId = TargetEntityId;
		_o.NullMask = NullMask;
	}

	public static Offset<IDartPlayableRoleInteractType> Pack(FlatBufferBuilder builder, IDartPlayableRoleInteractTypeT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDartPlayableRoleInteractType(builder, _o.Type, _o.CompetitorId, _o.TargetEntityId, _o.NullMask);
	}
}
