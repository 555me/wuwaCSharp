using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayerEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetEntityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetEntityType.Target;
			}
			return (ETargetEntityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPlayerTargetType PlayerTargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPlayerTargetType.CurrentRole;
			}
			return (EPlayerTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IPlayerEntity GetRootAsIPlayerEntity(ByteBuffer _bb)
	{
		return GetRootAsIPlayerEntity(_bb, default);
	}

	public static IPlayerEntity GetRootAsIPlayerEntity(ByteBuffer _bb, IPlayerEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayerEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayerEntity> CreateIPlayerEntity(FlatBufferBuilder builder, ETargetEntityType Type = ETargetEntityType.Target, EPlayerTargetType PlayerTargetType = EPlayerTargetType.CurrentRole, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddPlayerTargetType(builder, PlayerTargetType);
		AddType(builder, Type);
		return EndIPlayerEntity(builder);
	}

	public static void StartIPlayerEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetEntityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPlayerTargetType(FlatBufferBuilder builder, EPlayerTargetType playerTargetType)
	{
		builder.AddByte(1, (byte)playerTargetType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IPlayerEntity> EndIPlayerEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayerEntity>(builder.EndTable());
	}

	public IPlayerEntityT UnPack()
	{
		IPlayerEntityT playerEntityT = new IPlayerEntityT();
		UnPackTo(playerEntityT);
		return playerEntityT;
	}

	public void UnPackTo(IPlayerEntityT _o)
	{
		_o.Type = Type;
		_o.PlayerTargetType = PlayerTargetType;
		_o.NullMask = NullMask;
	}

	public static Offset<IPlayerEntity> Pack(FlatBufferBuilder builder, IPlayerEntityT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlayerEntity(builder, _o.Type, _o.PlayerTargetType, _o.NullMask);
	}
}
