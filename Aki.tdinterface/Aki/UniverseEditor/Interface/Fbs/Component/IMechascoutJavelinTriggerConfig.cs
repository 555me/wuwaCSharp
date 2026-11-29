using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMechascoutJavelinTriggerConfig : IFlatbufferObject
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

	public static IMechascoutJavelinTriggerConfig GetRootAsIMechascoutJavelinTriggerConfig(ByteBuffer _bb)
	{
		return GetRootAsIMechascoutJavelinTriggerConfig(_bb, default);
	}

	public static IMechascoutJavelinTriggerConfig GetRootAsIMechascoutJavelinTriggerConfig(ByteBuffer _bb, IMechascoutJavelinTriggerConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechascoutJavelinTriggerConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMechascoutJavelinTriggerConfig> CreateIMechascoutJavelinTriggerConfig(FlatBufferBuilder builder, ETeleCtrlTriggerType Type = ETeleCtrlTriggerType.MechascoutJavelin)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMechascoutJavelinTriggerConfig(builder);
	}

	public static void StartIMechascoutJavelinTriggerConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleCtrlTriggerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMechascoutJavelinTriggerConfig> EndIMechascoutJavelinTriggerConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechascoutJavelinTriggerConfig>(builder.EndTable());
	}

	public IMechascoutJavelinTriggerConfigT UnPack()
	{
		IMechascoutJavelinTriggerConfigT mechascoutJavelinTriggerConfigT = new IMechascoutJavelinTriggerConfigT();
		UnPackTo(mechascoutJavelinTriggerConfigT);
		return mechascoutJavelinTriggerConfigT;
	}

	public void UnPackTo(IMechascoutJavelinTriggerConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMechascoutJavelinTriggerConfig> Pack(FlatBufferBuilder builder, IMechascoutJavelinTriggerConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMechascoutJavelinTriggerConfig(builder, _o.Type);
	}
}
