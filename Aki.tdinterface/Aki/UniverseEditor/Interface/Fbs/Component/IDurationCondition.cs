using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDurationCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpawnMonsterCompleteCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpawnMonsterCompleteCondition.AllKill;
			}
			return (ESpawnMonsterCompleteCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Duration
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

	public bool Refill
	{
		get
		{
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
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

	public static IDurationCondition GetRootAsIDurationCondition(ByteBuffer _bb)
	{
		return GetRootAsIDurationCondition(_bb, default);
	}

	public static IDurationCondition GetRootAsIDurationCondition(ByteBuffer _bb, IDurationCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDurationCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDurationCondition> CreateIDurationCondition(FlatBufferBuilder builder, ESpawnMonsterCompleteCondition Type = ESpawnMonsterCompleteCondition.AllKill, float Duration = 0f, bool Refill = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDuration(builder, Duration);
		AddNullMask(builder, NullMask);
		AddRefill(builder, Refill);
		AddType(builder, Type);
		return EndIDurationCondition(builder);
	}

	public static void StartIDurationCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ESpawnMonsterCompleteCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(1, duration, 0.0);
	}

	public static void AddRefill(FlatBufferBuilder builder, bool refill)
	{
		builder.AddBool(2, refill, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDurationCondition> EndIDurationCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDurationCondition>(builder.EndTable());
	}

	public IDurationConditionT UnPack()
	{
		IDurationConditionT durationConditionT = new IDurationConditionT();
		UnPackTo(durationConditionT);
		return durationConditionT;
	}

	public void UnPackTo(IDurationConditionT _o)
	{
		_o.Type = Type;
		_o.Duration = Duration;
		_o.Refill = Refill;
		_o.NullMask = NullMask;
	}

	public static Offset<IDurationCondition> Pack(FlatBufferBuilder builder, IDurationConditionT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDurationCondition(builder, _o.Type, _o.Duration, _o.Refill, _o.NullMask);
	}
}
