using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IHoldBreathResult : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartSkillResultType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartSkillResultType.NoBust;
			}
			return (EDartSkillResultType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Probability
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

	public int SpeedReducePercent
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

	public static IHoldBreathResult GetRootAsIHoldBreathResult(ByteBuffer _bb)
	{
		return GetRootAsIHoldBreathResult(_bb, default);
	}

	public static IHoldBreathResult GetRootAsIHoldBreathResult(ByteBuffer _bb, IHoldBreathResult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHoldBreathResult __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHoldBreathResult> CreateIHoldBreathResult(FlatBufferBuilder builder, EDartSkillResultType Type = EDartSkillResultType.NoBust, int Probability = 0, int SpeedReducePercent = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSpeedReducePercent(builder, SpeedReducePercent);
		AddProbability(builder, Probability);
		AddType(builder, Type);
		return EndIHoldBreathResult(builder);
	}

	public static void StartIHoldBreathResult(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EDartSkillResultType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddProbability(FlatBufferBuilder builder, int probability)
	{
		builder.AddInt(1, probability, 0);
	}

	public static void AddSpeedReducePercent(FlatBufferBuilder builder, int speedReducePercent)
	{
		builder.AddInt(2, speedReducePercent, 0);
	}

	public static Offset<IHoldBreathResult> EndIHoldBreathResult(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHoldBreathResult>(builder.EndTable());
	}

	public IHoldBreathResultT UnPack()
	{
		IHoldBreathResultT holdBreathResultT = new IHoldBreathResultT();
		UnPackTo(holdBreathResultT);
		return holdBreathResultT;
	}

	public void UnPackTo(IHoldBreathResultT _o)
	{
		_o.Type = Type;
		_o.Probability = Probability;
		_o.SpeedReducePercent = SpeedReducePercent;
	}

	public static Offset<IHoldBreathResult> Pack(FlatBufferBuilder builder, IHoldBreathResultT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHoldBreathResult(builder, _o.Type, _o.Probability, _o.SpeedReducePercent);
	}
}
