using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISeasonWeatherUnlockSpecial : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Weather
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISeasonWeatherUnlockSpecial GetRootAsISeasonWeatherUnlockSpecial(ByteBuffer _bb)
	{
		return GetRootAsISeasonWeatherUnlockSpecial(_bb, default);
	}

	public static ISeasonWeatherUnlockSpecial GetRootAsISeasonWeatherUnlockSpecial(ByteBuffer _bb, ISeasonWeatherUnlockSpecial obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISeasonWeatherUnlockSpecial __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISeasonWeatherUnlockSpecial> CreateISeasonWeatherUnlockSpecial(FlatBufferBuilder builder, int Weather = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddWeather(builder, Weather);
		return EndISeasonWeatherUnlockSpecial(builder);
	}

	public static void StartISeasonWeatherUnlockSpecial(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddWeather(FlatBufferBuilder builder, int weather)
	{
		builder.AddInt(0, weather, 0);
	}

	public static Offset<ISeasonWeatherUnlockSpecial> EndISeasonWeatherUnlockSpecial(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISeasonWeatherUnlockSpecial>(builder.EndTable());
	}

	public ISeasonWeatherUnlockSpecialT UnPack()
	{
		ISeasonWeatherUnlockSpecialT seasonWeatherUnlockSpecialT = new ISeasonWeatherUnlockSpecialT();
		UnPackTo(seasonWeatherUnlockSpecialT);
		return seasonWeatherUnlockSpecialT;
	}

	public void UnPackTo(ISeasonWeatherUnlockSpecialT _o)
	{
		_o.Weather = Weather;
	}

	public static Offset<ISeasonWeatherUnlockSpecial> Pack(FlatBufferBuilder builder, ISeasonWeatherUnlockSpecialT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISeasonWeatherUnlockSpecial(builder, _o.Weather);
	}
}
