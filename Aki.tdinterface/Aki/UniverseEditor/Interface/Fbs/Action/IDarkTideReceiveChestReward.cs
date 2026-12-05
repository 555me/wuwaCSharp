using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDarkTideReceiveChestReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideReceiveChestReward GetRootAsIDarkTideReceiveChestReward(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideReceiveChestReward(_bb, default);
	}

	public static IDarkTideReceiveChestReward GetRootAsIDarkTideReceiveChestReward(ByteBuffer _bb, IDarkTideReceiveChestReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideReceiveChestReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIDarkTideReceiveChestReward(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IDarkTideReceiveChestReward> EndIDarkTideReceiveChestReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideReceiveChestReward>(builder.EndTable());
	}

	public IDarkTideReceiveChestRewardT UnPack()
	{
		IDarkTideReceiveChestRewardT darkTideReceiveChestRewardT = new IDarkTideReceiveChestRewardT();
		UnPackTo(darkTideReceiveChestRewardT);
		return darkTideReceiveChestRewardT;
	}

	public void UnPackTo(IDarkTideReceiveChestRewardT _o)
	{
	}

	public static Offset<IDarkTideReceiveChestReward> Pack(FlatBufferBuilder builder, IDarkTideReceiveChestRewardT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIDarkTideReceiveChestReward(builder);
		return EndIDarkTideReceiveChestReward(builder);
	}
}
