using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMechascoutExplosiveBarrelTriggerConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleCtrlTriggerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleCtrlTriggerType.MechascoutJavelin;
			}
			return (ETeleCtrlTriggerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMechascoutExplosiveBarrelTriggerConfig GetRootAsIMechascoutExplosiveBarrelTriggerConfig(ByteBuffer _bb)
	{
		return GetRootAsIMechascoutExplosiveBarrelTriggerConfig(_bb, default);
	}

	public static IMechascoutExplosiveBarrelTriggerConfig GetRootAsIMechascoutExplosiveBarrelTriggerConfig(ByteBuffer _bb, IMechascoutExplosiveBarrelTriggerConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechascoutExplosiveBarrelTriggerConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMechascoutExplosiveBarrelTriggerConfig> CreateIMechascoutExplosiveBarrelTriggerConfig(FlatBufferBuilder builder, ETeleCtrlTriggerType Type = ETeleCtrlTriggerType.MechascoutJavelin)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMechascoutExplosiveBarrelTriggerConfig(builder);
	}

	public static void StartIMechascoutExplosiveBarrelTriggerConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleCtrlTriggerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMechascoutExplosiveBarrelTriggerConfig> EndIMechascoutExplosiveBarrelTriggerConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechascoutExplosiveBarrelTriggerConfig>(builder.EndTable());
	}

	public IMechascoutExplosiveBarrelTriggerConfigT UnPack()
	{
		IMechascoutExplosiveBarrelTriggerConfigT mechascoutExplosiveBarrelTriggerConfigT = new IMechascoutExplosiveBarrelTriggerConfigT();
		UnPackTo(mechascoutExplosiveBarrelTriggerConfigT);
		return mechascoutExplosiveBarrelTriggerConfigT;
	}

	public void UnPackTo(IMechascoutExplosiveBarrelTriggerConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMechascoutExplosiveBarrelTriggerConfig> Pack(FlatBufferBuilder builder, IMechascoutExplosiveBarrelTriggerConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMechascoutExplosiveBarrelTriggerConfig(builder, _o.Type);
	}
}
