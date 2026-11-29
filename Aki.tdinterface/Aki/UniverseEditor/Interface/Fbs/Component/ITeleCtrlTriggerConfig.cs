using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITeleCtrlTriggerConfig : IFlatbufferObject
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

	public static ITeleCtrlTriggerConfig GetRootAsITeleCtrlTriggerConfig(ByteBuffer _bb)
	{
		return GetRootAsITeleCtrlTriggerConfig(_bb, default);
	}

	public static ITeleCtrlTriggerConfig GetRootAsITeleCtrlTriggerConfig(ByteBuffer _bb, ITeleCtrlTriggerConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleCtrlTriggerConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleCtrlTriggerConfig> CreateITeleCtrlTriggerConfig(FlatBufferBuilder builder, ETeleCtrlTriggerType Type = ETeleCtrlTriggerType.MechascoutJavelin)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITeleCtrlTriggerConfig(builder);
	}

	public static void StartITeleCtrlTriggerConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleCtrlTriggerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITeleCtrlTriggerConfig> EndITeleCtrlTriggerConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleCtrlTriggerConfig>(builder.EndTable());
	}

	public ITeleCtrlTriggerConfigT UnPack()
	{
		ITeleCtrlTriggerConfigT teleCtrlTriggerConfigT = new ITeleCtrlTriggerConfigT();
		UnPackTo(teleCtrlTriggerConfigT);
		return teleCtrlTriggerConfigT;
	}

	public void UnPackTo(ITeleCtrlTriggerConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITeleCtrlTriggerConfig> Pack(FlatBufferBuilder builder, ITeleCtrlTriggerConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITeleCtrlTriggerConfig(builder, _o.Type);
	}
}
