using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICaptureStrategicPoint : IFlatbufferObject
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

	public int IncreaseSpeed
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

	public int DecreaseSpeed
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

	public int UnoccupiedDecreaseSpeed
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

	public IStaticEntitiyMatch? EnemyEntitiyMatch
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IStaticEntitiyMatch).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ECaptureStateType CaptureType
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return ECaptureStateType.Default;
			}
			return (ECaptureStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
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

	public static ICaptureStrategicPoint GetRootAsICaptureStrategicPoint(ByteBuffer _bb)
	{
		return GetRootAsICaptureStrategicPoint(_bb, default);
	}

	public static ICaptureStrategicPoint GetRootAsICaptureStrategicPoint(ByteBuffer _bb, ICaptureStrategicPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICaptureStrategicPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICaptureStrategicPoint> CreateICaptureStrategicPoint(FlatBufferBuilder builder, EProgressBarControlType Type = EProgressBarControlType.CaptureStrategicPoint, int MaxValue = 0, int InitValue = 0, int ProgressPerformanceAttribute = 0, int IncreaseSpeed = 0, int DecreaseSpeed = 0, int UnoccupiedDecreaseSpeed = 0, Offset<IStaticEntitiyMatch> EnemyEntitiyMatchOffset = default(Offset<IStaticEntitiyMatch>), ECaptureStateType CaptureType = ECaptureStateType.Default, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddEnemyEntitiyMatch(builder, EnemyEntitiyMatchOffset);
		AddUnoccupiedDecreaseSpeed(builder, UnoccupiedDecreaseSpeed);
		AddDecreaseSpeed(builder, DecreaseSpeed);
		AddIncreaseSpeed(builder, IncreaseSpeed);
		AddProgressPerformanceAttribute(builder, ProgressPerformanceAttribute);
		AddInitValue(builder, InitValue);
		AddMaxValue(builder, MaxValue);
		AddNullMask(builder, NullMask);
		AddCaptureType(builder, CaptureType);
		AddType(builder, Type);
		return EndICaptureStrategicPoint(builder);
	}

	public static void StartICaptureStrategicPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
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

	public static void AddIncreaseSpeed(FlatBufferBuilder builder, int increaseSpeed)
	{
		builder.AddInt(4, increaseSpeed, 0);
	}

	public static void AddDecreaseSpeed(FlatBufferBuilder builder, int decreaseSpeed)
	{
		builder.AddInt(5, decreaseSpeed, 0);
	}

	public static void AddUnoccupiedDecreaseSpeed(FlatBufferBuilder builder, int unoccupiedDecreaseSpeed)
	{
		builder.AddInt(6, unoccupiedDecreaseSpeed, 0);
	}

	public static void AddEnemyEntitiyMatch(FlatBufferBuilder builder, Offset<IStaticEntitiyMatch> enemyEntitiyMatchOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, enemyEntitiyMatchOffset.Value, 0);
	}

	public static void AddCaptureType(FlatBufferBuilder builder, ECaptureStateType captureType)
	{
		builder.AddByte(8, (byte)captureType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<ICaptureStrategicPoint> EndICaptureStrategicPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICaptureStrategicPoint>(builder.EndTable());
	}

	public ICaptureStrategicPointT UnPack()
	{
		ICaptureStrategicPointT captureStrategicPointT = new ICaptureStrategicPointT();
		UnPackTo(captureStrategicPointT);
		return captureStrategicPointT;
	}

	public void UnPackTo(ICaptureStrategicPointT _o)
	{
		_o.Type = Type;
		_o.MaxValue = MaxValue;
		_o.InitValue = InitValue;
		_o.ProgressPerformanceAttribute = ProgressPerformanceAttribute;
		_o.IncreaseSpeed = IncreaseSpeed;
		_o.DecreaseSpeed = DecreaseSpeed;
		_o.UnoccupiedDecreaseSpeed = UnoccupiedDecreaseSpeed;
		_o.EnemyEntitiyMatch = (EnemyEntitiyMatch.HasValue ? EnemyEntitiyMatch.Value.UnPack() : null);
		_o.CaptureType = CaptureType;
		_o.NullMask = NullMask;
	}

	public static Offset<ICaptureStrategicPoint> Pack(FlatBufferBuilder builder, ICaptureStrategicPointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IStaticEntitiyMatch> enemyEntitiyMatchOffset = ((_o.EnemyEntitiyMatch == null) ? default(Offset<IStaticEntitiyMatch>) : IStaticEntitiyMatch.Pack(builder, _o.EnemyEntitiyMatch));
		return CreateICaptureStrategicPoint(builder, _o.Type, _o.MaxValue, _o.InitValue, _o.ProgressPerformanceAttribute, _o.IncreaseSpeed, _o.DecreaseSpeed, _o.UnoccupiedDecreaseSpeed, enemyEntitiyMatchOffset, _o.CaptureType, _o.NullMask);
	}
}
