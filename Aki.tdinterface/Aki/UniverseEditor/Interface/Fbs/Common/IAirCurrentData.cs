using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IAirCurrentData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAreaFunctionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAreaFunctionType.AirCurrent;
			}
			return (EAreaFunctionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float ExitEffectHeight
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

	public float EffectiveHeight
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

	public float FallTeleportHeight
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

	public int FallTeleportTransitionConfigId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float TopTeleportHeight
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

	public IMotorAirCurrentConfig? Motor
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IMotorAirCurrentConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICharacterAirCurrentConfig? Character
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ICharacterAirCurrentConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IAirCurrentData GetRootAsIAirCurrentData(ByteBuffer _bb)
	{
		return GetRootAsIAirCurrentData(_bb, default);
	}

	public static IAirCurrentData GetRootAsIAirCurrentData(ByteBuffer _bb, IAirCurrentData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAirCurrentData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAirCurrentData> CreateIAirCurrentData(FlatBufferBuilder builder, EAreaFunctionType Type = EAreaFunctionType.AirCurrent, float ExitEffectHeight = 0f, float EffectiveHeight = 0f, float FallTeleportHeight = 0f, int FallTeleportTransitionConfigId = 0, float TopTeleportHeight = 0f, Offset<IMotorAirCurrentConfig> MotorOffset = default(Offset<IMotorAirCurrentConfig>), Offset<ICharacterAirCurrentConfig> CharacterOffset = default(Offset<ICharacterAirCurrentConfig>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddCharacter(builder, CharacterOffset);
		AddMotor(builder, MotorOffset);
		AddTopTeleportHeight(builder, TopTeleportHeight);
		AddFallTeleportTransitionConfigId(builder, FallTeleportTransitionConfigId);
		AddFallTeleportHeight(builder, FallTeleportHeight);
		AddEffectiveHeight(builder, EffectiveHeight);
		AddExitEffectHeight(builder, ExitEffectHeight);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIAirCurrentData(builder);
	}

	public static void StartIAirCurrentData(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddType(FlatBufferBuilder builder, EAreaFunctionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddExitEffectHeight(FlatBufferBuilder builder, float exitEffectHeight)
	{
		builder.AddFloat(1, exitEffectHeight, 0.0);
	}

	public static void AddEffectiveHeight(FlatBufferBuilder builder, float effectiveHeight)
	{
		builder.AddFloat(2, effectiveHeight, 0.0);
	}

	public static void AddFallTeleportHeight(FlatBufferBuilder builder, float fallTeleportHeight)
	{
		builder.AddFloat(3, fallTeleportHeight, 0.0);
	}

	public static void AddFallTeleportTransitionConfigId(FlatBufferBuilder builder, int fallTeleportTransitionConfigId)
	{
		builder.AddInt(4, fallTeleportTransitionConfigId, 0);
	}

	public static void AddTopTeleportHeight(FlatBufferBuilder builder, float topTeleportHeight)
	{
		builder.AddFloat(5, topTeleportHeight, 0.0);
	}

	public static void AddMotor(FlatBufferBuilder builder, Offset<IMotorAirCurrentConfig> motorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, motorOffset.Value, 0);
	}

	public static void AddCharacter(FlatBufferBuilder builder, Offset<ICharacterAirCurrentConfig> characterOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, characterOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IAirCurrentData> EndIAirCurrentData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAirCurrentData>(builder.EndTable());
	}

	public IAirCurrentDataT UnPack()
	{
		IAirCurrentDataT airCurrentDataT = new IAirCurrentDataT();
		UnPackTo(airCurrentDataT);
		return airCurrentDataT;
	}

	public void UnPackTo(IAirCurrentDataT _o)
	{
		_o.Type = Type;
		_o.ExitEffectHeight = ExitEffectHeight;
		_o.EffectiveHeight = EffectiveHeight;
		_o.FallTeleportHeight = FallTeleportHeight;
		_o.FallTeleportTransitionConfigId = FallTeleportTransitionConfigId;
		_o.TopTeleportHeight = TopTeleportHeight;
		_o.Motor = (Motor.HasValue ? Motor.Value.UnPack() : null);
		_o.Character = (Character.HasValue ? Character.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IAirCurrentData> Pack(FlatBufferBuilder builder, IAirCurrentDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMotorAirCurrentConfig> motorOffset = ((_o.Motor == null) ? default(Offset<IMotorAirCurrentConfig>) : IMotorAirCurrentConfig.Pack(builder, _o.Motor));
		Offset<ICharacterAirCurrentConfig> characterOffset = ((_o.Character == null) ? default(Offset<ICharacterAirCurrentConfig>) : ICharacterAirCurrentConfig.Pack(builder, _o.Character));
		return CreateIAirCurrentData(builder, _o.Type, _o.ExitEffectHeight, _o.EffectiveHeight, _o.FallTeleportHeight, _o.FallTeleportTransitionConfigId, _o.TopTeleportHeight, motorOffset, characterOffset, _o.NullMask);
	}
}
