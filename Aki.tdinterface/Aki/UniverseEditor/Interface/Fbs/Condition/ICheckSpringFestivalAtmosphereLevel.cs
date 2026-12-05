using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckSpringFestivalAtmosphereLevel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AtmosphereLevel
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

	public static ICheckSpringFestivalAtmosphereLevel GetRootAsICheckSpringFestivalAtmosphereLevel(ByteBuffer _bb)
	{
		return GetRootAsICheckSpringFestivalAtmosphereLevel(_bb, default);
	}

	public static ICheckSpringFestivalAtmosphereLevel GetRootAsICheckSpringFestivalAtmosphereLevel(ByteBuffer _bb, ICheckSpringFestivalAtmosphereLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckSpringFestivalAtmosphereLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckSpringFestivalAtmosphereLevel> CreateICheckSpringFestivalAtmosphereLevel(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, int AtmosphereLevel = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAtmosphereLevel(builder, AtmosphereLevel);
		AddType(builder, Type);
		return EndICheckSpringFestivalAtmosphereLevel(builder);
	}

	public static void StartICheckSpringFestivalAtmosphereLevel(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAtmosphereLevel(FlatBufferBuilder builder, int atmosphereLevel)
	{
		builder.AddInt(1, atmosphereLevel, 0);
	}

	public static Offset<ICheckSpringFestivalAtmosphereLevel> EndICheckSpringFestivalAtmosphereLevel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckSpringFestivalAtmosphereLevel>(builder.EndTable());
	}

	public ICheckSpringFestivalAtmosphereLevelT UnPack()
	{
		ICheckSpringFestivalAtmosphereLevelT checkSpringFestivalAtmosphereLevelT = new ICheckSpringFestivalAtmosphereLevelT();
		UnPackTo(checkSpringFestivalAtmosphereLevelT);
		return checkSpringFestivalAtmosphereLevelT;
	}

	public void UnPackTo(ICheckSpringFestivalAtmosphereLevelT _o)
	{
		_o.Type = Type;
		_o.AtmosphereLevel = AtmosphereLevel;
	}

	public static Offset<ICheckSpringFestivalAtmosphereLevel> Pack(FlatBufferBuilder builder, ICheckSpringFestivalAtmosphereLevelT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckSpringFestivalAtmosphereLevel(builder, _o.Type, _o.AtmosphereLevel);
	}
}
