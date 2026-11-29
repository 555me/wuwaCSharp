using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClaimLevelPlayReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClaimLevelPlayReward GetRootAsIClaimLevelPlayReward(ByteBuffer _bb)
	{
		return GetRootAsIClaimLevelPlayReward(_bb, default);
	}

	public static IClaimLevelPlayReward GetRootAsIClaimLevelPlayReward(ByteBuffer _bb, IClaimLevelPlayReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClaimLevelPlayReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIClaimLevelPlayReward(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IClaimLevelPlayReward> EndIClaimLevelPlayReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClaimLevelPlayReward>(builder.EndTable());
	}

	public IClaimLevelPlayRewardT UnPack()
	{
		IClaimLevelPlayRewardT claimLevelPlayRewardT = new IClaimLevelPlayRewardT();
		UnPackTo(claimLevelPlayRewardT);
		return claimLevelPlayRewardT;
	}

	public void UnPackTo(IClaimLevelPlayRewardT _o)
	{
	}

	public static Offset<IClaimLevelPlayReward> Pack(FlatBufferBuilder builder, IClaimLevelPlayRewardT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIClaimLevelPlayReward(builder);
		return EndIClaimLevelPlayReward(builder);
	}
}
