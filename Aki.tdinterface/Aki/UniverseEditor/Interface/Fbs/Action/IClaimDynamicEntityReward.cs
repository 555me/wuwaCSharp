using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClaimDynamicEntityReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IClaimDynamicTrafficReward? RewardType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IClaimDynamicTrafficReward).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClaimDynamicEntityReward GetRootAsIClaimDynamicEntityReward(ByteBuffer _bb)
	{
		return GetRootAsIClaimDynamicEntityReward(_bb, default);
	}

	public static IClaimDynamicEntityReward GetRootAsIClaimDynamicEntityReward(ByteBuffer _bb, IClaimDynamicEntityReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClaimDynamicEntityReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClaimDynamicEntityReward> CreateIClaimDynamicEntityReward(FlatBufferBuilder builder, Offset<IClaimDynamicTrafficReward> RewardTypeOffset = default(Offset<IClaimDynamicTrafficReward>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddRewardType(builder, RewardTypeOffset);
		return EndIClaimDynamicEntityReward(builder);
	}

	public static void StartIClaimDynamicEntityReward(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddRewardType(FlatBufferBuilder builder, Offset<IClaimDynamicTrafficReward> rewardTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, rewardTypeOffset.Value, 0);
	}

	public static Offset<IClaimDynamicEntityReward> EndIClaimDynamicEntityReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClaimDynamicEntityReward>(builder.EndTable());
	}

	public IClaimDynamicEntityRewardT UnPack()
	{
		IClaimDynamicEntityRewardT claimDynamicEntityRewardT = new IClaimDynamicEntityRewardT();
		UnPackTo(claimDynamicEntityRewardT);
		return claimDynamicEntityRewardT;
	}

	public void UnPackTo(IClaimDynamicEntityRewardT _o)
	{
		_o.RewardType = (RewardType.HasValue ? RewardType.Value.UnPack() : null);
	}

	public static Offset<IClaimDynamicEntityReward> Pack(FlatBufferBuilder builder, IClaimDynamicEntityRewardT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IClaimDynamicTrafficReward> rewardTypeOffset = ((_o.RewardType == null) ? default(Offset<IClaimDynamicTrafficReward>) : IClaimDynamicTrafficReward.Pack(builder, _o.RewardType));
		return CreateIClaimDynamicEntityReward(builder, rewardTypeOffset);
	}
}
