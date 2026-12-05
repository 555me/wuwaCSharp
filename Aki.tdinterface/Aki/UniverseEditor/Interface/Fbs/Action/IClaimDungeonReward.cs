using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClaimDungeonReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClaimDungeonReward GetRootAsIClaimDungeonReward(ByteBuffer _bb)
	{
		return GetRootAsIClaimDungeonReward(_bb, default);
	}

	public static IClaimDungeonReward GetRootAsIClaimDungeonReward(ByteBuffer _bb, IClaimDungeonReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClaimDungeonReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIClaimDungeonReward(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IClaimDungeonReward> EndIClaimDungeonReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClaimDungeonReward>(builder.EndTable());
	}

	public IClaimDungeonRewardT UnPack()
	{
		IClaimDungeonRewardT claimDungeonRewardT = new IClaimDungeonRewardT();
		UnPackTo(claimDungeonRewardT);
		return claimDungeonRewardT;
	}

	public void UnPackTo(IClaimDungeonRewardT _o)
	{
	}

	public static Offset<IClaimDungeonReward> Pack(FlatBufferBuilder builder, IClaimDungeonRewardT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIClaimDungeonReward(builder);
		return EndIClaimDungeonReward(builder);
	}
}
