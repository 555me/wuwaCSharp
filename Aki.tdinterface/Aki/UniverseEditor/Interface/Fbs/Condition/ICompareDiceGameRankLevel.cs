using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareDiceGameRankLevel : IFlatbufferObject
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

	public int ActivityId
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

	public int Rank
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

	public static ICompareDiceGameRankLevel GetRootAsICompareDiceGameRankLevel(ByteBuffer _bb)
	{
		return GetRootAsICompareDiceGameRankLevel(_bb, default);
	}

	public static ICompareDiceGameRankLevel GetRootAsICompareDiceGameRankLevel(ByteBuffer _bb, ICompareDiceGameRankLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareDiceGameRankLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareDiceGameRankLevel> CreateICompareDiceGameRankLevel(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int ActivityId = 0, ECompare Compare = ECompare.Eq, int Rank = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddRank(builder, Rank);
		AddActivityId(builder, ActivityId);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICompareDiceGameRankLevel(builder);
	}

	public static void StartICompareDiceGameRankLevel(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddActivityId(FlatBufferBuilder builder, int activityId)
	{
		builder.AddInt(1, activityId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static void AddRank(FlatBufferBuilder builder, int rank)
	{
		builder.AddInt(3, rank, 0);
	}

	public static Offset<ICompareDiceGameRankLevel> EndICompareDiceGameRankLevel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareDiceGameRankLevel>(builder.EndTable());
	}

	public ICompareDiceGameRankLevelT UnPack()
	{
		ICompareDiceGameRankLevelT compareDiceGameRankLevelT = new ICompareDiceGameRankLevelT();
		UnPackTo(compareDiceGameRankLevelT);
		return compareDiceGameRankLevelT;
	}

	public void UnPackTo(ICompareDiceGameRankLevelT _o)
	{
		_o.Type = Type;
		_o.ActivityId = ActivityId;
		_o.Compare = Compare;
		_o.Rank = Rank;
	}

	public static Offset<ICompareDiceGameRankLevel> Pack(FlatBufferBuilder builder, ICompareDiceGameRankLevelT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompareDiceGameRankLevel(builder, _o.Type, _o.ActivityId, _o.Compare, _o.Rank);
	}
}
