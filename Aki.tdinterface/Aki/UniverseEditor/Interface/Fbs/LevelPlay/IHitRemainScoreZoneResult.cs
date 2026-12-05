using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IHitRemainScoreZoneResult : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHitRemainScoreZoneResult GetRootAsIHitRemainScoreZoneResult(ByteBuffer _bb)
	{
		return GetRootAsIHitRemainScoreZoneResult(_bb, default);
	}

	public static IHitRemainScoreZoneResult GetRootAsIHitRemainScoreZoneResult(ByteBuffer _bb, IHitRemainScoreZoneResult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitRemainScoreZoneResult __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHitRemainScoreZoneResult> CreateIHitRemainScoreZoneResult(FlatBufferBuilder builder, EDartSkillResultType Type = EDartSkillResultType.NoBust, int Probability = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddProbability(builder, Probability);
		AddType(builder, Type);
		return EndIHitRemainScoreZoneResult(builder);
	}

	public static void StartIHitRemainScoreZoneResult(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EDartSkillResultType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddProbability(FlatBufferBuilder builder, int probability)
	{
		builder.AddInt(1, probability, 0);
	}

	public static Offset<IHitRemainScoreZoneResult> EndIHitRemainScoreZoneResult(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHitRemainScoreZoneResult>(builder.EndTable());
	}

	public IHitRemainScoreZoneResultT UnPack()
	{
		IHitRemainScoreZoneResultT hitRemainScoreZoneResultT = new IHitRemainScoreZoneResultT();
		UnPackTo(hitRemainScoreZoneResultT);
		return hitRemainScoreZoneResultT;
	}

	public void UnPackTo(IHitRemainScoreZoneResultT _o)
	{
		_o.Type = Type;
		_o.Probability = Probability;
	}

	public static Offset<IHitRemainScoreZoneResult> Pack(FlatBufferBuilder builder, IHitRemainScoreZoneResultT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHitRemainScoreZoneResult(builder, _o.Type, _o.Probability);
	}
}
