using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAirPassageMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineMovePattern Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineMovePattern.PathLine;
			}
			return (ESplineMovePattern)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float MaxOffsetDistance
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

	public bool IsOneWay
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float LayerVerticalLimit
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

	public bool DynamicGravity
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float GravitySwitchAngularVelocity
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int AutoExitDistance
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IAirPassageMoveLimit? Limit
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IAirPassageMoveLimit).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IAirPassageMove GetRootAsIAirPassageMove(ByteBuffer _bb)
	{
		return GetRootAsIAirPassageMove(_bb, default);
	}

	public static IAirPassageMove GetRootAsIAirPassageMove(ByteBuffer _bb, IAirPassageMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAirPassageMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAirPassageMove> CreateIAirPassageMove(FlatBufferBuilder builder, ESplineMovePattern Type = ESplineMovePattern.PathLine, float MaxOffsetDistance = 0f, bool IsOneWay = false, float LayerVerticalLimit = 0f, bool DynamicGravity = false, float GravitySwitchAngularVelocity = 0f, int AutoExitDistance = 0, Offset<IAirPassageMoveLimit> LimitOffset = default(Offset<IAirPassageMoveLimit>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddLimit(builder, LimitOffset);
		AddAutoExitDistance(builder, AutoExitDistance);
		AddGravitySwitchAngularVelocity(builder, GravitySwitchAngularVelocity);
		AddLayerVerticalLimit(builder, LayerVerticalLimit);
		AddMaxOffsetDistance(builder, MaxOffsetDistance);
		AddNullMask(builder, NullMask);
		AddDynamicGravity(builder, DynamicGravity);
		AddIsOneWay(builder, IsOneWay);
		AddType(builder, Type);
		return EndIAirPassageMove(builder);
	}

	public static void StartIAirPassageMove(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineMovePattern type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMaxOffsetDistance(FlatBufferBuilder builder, float maxOffsetDistance)
	{
		builder.AddFloat(1, maxOffsetDistance, 0.0);
	}

	public static void AddIsOneWay(FlatBufferBuilder builder, bool isOneWay)
	{
		builder.AddBool(2, isOneWay, false);
	}

	public static void AddLayerVerticalLimit(FlatBufferBuilder builder, float layerVerticalLimit)
	{
		builder.AddFloat(3, layerVerticalLimit, 0.0);
	}

	public static void AddDynamicGravity(FlatBufferBuilder builder, bool dynamicGravity)
	{
		builder.AddBool(4, dynamicGravity, false);
	}

	public static void AddGravitySwitchAngularVelocity(FlatBufferBuilder builder, float gravitySwitchAngularVelocity)
	{
		builder.AddFloat(5, gravitySwitchAngularVelocity, 0.0);
	}

	public static void AddAutoExitDistance(FlatBufferBuilder builder, int autoExitDistance)
	{
		builder.AddInt(6, autoExitDistance, 0);
	}

	public static void AddLimit(FlatBufferBuilder builder, Offset<IAirPassageMoveLimit> limitOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, limitOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IAirPassageMove> EndIAirPassageMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAirPassageMove>(builder.EndTable());
	}

	public IAirPassageMoveT UnPack()
	{
		IAirPassageMoveT airPassageMoveT = new IAirPassageMoveT();
		UnPackTo(airPassageMoveT);
		return airPassageMoveT;
	}

	public void UnPackTo(IAirPassageMoveT _o)
	{
		_o.Type = Type;
		_o.MaxOffsetDistance = MaxOffsetDistance;
		_o.IsOneWay = IsOneWay;
		_o.LayerVerticalLimit = LayerVerticalLimit;
		_o.DynamicGravity = DynamicGravity;
		_o.GravitySwitchAngularVelocity = GravitySwitchAngularVelocity;
		_o.AutoExitDistance = AutoExitDistance;
		_o.Limit = (Limit.HasValue ? Limit.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IAirPassageMove> Pack(FlatBufferBuilder builder, IAirPassageMoveT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IAirPassageMoveLimit> limitOffset = ((_o.Limit == null) ? default(Offset<IAirPassageMoveLimit>) : IAirPassageMoveLimit.Pack(builder, _o.Limit));
		return CreateIAirPassageMove(builder, _o.Type, _o.MaxOffsetDistance, _o.IsOneWay, _o.LayerVerticalLimit, _o.DynamicGravity, _o.GravitySwitchAngularVelocity, _o.AutoExitDistance, limitOffset, _o.NullMask);
	}
}
