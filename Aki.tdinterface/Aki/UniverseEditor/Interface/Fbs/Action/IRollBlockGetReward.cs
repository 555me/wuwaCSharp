using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRollBlockGetReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRollBlockGetReward GetRootAsIRollBlockGetReward(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockGetReward(_bb, default);
	}

	public static IRollBlockGetReward GetRootAsIRollBlockGetReward(ByteBuffer _bb, IRollBlockGetReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockGetReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIRollBlockGetReward(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IRollBlockGetReward> EndIRollBlockGetReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockGetReward>(builder.EndTable());
	}

	public IRollBlockGetRewardT UnPack()
	{
		IRollBlockGetRewardT rollBlockGetRewardT = new IRollBlockGetRewardT();
		UnPackTo(rollBlockGetRewardT);
		return rollBlockGetRewardT;
	}

	public void UnPackTo(IRollBlockGetRewardT _o)
	{
	}

	public static Offset<IRollBlockGetReward> Pack(FlatBufferBuilder builder, IRollBlockGetRewardT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIRollBlockGetReward(builder);
		return EndIRollBlockGetReward(builder);
	}
}
