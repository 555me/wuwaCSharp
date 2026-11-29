using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISingleAxisSpringArmSoftZoneConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float MaxOffsetDistance
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MinOffsetDistance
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

	public float MaxInterpolationSpeed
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

	public float MinInterpolationSpeed
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ISingleAxisSpringArmSoftZoneConfig GetRootAsISingleAxisSpringArmSoftZoneConfig(ByteBuffer _bb)
	{
		return GetRootAsISingleAxisSpringArmSoftZoneConfig(_bb, default);
	}

	public static ISingleAxisSpringArmSoftZoneConfig GetRootAsISingleAxisSpringArmSoftZoneConfig(ByteBuffer _bb, ISingleAxisSpringArmSoftZoneConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISingleAxisSpringArmSoftZoneConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISingleAxisSpringArmSoftZoneConfig> CreateISingleAxisSpringArmSoftZoneConfig(FlatBufferBuilder builder, float MaxOffsetDistance = 0f, float MinOffsetDistance = 0f, float MaxInterpolationSpeed = 0f, float MinInterpolationSpeed = 0f, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMinInterpolationSpeed(builder, MinInterpolationSpeed);
		AddMaxInterpolationSpeed(builder, MaxInterpolationSpeed);
		AddMinOffsetDistance(builder, MinOffsetDistance);
		AddMaxOffsetDistance(builder, MaxOffsetDistance);
		AddNullMask(builder, NullMask);
		return EndISingleAxisSpringArmSoftZoneConfig(builder);
	}

	public static void StartISingleAxisSpringArmSoftZoneConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddMaxOffsetDistance(FlatBufferBuilder builder, float maxOffsetDistance)
	{
		builder.AddFloat(0, maxOffsetDistance, 0.0);
	}

	public static void AddMinOffsetDistance(FlatBufferBuilder builder, float minOffsetDistance)
	{
		builder.AddFloat(1, minOffsetDistance, 0.0);
	}

	public static void AddMaxInterpolationSpeed(FlatBufferBuilder builder, float maxInterpolationSpeed)
	{
		builder.AddFloat(2, maxInterpolationSpeed, 0.0);
	}

	public static void AddMinInterpolationSpeed(FlatBufferBuilder builder, float minInterpolationSpeed)
	{
		builder.AddFloat(3, minInterpolationSpeed, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ISingleAxisSpringArmSoftZoneConfig> EndISingleAxisSpringArmSoftZoneConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISingleAxisSpringArmSoftZoneConfig>(builder.EndTable());
	}

	public ISingleAxisSpringArmSoftZoneConfigT UnPack()
	{
		ISingleAxisSpringArmSoftZoneConfigT singleAxisSpringArmSoftZoneConfigT = new ISingleAxisSpringArmSoftZoneConfigT();
		UnPackTo(singleAxisSpringArmSoftZoneConfigT);
		return singleAxisSpringArmSoftZoneConfigT;
	}

	public void UnPackTo(ISingleAxisSpringArmSoftZoneConfigT _o)
	{
		_o.MaxOffsetDistance = MaxOffsetDistance;
		_o.MinOffsetDistance = MinOffsetDistance;
		_o.MaxInterpolationSpeed = MaxInterpolationSpeed;
		_o.MinInterpolationSpeed = MinInterpolationSpeed;
		_o.NullMask = NullMask;
	}

	public static Offset<ISingleAxisSpringArmSoftZoneConfig> Pack(FlatBufferBuilder builder, ISingleAxisSpringArmSoftZoneConfigT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISingleAxisSpringArmSoftZoneConfig(builder, _o.MaxOffsetDistance, _o.MinOffsetDistance, _o.MaxInterpolationSpeed, _o.MinInterpolationSpeed, _o.NullMask);
	}
}
