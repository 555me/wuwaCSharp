using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDangoAbyssReceiveReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDangoAbyssReceiveReward GetRootAsIDangoAbyssReceiveReward(ByteBuffer _bb)
	{
		return GetRootAsIDangoAbyssReceiveReward(_bb, default);
	}

	public static IDangoAbyssReceiveReward GetRootAsIDangoAbyssReceiveReward(ByteBuffer _bb, IDangoAbyssReceiveReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDangoAbyssReceiveReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIDangoAbyssReceiveReward(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IDangoAbyssReceiveReward> EndIDangoAbyssReceiveReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDangoAbyssReceiveReward>(builder.EndTable());
	}

	public IDangoAbyssReceiveRewardT UnPack()
	{
		IDangoAbyssReceiveRewardT dangoAbyssReceiveRewardT = new IDangoAbyssReceiveRewardT();
		UnPackTo(dangoAbyssReceiveRewardT);
		return dangoAbyssReceiveRewardT;
	}

	public void UnPackTo(IDangoAbyssReceiveRewardT _o)
	{
	}

	public static Offset<IDangoAbyssReceiveReward> Pack(FlatBufferBuilder builder, IDangoAbyssReceiveRewardT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIDangoAbyssReceiveReward(builder);
		return EndIDangoAbyssReceiveReward(builder);
	}
}
