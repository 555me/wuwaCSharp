using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckSheriffUnlockEnding : IFlatbufferObject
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

	public int AnomalyId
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

	public int EndingId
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

	public static ICheckSheriffUnlockEnding GetRootAsICheckSheriffUnlockEnding(ByteBuffer _bb)
	{
		return GetRootAsICheckSheriffUnlockEnding(_bb, default);
	}

	public static ICheckSheriffUnlockEnding GetRootAsICheckSheriffUnlockEnding(ByteBuffer _bb, ICheckSheriffUnlockEnding obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckSheriffUnlockEnding __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckSheriffUnlockEnding> CreateICheckSheriffUnlockEnding(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int AnomalyId = 0, int EndingId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEndingId(builder, EndingId);
		AddAnomalyId(builder, AnomalyId);
		AddType(builder, Type);
		return EndICheckSheriffUnlockEnding(builder);
	}

	public static void StartICheckSheriffUnlockEnding(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAnomalyId(FlatBufferBuilder builder, int anomalyId)
	{
		builder.AddInt(1, anomalyId, 0);
	}

	public static void AddEndingId(FlatBufferBuilder builder, int endingId)
	{
		builder.AddInt(2, endingId, 0);
	}

	public static Offset<ICheckSheriffUnlockEnding> EndICheckSheriffUnlockEnding(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckSheriffUnlockEnding>(builder.EndTable());
	}

	public ICheckSheriffUnlockEndingT UnPack()
	{
		ICheckSheriffUnlockEndingT checkSheriffUnlockEndingT = new ICheckSheriffUnlockEndingT();
		UnPackTo(checkSheriffUnlockEndingT);
		return checkSheriffUnlockEndingT;
	}

	public void UnPackTo(ICheckSheriffUnlockEndingT _o)
	{
		_o.Type = Type;
		_o.AnomalyId = AnomalyId;
		_o.EndingId = EndingId;
	}

	public static Offset<ICheckSheriffUnlockEnding> Pack(FlatBufferBuilder builder, ICheckSheriffUnlockEndingT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckSheriffUnlockEnding(builder, _o.Type, _o.AnomalyId, _o.EndingId);
	}
}
