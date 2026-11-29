using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IWeather : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisibleCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisibleCondition.Weather;
			}
			return (EVisibleCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EWeather Weather
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EWeather.Sunny;
			}
			return (EWeather)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int WeatherId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static IWeather GetRootAsIWeather(ByteBuffer _bb)
	{
		return GetRootAsIWeather(_bb, default);
	}

	public static IWeather GetRootAsIWeather(ByteBuffer _bb, IWeather obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWeather __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWeather> CreateIWeather(FlatBufferBuilder builder, EVisibleCondition Type = EVisibleCondition.Weather, ECompare Compare = ECompare.Eq, EWeather Weather = EWeather.Sunny, int WeatherId = 0, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddWeatherId(builder, WeatherId);
		AddNullMask(builder, NullMask);
		AddWeather(builder, Weather);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndIWeather(builder);
	}

	public static void StartIWeather(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EVisibleCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddWeather(FlatBufferBuilder builder, EWeather weather)
	{
		builder.AddByte(2, (byte)weather, (byte)0);
	}

	public static void AddWeatherId(FlatBufferBuilder builder, int weatherId)
	{
		builder.AddInt(3, weatherId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IWeather> EndIWeather(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWeather>(builder.EndTable());
	}

	public IWeatherT UnPack()
	{
		IWeatherT weatherT = new IWeatherT();
		UnPackTo(weatherT);
		return weatherT;
	}

	public void UnPackTo(IWeatherT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.Weather = Weather;
		_o.WeatherId = WeatherId;
		_o.NullMask = NullMask;
	}

	public static Offset<IWeather> Pack(FlatBufferBuilder builder, IWeatherT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWeather(builder, _o.Type, _o.Compare, _o.Weather, _o.WeatherId, _o.NullMask);
	}
}
