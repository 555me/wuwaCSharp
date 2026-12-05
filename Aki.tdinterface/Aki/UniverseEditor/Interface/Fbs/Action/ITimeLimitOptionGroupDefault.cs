using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITimeLimitOptionGroupDefault : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETimeLimitOptionGroupStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETimeLimitOptionGroupStyle.Default;
			}
			return (ETimeLimitOptionGroupStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TimeoutOptionIndex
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

	public float TimeLimit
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimeLimitOptionGroupDefault GetRootAsITimeLimitOptionGroupDefault(ByteBuffer _bb)
	{
		return GetRootAsITimeLimitOptionGroupDefault(_bb, default);
	}

	public static ITimeLimitOptionGroupDefault GetRootAsITimeLimitOptionGroupDefault(ByteBuffer _bb, ITimeLimitOptionGroupDefault obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeLimitOptionGroupDefault __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimeLimitOptionGroupDefault> CreateITimeLimitOptionGroupDefault(FlatBufferBuilder builder, ETimeLimitOptionGroupStyle Type = ETimeLimitOptionGroupStyle.Default, int TimeoutOptionIndex = 0, float TimeLimit = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTimeLimit(builder, TimeLimit);
		AddTimeoutOptionIndex(builder, TimeoutOptionIndex);
		AddType(builder, Type);
		return EndITimeLimitOptionGroupDefault(builder);
	}

	public static void StartITimeLimitOptionGroupDefault(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETimeLimitOptionGroupStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTimeoutOptionIndex(FlatBufferBuilder builder, int timeoutOptionIndex)
	{
		builder.AddInt(1, timeoutOptionIndex, 0);
	}

	public static void AddTimeLimit(FlatBufferBuilder builder, float timeLimit)
	{
		builder.AddFloat(2, timeLimit, 0.0);
	}

	public static Offset<ITimeLimitOptionGroupDefault> EndITimeLimitOptionGroupDefault(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeLimitOptionGroupDefault>(builder.EndTable());
	}

	public ITimeLimitOptionGroupDefaultT UnPack()
	{
		ITimeLimitOptionGroupDefaultT timeLimitOptionGroupDefaultT = new ITimeLimitOptionGroupDefaultT();
		UnPackTo(timeLimitOptionGroupDefaultT);
		return timeLimitOptionGroupDefaultT;
	}

	public void UnPackTo(ITimeLimitOptionGroupDefaultT _o)
	{
		_o.Type = Type;
		_o.TimeoutOptionIndex = TimeoutOptionIndex;
		_o.TimeLimit = TimeLimit;
	}

	public static Offset<ITimeLimitOptionGroupDefault> Pack(FlatBufferBuilder builder, ITimeLimitOptionGroupDefaultT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITimeLimitOptionGroupDefault(builder, _o.Type, _o.TimeoutOptionIndex, _o.TimeLimit);
	}
}
