using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareSeasonAndWeather : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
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

	public int Season
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Weather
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

	public static ICompareSeasonAndWeather GetRootAsICompareSeasonAndWeather(ByteBuffer _bb)
	{
		return GetRootAsICompareSeasonAndWeather(_bb, default);
	}

	public static ICompareSeasonAndWeather GetRootAsICompareSeasonAndWeather(ByteBuffer _bb, ICompareSeasonAndWeather obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareSeasonAndWeather __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareSeasonAndWeather> CreateICompareSeasonAndWeather(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, ECompare Compare = ECompare.Eq, int Season = 0, int Weather = 0, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddWeather(builder, Weather);
		AddSeason(builder, Season);
		AddNullMask(builder, NullMask);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICompareSeasonAndWeather(builder);
	}

	public static void StartICompareSeasonAndWeather(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddSeason(FlatBufferBuilder builder, int season)
	{
		builder.AddInt(2, season, 0);
	}

	public static void AddWeather(FlatBufferBuilder builder, int weather)
	{
		builder.AddInt(3, weather, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ICompareSeasonAndWeather> EndICompareSeasonAndWeather(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareSeasonAndWeather>(builder.EndTable());
	}

	public ICompareSeasonAndWeatherT UnPack()
	{
		ICompareSeasonAndWeatherT compareSeasonAndWeatherT = new ICompareSeasonAndWeatherT();
		UnPackTo(compareSeasonAndWeatherT);
		return compareSeasonAndWeatherT;
	}

	public void UnPackTo(ICompareSeasonAndWeatherT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.Season = Season;
		_o.Weather = Weather;
		_o.NullMask = NullMask;
	}

	public static Offset<ICompareSeasonAndWeather> Pack(FlatBufferBuilder builder, ICompareSeasonAndWeatherT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompareSeasonAndWeather(builder, _o.Type, _o.Compare, _o.Season, _o.Weather, _o.NullMask);
	}
}
