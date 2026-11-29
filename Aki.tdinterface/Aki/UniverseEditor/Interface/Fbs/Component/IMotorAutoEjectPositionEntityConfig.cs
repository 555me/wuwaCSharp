using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMotorAutoEjectPositionEntityConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorAutoEjectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorAutoEjectType.NextHook;
			}
			return (EMotorAutoEjectType)__p.bb.Get(num + __p.bb_pos);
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMotorAutoEjectPositionEntityConfig GetRootAsIMotorAutoEjectPositionEntityConfig(ByteBuffer _bb)
	{
		return GetRootAsIMotorAutoEjectPositionEntityConfig(_bb, default);
	}

	public static IMotorAutoEjectPositionEntityConfig GetRootAsIMotorAutoEjectPositionEntityConfig(ByteBuffer _bb, IMotorAutoEjectPositionEntityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorAutoEjectPositionEntityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMotorAutoEjectPositionEntityConfig> CreateIMotorAutoEjectPositionEntityConfig(FlatBufferBuilder builder, EMotorAutoEjectType Type = EMotorAutoEjectType.NextHook, int EntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndIMotorAutoEjectPositionEntityConfig(builder);
	}

	public static void StartIMotorAutoEjectPositionEntityConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorAutoEjectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static Offset<IMotorAutoEjectPositionEntityConfig> EndIMotorAutoEjectPositionEntityConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorAutoEjectPositionEntityConfig>(builder.EndTable());
	}

	public IMotorAutoEjectPositionEntityConfigT UnPack()
	{
		IMotorAutoEjectPositionEntityConfigT motorAutoEjectPositionEntityConfigT = new IMotorAutoEjectPositionEntityConfigT();
		UnPackTo(motorAutoEjectPositionEntityConfigT);
		return motorAutoEjectPositionEntityConfigT;
	}

	public void UnPackTo(IMotorAutoEjectPositionEntityConfigT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
	}

	public static Offset<IMotorAutoEjectPositionEntityConfig> Pack(FlatBufferBuilder builder, IMotorAutoEjectPositionEntityConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMotorAutoEjectPositionEntityConfig(builder, _o.Type, _o.EntityId);
	}
}
