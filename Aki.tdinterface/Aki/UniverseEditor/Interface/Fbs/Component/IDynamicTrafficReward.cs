using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicTrafficReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDynamicEntityRewardType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDynamicEntityRewardType.Traffic;
			}
			return (EDynamicEntityRewardType)__p.bb.Get(num + __p.bb_pos);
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

	public static IDynamicTrafficReward GetRootAsIDynamicTrafficReward(ByteBuffer _bb)
	{
		return GetRootAsIDynamicTrafficReward(_bb, default);
	}

	public static IDynamicTrafficReward GetRootAsIDynamicTrafficReward(ByteBuffer _bb, IDynamicTrafficReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicTrafficReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDynamicTrafficReward> CreateIDynamicTrafficReward(FlatBufferBuilder builder, EDynamicEntityRewardType Type = EDynamicEntityRewardType.Traffic, int RewardId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRewardId(builder, RewardId);
		AddType(builder, Type);
		return EndIDynamicTrafficReward(builder);
	}

	public static void StartIDynamicTrafficReward(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EDynamicEntityRewardType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRewardId(FlatBufferBuilder builder, int rewardId)
	{
		builder.AddInt(1, rewardId, 0);
	}

	public static Offset<IDynamicTrafficReward> EndIDynamicTrafficReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicTrafficReward>(builder.EndTable());
	}

	public IDynamicTrafficRewardT UnPack()
	{
		IDynamicTrafficRewardT dynamicTrafficRewardT = new IDynamicTrafficRewardT();
		UnPackTo(dynamicTrafficRewardT);
		return dynamicTrafficRewardT;
	}

	public void UnPackTo(IDynamicTrafficRewardT _o)
	{
		_o.Type = Type;
		_o.RewardId = RewardId;
	}

	public static Offset<IDynamicTrafficReward> Pack(FlatBufferBuilder builder, IDynamicTrafficRewardT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDynamicTrafficReward(builder, _o.Type, _o.RewardId);
	}
}
