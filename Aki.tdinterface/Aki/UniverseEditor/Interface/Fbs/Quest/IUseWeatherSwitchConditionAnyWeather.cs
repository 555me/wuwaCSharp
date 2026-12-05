using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IUseWeatherSwitchConditionAnyWeather : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUseWeatherSwitchConditionAnyWeather GetRootAsIUseWeatherSwitchConditionAnyWeather(ByteBuffer _bb)
	{
		return GetRootAsIUseWeatherSwitchConditionAnyWeather(_bb, default);
	}

	public static IUseWeatherSwitchConditionAnyWeather GetRootAsIUseWeatherSwitchConditionAnyWeather(ByteBuffer _bb, IUseWeatherSwitchConditionAnyWeather obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUseWeatherSwitchConditionAnyWeather __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUseWeatherSwitchConditionAnyWeather> CreateIUseWeatherSwitchConditionAnyWeather(FlatBufferBuilder builder, EUseWeatherSwitchCheckType Type = EUseWeatherSwitchCheckType.SpecifiedWeather)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIUseWeatherSwitchConditionAnyWeather(builder);
	}

	public static void StartIUseWeatherSwitchConditionAnyWeather(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EUseWeatherSwitchCheckType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IUseWeatherSwitchConditionAnyWeather> EndIUseWeatherSwitchConditionAnyWeather(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUseWeatherSwitchConditionAnyWeather>(builder.EndTable());
	}

	public IUseWeatherSwitchConditionAnyWeatherT UnPack()
	{
		IUseWeatherSwitchConditionAnyWeatherT useWeatherSwitchConditionAnyWeatherT = new IUseWeatherSwitchConditionAnyWeatherT();
		UnPackTo(useWeatherSwitchConditionAnyWeatherT);
		return useWeatherSwitchConditionAnyWeatherT;
	}

	public void UnPackTo(IUseWeatherSwitchConditionAnyWeatherT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IUseWeatherSwitchConditionAnyWeather> Pack(FlatBufferBuilder builder, IUseWeatherSwitchConditionAnyWeatherT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUseWeatherSwitchConditionAnyWeather(builder, _o.Type);
	}
}
