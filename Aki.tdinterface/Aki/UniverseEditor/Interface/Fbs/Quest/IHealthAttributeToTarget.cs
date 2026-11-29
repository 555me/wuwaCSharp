using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IHealthAttributeToTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAttributeToTarget Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAttributeToTarget.Health;
			}
			return (EAttributeToTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Min
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Max
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool ZeroHealthOnDeath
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

	public static IHealthAttributeToTarget GetRootAsIHealthAttributeToTarget(ByteBuffer _bb)
	{
		return GetRootAsIHealthAttributeToTarget(_bb, default);
	}

	public static IHealthAttributeToTarget GetRootAsIHealthAttributeToTarget(ByteBuffer _bb, IHealthAttributeToTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHealthAttributeToTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHealthAttributeToTarget> CreateIHealthAttributeToTarget(FlatBufferBuilder builder, EAttributeToTarget Type = EAttributeToTarget.Health, float Min = 0f, float Max = 0f, bool ZeroHealthOnDeath = false, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMax(builder, Max);
		AddMin(builder, Min);
		AddNullMask(builder, NullMask);
		AddZeroHealthOnDeath(builder, ZeroHealthOnDeath);
		AddType(builder, Type);
		return EndIHealthAttributeToTarget(builder);
	}

	public static void StartIHealthAttributeToTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EAttributeToTarget type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMin(FlatBufferBuilder builder, float min)
	{
		builder.AddFloat(1, min, 0.0);
	}

	public static void AddMax(FlatBufferBuilder builder, float max)
	{
		builder.AddFloat(2, max, 0.0);
	}

	public static void AddZeroHealthOnDeath(FlatBufferBuilder builder, bool zeroHealthOnDeath)
	{
		builder.AddBool(3, zeroHealthOnDeath, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IHealthAttributeToTarget> EndIHealthAttributeToTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHealthAttributeToTarget>(builder.EndTable());
	}

	public IHealthAttributeToTargetT UnPack()
	{
		IHealthAttributeToTargetT healthAttributeToTargetT = new IHealthAttributeToTargetT();
		UnPackTo(healthAttributeToTargetT);
		return healthAttributeToTargetT;
	}

	public void UnPackTo(IHealthAttributeToTargetT _o)
	{
		_o.Type = Type;
		_o.Min = Min;
		_o.Max = Max;
		_o.ZeroHealthOnDeath = ZeroHealthOnDeath;
		_o.NullMask = NullMask;
	}

	public static Offset<IHealthAttributeToTarget> Pack(FlatBufferBuilder builder, IHealthAttributeToTargetT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHealthAttributeToTarget(builder, _o.Type, _o.Min, _o.Max, _o.ZeroHealthOnDeath, _o.NullMask);
	}
}
