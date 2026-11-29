using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISeasonWeatherChangeTo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Season
	{
		get
		{
			int num = __p.__offset(4);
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
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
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

	public static ISeasonWeatherChangeTo GetRootAsISeasonWeatherChangeTo(ByteBuffer _bb)
	{
		return GetRootAsISeasonWeatherChangeTo(_bb, default);
	}

	public static ISeasonWeatherChangeTo GetRootAsISeasonWeatherChangeTo(ByteBuffer _bb, ISeasonWeatherChangeTo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISeasonWeatherChangeTo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISeasonWeatherChangeTo> CreateISeasonWeatherChangeTo(FlatBufferBuilder builder, int Season = 0, int Weather = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddWeather(builder, Weather);
		AddSeason(builder, Season);
		AddNullMask(builder, NullMask);
		return EndISeasonWeatherChangeTo(builder);
	}

	public static void StartISeasonWeatherChangeTo(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddSeason(FlatBufferBuilder builder, int season)
	{
		builder.AddInt(0, season, 0);
	}

	public static void AddWeather(FlatBufferBuilder builder, int weather)
	{
		builder.AddInt(1, weather, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ISeasonWeatherChangeTo> EndISeasonWeatherChangeTo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISeasonWeatherChangeTo>(builder.EndTable());
	}

	public ISeasonWeatherChangeToT UnPack()
	{
		ISeasonWeatherChangeToT seasonWeatherChangeToT = new ISeasonWeatherChangeToT();
		UnPackTo(seasonWeatherChangeToT);
		return seasonWeatherChangeToT;
	}

	public void UnPackTo(ISeasonWeatherChangeToT _o)
	{
		_o.Season = Season;
		_o.Weather = Weather;
		_o.NullMask = NullMask;
	}

	public static Offset<ISeasonWeatherChangeTo> Pack(FlatBufferBuilder builder, ISeasonWeatherChangeToT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISeasonWeatherChangeTo(builder, _o.Season, _o.Weather, _o.NullMask);
	}
}
