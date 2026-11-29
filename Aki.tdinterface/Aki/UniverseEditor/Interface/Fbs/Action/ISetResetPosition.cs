using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetResetPosition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetTeleControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetTeleControlType.OpenGravity;
			}
			return (ESetTeleControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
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

	public int PositionEntityId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetResetPosition GetRootAsISetResetPosition(ByteBuffer _bb)
	{
		return GetRootAsISetResetPosition(_bb, default);
	}

	public static ISetResetPosition GetRootAsISetResetPosition(ByteBuffer _bb, ISetResetPosition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetResetPosition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetResetPosition> CreateISetResetPosition(FlatBufferBuilder builder, ESetTeleControlType Type = ESetTeleControlType.OpenGravity, int EntityId = 0, int PositionEntityId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPositionEntityId(builder, PositionEntityId);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndISetResetPosition(builder);
	}

	public static void StartISetResetPosition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESetTeleControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddPositionEntityId(FlatBufferBuilder builder, int positionEntityId)
	{
		builder.AddInt(2, positionEntityId, 0);
	}

	public static Offset<ISetResetPosition> EndISetResetPosition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetResetPosition>(builder.EndTable());
	}

	public ISetResetPositionT UnPack()
	{
		ISetResetPositionT setResetPositionT = new ISetResetPositionT();
		UnPackTo(setResetPositionT);
		return setResetPositionT;
	}

	public void UnPackTo(ISetResetPositionT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.PositionEntityId = PositionEntityId;
	}

	public static Offset<ISetResetPosition> Pack(FlatBufferBuilder builder, ISetResetPositionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetResetPosition(builder, _o.Type, _o.EntityId, _o.PositionEntityId);
	}
}
