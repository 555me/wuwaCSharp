using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRoverRogueCreateRoomReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RewardType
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRoverRogueCreateRoomReward GetRootAsIRoverRogueCreateRoomReward(ByteBuffer _bb)
	{
		return GetRootAsIRoverRogueCreateRoomReward(_bb, default);
	}

	public static IRoverRogueCreateRoomReward GetRootAsIRoverRogueCreateRoomReward(ByteBuffer _bb, IRoverRogueCreateRoomReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoverRogueCreateRoomReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoverRogueCreateRoomReward> CreateIRoverRogueCreateRoomReward(FlatBufferBuilder builder, int RewardType = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddRewardType(builder, RewardType);
		return EndIRoverRogueCreateRoomReward(builder);
	}

	public static void StartIRoverRogueCreateRoomReward(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddRewardType(FlatBufferBuilder builder, int rewardType)
	{
		builder.AddInt(0, rewardType, 0);
	}

	public static Offset<IRoverRogueCreateRoomReward> EndIRoverRogueCreateRoomReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoverRogueCreateRoomReward>(builder.EndTable());
	}

	public IRoverRogueCreateRoomRewardT UnPack()
	{
		IRoverRogueCreateRoomRewardT roverRogueCreateRoomRewardT = new IRoverRogueCreateRoomRewardT();
		UnPackTo(roverRogueCreateRoomRewardT);
		return roverRogueCreateRoomRewardT;
	}

	public void UnPackTo(IRoverRogueCreateRoomRewardT _o)
	{
		_o.RewardType = RewardType;
	}

	public static Offset<IRoverRogueCreateRoomReward> Pack(FlatBufferBuilder builder, IRoverRogueCreateRoomRewardT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoverRogueCreateRoomReward(builder, _o.RewardType);
	}
}
