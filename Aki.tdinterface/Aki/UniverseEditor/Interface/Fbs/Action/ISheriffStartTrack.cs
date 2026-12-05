using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISheriffStartTrack : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTipType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return (ECommonTipType)__p.bb.Get(num + __p.bb_pos);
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISheriffStartTrack GetRootAsISheriffStartTrack(ByteBuffer _bb)
	{
		return GetRootAsISheriffStartTrack(_bb, default);
	}

	public static ISheriffStartTrack GetRootAsISheriffStartTrack(ByteBuffer _bb, ISheriffStartTrack obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISheriffStartTrack __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISheriffStartTrack> CreateISheriffStartTrack(FlatBufferBuilder builder, ECommonTipType Type = ECommonTipType.ChallengeCondition, int AnomalyId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAnomalyId(builder, AnomalyId);
		AddType(builder, Type);
		return EndISheriffStartTrack(builder);
	}

	public static void StartISheriffStartTrack(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAnomalyId(FlatBufferBuilder builder, int anomalyId)
	{
		builder.AddInt(1, anomalyId, 0);
	}

	public static Offset<ISheriffStartTrack> EndISheriffStartTrack(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISheriffStartTrack>(builder.EndTable());
	}

	public ISheriffStartTrackT UnPack()
	{
		ISheriffStartTrackT sheriffStartTrackT = new ISheriffStartTrackT();
		UnPackTo(sheriffStartTrackT);
		return sheriffStartTrackT;
	}

	public void UnPackTo(ISheriffStartTrackT _o)
	{
		_o.Type = Type;
		_o.AnomalyId = AnomalyId;
	}

	public static Offset<ISheriffStartTrack> Pack(FlatBufferBuilder builder, ISheriffStartTrackT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISheriffStartTrack(builder, _o.Type, _o.AnomalyId);
	}
}
