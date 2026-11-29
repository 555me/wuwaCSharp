using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDarkTideApplyRewardEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IDarkTideApplyRewardEffectRefreshDyingCount? RewardConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IDarkTideApplyRewardEffectRefreshDyingCount).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideApplyRewardEffect GetRootAsIDarkTideApplyRewardEffect(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideApplyRewardEffect(_bb, default);
	}

	public static IDarkTideApplyRewardEffect GetRootAsIDarkTideApplyRewardEffect(ByteBuffer _bb, IDarkTideApplyRewardEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideApplyRewardEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideApplyRewardEffect> CreateIDarkTideApplyRewardEffect(FlatBufferBuilder builder, Offset<IDarkTideApplyRewardEffectRefreshDyingCount> RewardConfigOffset = default(Offset<IDarkTideApplyRewardEffectRefreshDyingCount>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddRewardConfig(builder, RewardConfigOffset);
		return EndIDarkTideApplyRewardEffect(builder);
	}

	public static void StartIDarkTideApplyRewardEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddRewardConfig(FlatBufferBuilder builder, Offset<IDarkTideApplyRewardEffectRefreshDyingCount> rewardConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, rewardConfigOffset.Value, 0);
	}

	public static Offset<IDarkTideApplyRewardEffect> EndIDarkTideApplyRewardEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideApplyRewardEffect>(builder.EndTable());
	}

	public IDarkTideApplyRewardEffectT UnPack()
	{
		IDarkTideApplyRewardEffectT darkTideApplyRewardEffectT = new IDarkTideApplyRewardEffectT();
		UnPackTo(darkTideApplyRewardEffectT);
		return darkTideApplyRewardEffectT;
	}

	public void UnPackTo(IDarkTideApplyRewardEffectT _o)
	{
		_o.RewardConfig = (RewardConfig.HasValue ? RewardConfig.Value.UnPack() : null);
	}

	public static Offset<IDarkTideApplyRewardEffect> Pack(FlatBufferBuilder builder, IDarkTideApplyRewardEffectT _o)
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
		Offset<IDarkTideApplyRewardEffectRefreshDyingCount> rewardConfigOffset = ((_o.RewardConfig == null) ? default(Offset<IDarkTideApplyRewardEffectRefreshDyingCount>) : IDarkTideApplyRewardEffectRefreshDyingCount.Pack(builder, _o.RewardConfig));
		return CreateIDarkTideApplyRewardEffect(builder, rewardConfigOffset);
	}
}
