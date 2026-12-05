using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IUseWeatherSwitchConditionSpecifiedWeather : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUseWeatherSwitchCheckType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUseWeatherSwitchCheckType.SpecifiedWeather;
			}
			return (EUseWeatherSwitchCheckType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int WeatherSwitchId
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

	public static IUseWeatherSwitchConditionSpecifiedWeather GetRootAsIUseWeatherSwitchConditionSpecifiedWeather(ByteBuffer _bb)
	{
		return GetRootAsIUseWeatherSwitchConditionSpecifiedWeather(_bb, default);
	}

	public static IUseWeatherSwitchConditionSpecifiedWeather GetRootAsIUseWeatherSwitchConditionSpecifiedWeather(ByteBuffer _bb, IUseWeatherSwitchConditionSpecifiedWeather obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUseWeatherSwitchConditionSpecifiedWeather __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUseWeatherSwitchConditionSpecifiedWeather> CreateIUseWeatherSwitchConditionSpecifiedWeather(FlatBufferBuilder builder, EUseWeatherSwitchCheckType Type = EUseWeatherSwitchCheckType.SpecifiedWeather, int WeatherSwitchId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddWeatherSwitchId(builder, WeatherSwitchId);
		AddType(builder, Type);
		return EndIUseWeatherSwitchConditionSpecifiedWeather(builder);
	}

	public static void StartIUseWeatherSwitchConditionSpecifiedWeather(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EUseWeatherSwitchCheckType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddWeatherSwitchId(FlatBufferBuilder builder, int weatherSwitchId)
	{
		builder.AddInt(1, weatherSwitchId, 0);
	}

	public static Offset<IUseWeatherSwitchConditionSpecifiedWeather> EndIUseWeatherSwitchConditionSpecifiedWeather(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUseWeatherSwitchConditionSpecifiedWeather>(builder.EndTable());
	}

	public IUseWeatherSwitchConditionSpecifiedWeatherT UnPack()
	{
		IUseWeatherSwitchConditionSpecifiedWeatherT useWeatherSwitchConditionSpecifiedWeatherT = new IUseWeatherSwitchConditionSpecifiedWeatherT();
		UnPackTo(useWeatherSwitchConditionSpecifiedWeatherT);
		return useWeatherSwitchConditionSpecifiedWeatherT;
	}

	public void UnPackTo(IUseWeatherSwitchConditionSpecifiedWeatherT _o)
	{
		_o.Type = Type;
		_o.WeatherSwitchId = WeatherSwitchId;
	}

	public static Offset<IUseWeatherSwitchConditionSpecifiedWeather> Pack(FlatBufferBuilder builder, IUseWeatherSwitchConditionSpecifiedWeatherT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUseWeatherSwitchConditionSpecifiedWeather(builder, _o.Type, _o.WeatherSwitchId);
	}
}
