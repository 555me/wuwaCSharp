using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IBehindScoreLeCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartSkillConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartSkillConditionType.RemainScoreGe;
			}
			return (EDartSkillConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Score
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

	public static IBehindScoreLeCondition GetRootAsIBehindScoreLeCondition(ByteBuffer _bb)
	{
		return GetRootAsIBehindScoreLeCondition(_bb, default);
	}

	public static IBehindScoreLeCondition GetRootAsIBehindScoreLeCondition(ByteBuffer _bb, IBehindScoreLeCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBehindScoreLeCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBehindScoreLeCondition> CreateIBehindScoreLeCondition(FlatBufferBuilder builder, EDartSkillConditionType Type = EDartSkillConditionType.RemainScoreGe, int Score = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddScore(builder, Score);
		AddType(builder, Type);
		return EndIBehindScoreLeCondition(builder);
	}

	public static void StartIBehindScoreLeCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EDartSkillConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddScore(FlatBufferBuilder builder, int score)
	{
		builder.AddInt(1, score, 0);
	}

	public static Offset<IBehindScoreLeCondition> EndIBehindScoreLeCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBehindScoreLeCondition>(builder.EndTable());
	}

	public IBehindScoreLeConditionT UnPack()
	{
		IBehindScoreLeConditionT behindScoreLeConditionT = new IBehindScoreLeConditionT();
		UnPackTo(behindScoreLeConditionT);
		return behindScoreLeConditionT;
	}

	public void UnPackTo(IBehindScoreLeConditionT _o)
	{
		_o.Type = Type;
		_o.Score = Score;
	}

	public static Offset<IBehindScoreLeCondition> Pack(FlatBufferBuilder builder, IBehindScoreLeConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBehindScoreLeCondition(builder, _o.Type, _o.Score);
	}
}
