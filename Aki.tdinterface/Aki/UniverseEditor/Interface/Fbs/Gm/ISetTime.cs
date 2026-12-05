using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct ISetTime : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Hour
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

	public int Minute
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

	public bool ShowUi
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetTime GetRootAsISetTime(ByteBuffer _bb)
	{
		return GetRootAsISetTime(_bb, default);
	}

	public static ISetTime GetRootAsISetTime(ByteBuffer _bb, ISetTime obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetTime __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetTime> CreateISetTime(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int Hour = 0, int Minute = 0, bool ShowUi = false)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMinute(builder, Minute);
		AddHour(builder, Hour);
		AddShowUi(builder, ShowUi);
		AddType(builder, Type);
		return EndISetTime(builder);
	}

	public static void StartISetTime(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHour(FlatBufferBuilder builder, int hour)
	{
		builder.AddInt(1, hour, 0);
	}

	public static void AddMinute(FlatBufferBuilder builder, int minute)
	{
		builder.AddInt(2, minute, 0);
	}

	public static void AddShowUi(FlatBufferBuilder builder, bool showUi)
	{
		builder.AddBool(3, showUi, false);
	}

	public static Offset<ISetTime> EndISetTime(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetTime>(builder.EndTable());
	}

	public ISetTimeT UnPack()
	{
		ISetTimeT setTimeT = new ISetTimeT();
		UnPackTo(setTimeT);
		return setTimeT;
	}

	public void UnPackTo(ISetTimeT _o)
	{
		_o.Type = Type;
		_o.Hour = Hour;
		_o.Minute = Minute;
		_o.ShowUi = ShowUi;
	}

	public static Offset<ISetTime> Pack(FlatBufferBuilder builder, ISetTimeT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetTime(builder, _o.Type, _o.Hour, _o.Minute, _o.ShowUi);
	}
}
