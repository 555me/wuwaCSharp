using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDollGrabInfiniteScoreReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TargetScore
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RewardId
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

	public static IDollGrabInfiniteScoreReward GetRootAsIDollGrabInfiniteScoreReward(ByteBuffer _bb)
	{
		return GetRootAsIDollGrabInfiniteScoreReward(_bb, default);
	}

	public static IDollGrabInfiniteScoreReward GetRootAsIDollGrabInfiniteScoreReward(ByteBuffer _bb, IDollGrabInfiniteScoreReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollGrabInfiniteScoreReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDollGrabInfiniteScoreReward> CreateIDollGrabInfiniteScoreReward(FlatBufferBuilder builder, int TargetScore = 0, int RewardId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRewardId(builder, RewardId);
		AddTargetScore(builder, TargetScore);
		return EndIDollGrabInfiniteScoreReward(builder);
	}

	public static void StartIDollGrabInfiniteScoreReward(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTargetScore(FlatBufferBuilder builder, int targetScore)
	{
		builder.AddInt(0, targetScore, 0);
	}

	public static void AddRewardId(FlatBufferBuilder builder, int rewardId)
	{
		builder.AddInt(1, rewardId, 0);
	}

	public static Offset<IDollGrabInfiniteScoreReward> EndIDollGrabInfiniteScoreReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDollGrabInfiniteScoreReward>(builder.EndTable());
	}

	public IDollGrabInfiniteScoreRewardT UnPack()
	{
		IDollGrabInfiniteScoreRewardT dollGrabInfiniteScoreRewardT = new IDollGrabInfiniteScoreRewardT();
		UnPackTo(dollGrabInfiniteScoreRewardT);
		return dollGrabInfiniteScoreRewardT;
	}

	public void UnPackTo(IDollGrabInfiniteScoreRewardT _o)
	{
		_o.TargetScore = TargetScore;
		_o.RewardId = RewardId;
	}

	public static Offset<IDollGrabInfiniteScoreReward> Pack(FlatBufferBuilder builder, IDollGrabInfiniteScoreRewardT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDollGrabInfiniteScoreReward(builder, _o.TargetScore, _o.RewardId);
	}
}
