using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsSpecialWeatherUnlocked : IFlatbufferObject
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

	public bool IsUnlocked
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SpecialWeather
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckIsSpecialWeatherUnlocked GetRootAsICheckIsSpecialWeatherUnlocked(ByteBuffer _bb)
	{
		return GetRootAsICheckIsSpecialWeatherUnlocked(_bb, default);
	}

	public static ICheckIsSpecialWeatherUnlocked GetRootAsICheckIsSpecialWeatherUnlocked(ByteBuffer _bb, ICheckIsSpecialWeatherUnlocked obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsSpecialWeatherUnlocked __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckIsSpecialWeatherUnlocked> CreateICheckIsSpecialWeatherUnlocked(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool IsUnlocked = false, int SpecialWeather = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSpecialWeather(builder, SpecialWeather);
		AddIsUnlocked(builder, IsUnlocked);
		AddType(builder, Type);
		return EndICheckIsSpecialWeatherUnlocked(builder);
	}

	public static void StartICheckIsSpecialWeatherUnlocked(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsUnlocked(FlatBufferBuilder builder, bool isUnlocked)
	{
		builder.AddBool(1, isUnlocked, false);
	}

	public static void AddSpecialWeather(FlatBufferBuilder builder, int specialWeather)
	{
		builder.AddInt(2, specialWeather, 0);
	}

	public static Offset<ICheckIsSpecialWeatherUnlocked> EndICheckIsSpecialWeatherUnlocked(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckIsSpecialWeatherUnlocked>(builder.EndTable());
	}

	public ICheckIsSpecialWeatherUnlockedT UnPack()
	{
		ICheckIsSpecialWeatherUnlockedT checkIsSpecialWeatherUnlockedT = new ICheckIsSpecialWeatherUnlockedT();
		UnPackTo(checkIsSpecialWeatherUnlockedT);
		return checkIsSpecialWeatherUnlockedT;
	}

	public void UnPackTo(ICheckIsSpecialWeatherUnlockedT _o)
	{
		_o.Type = Type;
		_o.IsUnlocked = IsUnlocked;
		_o.SpecialWeather = SpecialWeather;
	}

	public static Offset<ICheckIsSpecialWeatherUnlocked> Pack(FlatBufferBuilder builder, ICheckIsSpecialWeatherUnlockedT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckIsSpecialWeatherUnlocked(builder, _o.Type, _o.IsUnlocked, _o.SpecialWeather);
	}
}
