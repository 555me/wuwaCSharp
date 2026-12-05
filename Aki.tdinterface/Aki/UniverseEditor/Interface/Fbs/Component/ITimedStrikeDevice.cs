using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimedStrikeDevice : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EProgressBarControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EProgressBarControlType.CaptureStrategicPoint;
			}
			return (EProgressBarControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MaxValue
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

	public int InitValue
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

	public int ProgressPerformanceAttribute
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

	public int AddValue
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Timeout
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FallbackValue
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FallbackInterval
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ZeroValuePerformanceAttribute
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AscendPerformanceAttribute
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DescendPerformanceAttribute
	{
		get
		{
			int num = __p.__offset(24);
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
			int num = __p.__offset(26);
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

	public static ITimedStrikeDevice GetRootAsITimedStrikeDevice(ByteBuffer _bb)
	{
		return GetRootAsITimedStrikeDevice(_bb, default);
	}

	public static ITimedStrikeDevice GetRootAsITimedStrikeDevice(ByteBuffer _bb, ITimedStrikeDevice obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimedStrikeDevice __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimedStrikeDevice> CreateITimedStrikeDevice(FlatBufferBuilder builder, EProgressBarControlType Type = EProgressBarControlType.CaptureStrategicPoint, int MaxValue = 0, int InitValue = 0, int ProgressPerformanceAttribute = 0, int AddValue = 0, int Timeout = 0, int FallbackValue = 0, int FallbackInterval = 0, int ZeroValuePerformanceAttribute = 0, int AscendPerformanceAttribute = 0, int DescendPerformanceAttribute = 0, byte NullMask = 0)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(12);
		AddDescendPerformanceAttribute(builder, DescendPerformanceAttribute);
		AddAscendPerformanceAttribute(builder, AscendPerformanceAttribute);
		AddZeroValuePerformanceAttribute(builder, ZeroValuePerformanceAttribute);
		AddFallbackInterval(builder, FallbackInterval);
		AddFallbackValue(builder, FallbackValue);
		AddTimeout(builder, Timeout);
		AddAddValue(builder, AddValue);
		AddProgressPerformanceAttribute(builder, ProgressPerformanceAttribute);
		AddInitValue(builder, InitValue);
		AddMaxValue(builder, MaxValue);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndITimedStrikeDevice(builder);
	}

	public static void StartITimedStrikeDevice(FlatBufferBuilder builder)
	{
		builder.StartTable(12);
	}

	public static void AddType(FlatBufferBuilder builder, EProgressBarControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMaxValue(FlatBufferBuilder builder, int maxValue)
	{
		builder.AddInt(1, maxValue, 0);
	}

	public static void AddInitValue(FlatBufferBuilder builder, int initValue)
	{
		builder.AddInt(2, initValue, 0);
	}

	public static void AddProgressPerformanceAttribute(FlatBufferBuilder builder, int progressPerformanceAttribute)
	{
		builder.AddInt(3, progressPerformanceAttribute, 0);
	}

	public static void AddAddValue(FlatBufferBuilder builder, int addValue)
	{
		builder.AddInt(4, addValue, 0);
	}

	public static void AddTimeout(FlatBufferBuilder builder, int timeout)
	{
		builder.AddInt(5, timeout, 0);
	}

	public static void AddFallbackValue(FlatBufferBuilder builder, int fallbackValue)
	{
		builder.AddInt(6, fallbackValue, 0);
	}

	public static void AddFallbackInterval(FlatBufferBuilder builder, int fallbackInterval)
	{
		builder.AddInt(7, fallbackInterval, 0);
	}

	public static void AddZeroValuePerformanceAttribute(FlatBufferBuilder builder, int zeroValuePerformanceAttribute)
	{
		builder.AddInt(8, zeroValuePerformanceAttribute, 0);
	}

	public static void AddAscendPerformanceAttribute(FlatBufferBuilder builder, int ascendPerformanceAttribute)
	{
		builder.AddInt(9, ascendPerformanceAttribute, 0);
	}

	public static void AddDescendPerformanceAttribute(FlatBufferBuilder builder, int descendPerformanceAttribute)
	{
		builder.AddInt(10, descendPerformanceAttribute, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(11, nullMask, (byte)0);
	}

	public static Offset<ITimedStrikeDevice> EndITimedStrikeDevice(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimedStrikeDevice>(builder.EndTable());
	}

	public ITimedStrikeDeviceT UnPack()
	{
		ITimedStrikeDeviceT timedStrikeDeviceT = new ITimedStrikeDeviceT();
		UnPackTo(timedStrikeDeviceT);
		return timedStrikeDeviceT;
	}

	public void UnPackTo(ITimedStrikeDeviceT _o)
	{
		_o.Type = Type;
		_o.MaxValue = MaxValue;
		_o.InitValue = InitValue;
		_o.ProgressPerformanceAttribute = ProgressPerformanceAttribute;
		_o.AddValue = AddValue;
		_o.Timeout = Timeout;
		_o.FallbackValue = FallbackValue;
		_o.FallbackInterval = FallbackInterval;
		_o.ZeroValuePerformanceAttribute = ZeroValuePerformanceAttribute;
		_o.AscendPerformanceAttribute = AscendPerformanceAttribute;
		_o.DescendPerformanceAttribute = DescendPerformanceAttribute;
		_o.NullMask = NullMask;
	}

	public static Offset<ITimedStrikeDevice> Pack(FlatBufferBuilder builder, ITimedStrikeDeviceT _o)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITimedStrikeDevice(builder, _o.Type, _o.MaxValue, _o.InitValue, _o.ProgressPerformanceAttribute, _o.AddValue, _o.Timeout, _o.FallbackValue, _o.FallbackInterval, _o.ZeroValuePerformanceAttribute, _o.AscendPerformanceAttribute, _o.DescendPerformanceAttribute, _o.NullMask);
	}
}
