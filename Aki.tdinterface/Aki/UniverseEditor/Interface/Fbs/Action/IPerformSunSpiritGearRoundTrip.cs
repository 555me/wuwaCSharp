using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPerformSunSpiritGearRoundTrip : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESunSpiritGearRoundTripType PerformType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESunSpiritGearRoundTripType.FlyToGear;
			}
			return (ESunSpiritGearRoundTripType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SunSpiritGearId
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

	public static IPerformSunSpiritGearRoundTrip GetRootAsIPerformSunSpiritGearRoundTrip(ByteBuffer _bb)
	{
		return GetRootAsIPerformSunSpiritGearRoundTrip(_bb, default);
	}

	public static IPerformSunSpiritGearRoundTrip GetRootAsIPerformSunSpiritGearRoundTrip(ByteBuffer _bb, IPerformSunSpiritGearRoundTrip obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformSunSpiritGearRoundTrip __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPerformSunSpiritGearRoundTrip> CreateIPerformSunSpiritGearRoundTrip(FlatBufferBuilder builder, ESunSpiritGearRoundTripType PerformType = ESunSpiritGearRoundTripType.FlyToGear, int SunSpiritGearId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSunSpiritGearId(builder, SunSpiritGearId);
		AddPerformType(builder, PerformType);
		return EndIPerformSunSpiritGearRoundTrip(builder);
	}

	public static void StartIPerformSunSpiritGearRoundTrip(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPerformType(FlatBufferBuilder builder, ESunSpiritGearRoundTripType performType)
	{
		builder.AddByte(0, (byte)performType, (byte)0);
	}

	public static void AddSunSpiritGearId(FlatBufferBuilder builder, int sunSpiritGearId)
	{
		builder.AddInt(1, sunSpiritGearId, 0);
	}

	public static Offset<IPerformSunSpiritGearRoundTrip> EndIPerformSunSpiritGearRoundTrip(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPerformSunSpiritGearRoundTrip>(builder.EndTable());
	}

	public IPerformSunSpiritGearRoundTripT UnPack()
	{
		IPerformSunSpiritGearRoundTripT performSunSpiritGearRoundTripT = new IPerformSunSpiritGearRoundTripT();
		UnPackTo(performSunSpiritGearRoundTripT);
		return performSunSpiritGearRoundTripT;
	}

	public void UnPackTo(IPerformSunSpiritGearRoundTripT _o)
	{
		_o.PerformType = PerformType;
		_o.SunSpiritGearId = SunSpiritGearId;
	}

	public static Offset<IPerformSunSpiritGearRoundTrip> Pack(FlatBufferBuilder builder, IPerformSunSpiritGearRoundTripT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPerformSunSpiritGearRoundTrip(builder, _o.PerformType, _o.SunSpiritGearId);
	}
}
