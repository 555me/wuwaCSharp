using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISunSpiritGearPerformConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESunSpiritGearPerformType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESunSpiritGearPerformType.ToGearRelativePos;
			}
			return (ESunSpiritGearPerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISunSpiritGearPerformConfig GetRootAsISunSpiritGearPerformConfig(ByteBuffer _bb)
	{
		return GetRootAsISunSpiritGearPerformConfig(_bb, default);
	}

	public static ISunSpiritGearPerformConfig GetRootAsISunSpiritGearPerformConfig(ByteBuffer _bb, ISunSpiritGearPerformConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISunSpiritGearPerformConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISunSpiritGearPerformConfig> CreateISunSpiritGearPerformConfig(FlatBufferBuilder builder, ESunSpiritGearPerformType Type = ESunSpiritGearPerformType.ToGearRelativePos)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISunSpiritGearPerformConfig(builder);
	}

	public static void StartISunSpiritGearPerformConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESunSpiritGearPerformType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISunSpiritGearPerformConfig> EndISunSpiritGearPerformConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISunSpiritGearPerformConfig>(builder.EndTable());
	}

	public ISunSpiritGearPerformConfigT UnPack()
	{
		ISunSpiritGearPerformConfigT sunSpiritGearPerformConfigT = new ISunSpiritGearPerformConfigT();
		UnPackTo(sunSpiritGearPerformConfigT);
		return sunSpiritGearPerformConfigT;
	}

	public void UnPackTo(ISunSpiritGearPerformConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISunSpiritGearPerformConfig> Pack(FlatBufferBuilder builder, ISunSpiritGearPerformConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISunSpiritGearPerformConfig(builder, _o.Type);
	}
}
