using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICaptureStrategicPoint2 : IFlatbufferObject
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

	public IStaticEntitiyMatch? EnemyEntitiyMatch
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IStaticEntitiyMatch).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float PlayerInMonsterOutCaptureSpeed
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float PlayerInMonsterInCaptureSpeed
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float PlayerOutMonsterOutCaptureSpeed
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float PlayerOutMonsterInCaptureSpeed
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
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

	public static ICaptureStrategicPoint2 GetRootAsICaptureStrategicPoint2(ByteBuffer _bb)
	{
		return GetRootAsICaptureStrategicPoint2(_bb, default);
	}

	public static ICaptureStrategicPoint2 GetRootAsICaptureStrategicPoint2(ByteBuffer _bb, ICaptureStrategicPoint2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICaptureStrategicPoint2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICaptureStrategicPoint2> CreateICaptureStrategicPoint2(FlatBufferBuilder builder, EProgressBarControlType Type = EProgressBarControlType.CaptureStrategicPoint, int MaxValue = 0, int InitValue = 0, int ProgressPerformanceAttribute = 0, Offset<IStaticEntitiyMatch> EnemyEntitiyMatchOffset = default(Offset<IStaticEntitiyMatch>), float PlayerInMonsterOutCaptureSpeed = 0f, float PlayerInMonsterInCaptureSpeed = 0f, float PlayerOutMonsterOutCaptureSpeed = 0f, float PlayerOutMonsterInCaptureSpeed = 0f, byte NullMask = 0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddPlayerOutMonsterInCaptureSpeed(builder, PlayerOutMonsterInCaptureSpeed);
		AddPlayerOutMonsterOutCaptureSpeed(builder, PlayerOutMonsterOutCaptureSpeed);
		AddPlayerInMonsterInCaptureSpeed(builder, PlayerInMonsterInCaptureSpeed);
		AddPlayerInMonsterOutCaptureSpeed(builder, PlayerInMonsterOutCaptureSpeed);
		AddEnemyEntitiyMatch(builder, EnemyEntitiyMatchOffset);
		AddProgressPerformanceAttribute(builder, ProgressPerformanceAttribute);
		AddInitValue(builder, InitValue);
		AddMaxValue(builder, MaxValue);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndICaptureStrategicPoint2(builder);
	}

	public static void StartICaptureStrategicPoint2(FlatBufferBuilder builder)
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

	public static void AddEnemyEntitiyMatch(FlatBufferBuilder builder, Offset<IStaticEntitiyMatch> enemyEntitiyMatchOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, enemyEntitiyMatchOffset.Value, 0);
	}

	public static void AddPlayerInMonsterOutCaptureSpeed(FlatBufferBuilder builder, float playerInMonsterOutCaptureSpeed)
	{
		builder.AddFloat(5, playerInMonsterOutCaptureSpeed, 0.0);
	}

	public static void AddPlayerInMonsterInCaptureSpeed(FlatBufferBuilder builder, float playerInMonsterInCaptureSpeed)
	{
		builder.AddFloat(6, playerInMonsterInCaptureSpeed, 0.0);
	}

	public static void AddPlayerOutMonsterOutCaptureSpeed(FlatBufferBuilder builder, float playerOutMonsterOutCaptureSpeed)
	{
		builder.AddFloat(7, playerOutMonsterOutCaptureSpeed, 0.0);
	}

	public static void AddPlayerOutMonsterInCaptureSpeed(FlatBufferBuilder builder, float playerOutMonsterInCaptureSpeed)
	{
		builder.AddFloat(8, playerOutMonsterInCaptureSpeed, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<ICaptureStrategicPoint2> EndICaptureStrategicPoint2(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICaptureStrategicPoint2>(builder.EndTable());
	}

	public ICaptureStrategicPoint2T UnPack()
	{
		ICaptureStrategicPoint2T captureStrategicPoint2T = new ICaptureStrategicPoint2T();
		UnPackTo(captureStrategicPoint2T);
		return captureStrategicPoint2T;
	}

	public void UnPackTo(ICaptureStrategicPoint2T _o)
	{
		_o.Type = Type;
		_o.MaxValue = MaxValue;
		_o.InitValue = InitValue;
		_o.ProgressPerformanceAttribute = ProgressPerformanceAttribute;
		_o.EnemyEntitiyMatch = (EnemyEntitiyMatch.HasValue ? EnemyEntitiyMatch.Value.UnPack() : null);
		_o.PlayerInMonsterOutCaptureSpeed = PlayerInMonsterOutCaptureSpeed;
		_o.PlayerInMonsterInCaptureSpeed = PlayerInMonsterInCaptureSpeed;
		_o.PlayerOutMonsterOutCaptureSpeed = PlayerOutMonsterOutCaptureSpeed;
		_o.PlayerOutMonsterInCaptureSpeed = PlayerOutMonsterInCaptureSpeed;
		_o.NullMask = NullMask;
	}

	public static Offset<ICaptureStrategicPoint2> Pack(FlatBufferBuilder builder, ICaptureStrategicPoint2T _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IStaticEntitiyMatch> enemyEntitiyMatchOffset = ((_o.EnemyEntitiyMatch == null) ? default(Offset<IStaticEntitiyMatch>) : IStaticEntitiyMatch.Pack(builder, _o.EnemyEntitiyMatch));
		return CreateICaptureStrategicPoint2(builder, _o.Type, _o.MaxValue, _o.InitValue, _o.ProgressPerformanceAttribute, enemyEntitiyMatchOffset, _o.PlayerInMonsterOutCaptureSpeed, _o.PlayerInMonsterInCaptureSpeed, _o.PlayerOutMonsterOutCaptureSpeed, _o.PlayerOutMonsterInCaptureSpeed, _o.NullMask);
	}
}
