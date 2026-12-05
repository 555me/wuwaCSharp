using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMotorAutoEjectNextHookConfig : IFlatbufferObject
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

	public static IMotorAutoEjectNextHookConfig GetRootAsIMotorAutoEjectNextHookConfig(ByteBuffer _bb)
	{
		return GetRootAsIMotorAutoEjectNextHookConfig(_bb, default);
	}

	public static IMotorAutoEjectNextHookConfig GetRootAsIMotorAutoEjectNextHookConfig(ByteBuffer _bb, IMotorAutoEjectNextHookConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorAutoEjectNextHookConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMotorAutoEjectNextHookConfig> CreateIMotorAutoEjectNextHookConfig(FlatBufferBuilder builder, EMotorAutoEjectType Type = EMotorAutoEjectType.NextHook, int EntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndIMotorAutoEjectNextHookConfig(builder);
	}

	public static void StartIMotorAutoEjectNextHookConfig(FlatBufferBuilder builder)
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

	public static Offset<IMotorAutoEjectNextHookConfig> EndIMotorAutoEjectNextHookConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorAutoEjectNextHookConfig>(builder.EndTable());
	}

	public IMotorAutoEjectNextHookConfigT UnPack()
	{
		IMotorAutoEjectNextHookConfigT motorAutoEjectNextHookConfigT = new IMotorAutoEjectNextHookConfigT();
		UnPackTo(motorAutoEjectNextHookConfigT);
		return motorAutoEjectNextHookConfigT;
	}

	public void UnPackTo(IMotorAutoEjectNextHookConfigT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
	}

	public static Offset<IMotorAutoEjectNextHookConfig> Pack(FlatBufferBuilder builder, IMotorAutoEjectNextHookConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMotorAutoEjectNextHookConfig(builder, _o.Type, _o.EntityId);
	}
}
