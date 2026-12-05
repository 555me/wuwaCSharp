using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISunSpiritGearPerformScaleUp : IFlatbufferObject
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

	public float Scale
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

	public IScaleUpSpiritPerformConfig? ScaleUpPerformConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IScaleUpSpiritPerformConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISunSpiritGearPerformScaleUp GetRootAsISunSpiritGearPerformScaleUp(ByteBuffer _bb)
	{
		return GetRootAsISunSpiritGearPerformScaleUp(_bb, default);
	}

	public static ISunSpiritGearPerformScaleUp GetRootAsISunSpiritGearPerformScaleUp(ByteBuffer _bb, ISunSpiritGearPerformScaleUp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISunSpiritGearPerformScaleUp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISunSpiritGearPerformScaleUp> CreateISunSpiritGearPerformScaleUp(FlatBufferBuilder builder, ESunSpiritGearPerformType Type = ESunSpiritGearPerformType.ToGearRelativePos, float Scale = 0f, Offset<IScaleUpSpiritPerformConfig> ScaleUpPerformConfigOffset = default(Offset<IScaleUpSpiritPerformConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddScaleUpPerformConfig(builder, ScaleUpPerformConfigOffset);
		AddScale(builder, Scale);
		AddType(builder, Type);
		return EndISunSpiritGearPerformScaleUp(builder);
	}

	public static void StartISunSpiritGearPerformScaleUp(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESunSpiritGearPerformType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddScale(FlatBufferBuilder builder, float scale)
	{
		builder.AddFloat(1, scale, 0.0);
	}

	public static void AddScaleUpPerformConfig(FlatBufferBuilder builder, Offset<IScaleUpSpiritPerformConfig> scaleUpPerformConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, scaleUpPerformConfigOffset.Value, 0);
	}

	public static Offset<ISunSpiritGearPerformScaleUp> EndISunSpiritGearPerformScaleUp(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISunSpiritGearPerformScaleUp>(builder.EndTable());
	}

	public ISunSpiritGearPerformScaleUpT UnPack()
	{
		ISunSpiritGearPerformScaleUpT sunSpiritGearPerformScaleUpT = new ISunSpiritGearPerformScaleUpT();
		UnPackTo(sunSpiritGearPerformScaleUpT);
		return sunSpiritGearPerformScaleUpT;
	}

	public void UnPackTo(ISunSpiritGearPerformScaleUpT _o)
	{
		_o.Type = Type;
		_o.Scale = Scale;
		_o.ScaleUpPerformConfig = (ScaleUpPerformConfig.HasValue ? ScaleUpPerformConfig.Value.UnPack() : null);
	}

	public static Offset<ISunSpiritGearPerformScaleUp> Pack(FlatBufferBuilder builder, ISunSpiritGearPerformScaleUpT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IScaleUpSpiritPerformConfig> scaleUpPerformConfigOffset = ((_o.ScaleUpPerformConfig == null) ? default(Offset<IScaleUpSpiritPerformConfig>) : IScaleUpSpiritPerformConfig.Pack(builder, _o.ScaleUpPerformConfig));
		return CreateISunSpiritGearPerformScaleUp(builder, _o.Type, _o.Scale, scaleUpPerformConfigOffset);
	}
}
