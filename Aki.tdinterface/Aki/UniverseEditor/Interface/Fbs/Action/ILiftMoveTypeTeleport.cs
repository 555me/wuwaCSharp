using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiftMoveTypeTeleport : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiftMoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiftMoveType.Default;
			}
			return (ELiftMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float StartTeleportOffsetDistance
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float EndTeleportOffsetDistance
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool SendTeleportEvent
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float TeleportStartEventOffsetDistance
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiftMoveTypeTeleport GetRootAsILiftMoveTypeTeleport(ByteBuffer _bb)
	{
		return GetRootAsILiftMoveTypeTeleport(_bb, default);
	}

	public static ILiftMoveTypeTeleport GetRootAsILiftMoveTypeTeleport(ByteBuffer _bb, ILiftMoveTypeTeleport obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiftMoveTypeTeleport __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiftMoveTypeTeleport> CreateILiftMoveTypeTeleport(FlatBufferBuilder builder, ELiftMoveType Type = ELiftMoveType.Default, float StartTeleportOffsetDistance = 0f, float EndTeleportOffsetDistance = 0f, bool SendTeleportEvent = false, float TeleportStartEventOffsetDistance = 0f)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTeleportStartEventOffsetDistance(builder, TeleportStartEventOffsetDistance);
		AddEndTeleportOffsetDistance(builder, EndTeleportOffsetDistance);
		AddStartTeleportOffsetDistance(builder, StartTeleportOffsetDistance);
		AddSendTeleportEvent(builder, SendTeleportEvent);
		AddType(builder, Type);
		return EndILiftMoveTypeTeleport(builder);
	}

	public static void StartILiftMoveTypeTeleport(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ELiftMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStartTeleportOffsetDistance(FlatBufferBuilder builder, float startTeleportOffsetDistance)
	{
		builder.AddFloat(1, startTeleportOffsetDistance, 0.0);
	}

	public static void AddEndTeleportOffsetDistance(FlatBufferBuilder builder, float endTeleportOffsetDistance)
	{
		builder.AddFloat(2, endTeleportOffsetDistance, 0.0);
	}

	public static void AddSendTeleportEvent(FlatBufferBuilder builder, bool sendTeleportEvent)
	{
		builder.AddBool(3, sendTeleportEvent, false);
	}

	public static void AddTeleportStartEventOffsetDistance(FlatBufferBuilder builder, float teleportStartEventOffsetDistance)
	{
		builder.AddFloat(4, teleportStartEventOffsetDistance, 0.0);
	}

	public static Offset<ILiftMoveTypeTeleport> EndILiftMoveTypeTeleport(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiftMoveTypeTeleport>(builder.EndTable());
	}

	public ILiftMoveTypeTeleportT UnPack()
	{
		ILiftMoveTypeTeleportT liftMoveTypeTeleportT = new ILiftMoveTypeTeleportT();
		UnPackTo(liftMoveTypeTeleportT);
		return liftMoveTypeTeleportT;
	}

	public void UnPackTo(ILiftMoveTypeTeleportT _o)
	{
		_o.Type = Type;
		_o.StartTeleportOffsetDistance = StartTeleportOffsetDistance;
		_o.EndTeleportOffsetDistance = EndTeleportOffsetDistance;
		_o.SendTeleportEvent = SendTeleportEvent;
		_o.TeleportStartEventOffsetDistance = TeleportStartEventOffsetDistance;
	}

	public static Offset<ILiftMoveTypeTeleport> Pack(FlatBufferBuilder builder, ILiftMoveTypeTeleportT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiftMoveTypeTeleport(builder, _o.Type, _o.StartTeleportOffsetDistance, _o.EndTeleportOffsetDistance, _o.SendTeleportEvent, _o.TeleportStartEventOffsetDistance);
	}
}
