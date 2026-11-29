using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckTetrisEndlessScore : IFlatbufferObject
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

	public int DungeonId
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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetScore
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckTetrisEndlessScore GetRootAsICheckTetrisEndlessScore(ByteBuffer _bb)
	{
		return GetRootAsICheckTetrisEndlessScore(_bb, default);
	}

	public static ICheckTetrisEndlessScore GetRootAsICheckTetrisEndlessScore(ByteBuffer _bb, ICheckTetrisEndlessScore obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckTetrisEndlessScore __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckTetrisEndlessScore> CreateICheckTetrisEndlessScore(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int DungeonId = 0, ECompare Compare = ECompare.Eq, int TargetScore = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTargetScore(builder, TargetScore);
		AddDungeonId(builder, DungeonId);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckTetrisEndlessScore(builder);
	}

	public static void StartICheckTetrisEndlessScore(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(1, dungeonId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static void AddTargetScore(FlatBufferBuilder builder, int targetScore)
	{
		builder.AddInt(3, targetScore, 0);
	}

	public static Offset<ICheckTetrisEndlessScore> EndICheckTetrisEndlessScore(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckTetrisEndlessScore>(builder.EndTable());
	}

	public ICheckTetrisEndlessScoreT UnPack()
	{
		ICheckTetrisEndlessScoreT checkTetrisEndlessScoreT = new ICheckTetrisEndlessScoreT();
		UnPackTo(checkTetrisEndlessScoreT);
		return checkTetrisEndlessScoreT;
	}

	public void UnPackTo(ICheckTetrisEndlessScoreT _o)
	{
		_o.Type = Type;
		_o.DungeonId = DungeonId;
		_o.Compare = Compare;
		_o.TargetScore = TargetScore;
	}

	public static Offset<ICheckTetrisEndlessScore> Pack(FlatBufferBuilder builder, ICheckTetrisEndlessScoreT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckTetrisEndlessScore(builder, _o.Type, _o.DungeonId, _o.Compare, _o.TargetScore);
	}
}
