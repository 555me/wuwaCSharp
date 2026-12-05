using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDarkTideRefreshBuff : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideRefreshBuff GetRootAsIDarkTideRefreshBuff(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideRefreshBuff(_bb, default);
	}

	public static IDarkTideRefreshBuff GetRootAsIDarkTideRefreshBuff(ByteBuffer _bb, IDarkTideRefreshBuff obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideRefreshBuff __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIDarkTideRefreshBuff(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IDarkTideRefreshBuff> EndIDarkTideRefreshBuff(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideRefreshBuff>(builder.EndTable());
	}

	public IDarkTideRefreshBuffT UnPack()
	{
		IDarkTideRefreshBuffT darkTideRefreshBuffT = new IDarkTideRefreshBuffT();
		UnPackTo(darkTideRefreshBuffT);
		return darkTideRefreshBuffT;
	}

	public void UnPackTo(IDarkTideRefreshBuffT _o)
	{
	}

	public static Offset<IDarkTideRefreshBuff> Pack(FlatBufferBuilder builder, IDarkTideRefreshBuffT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIDarkTideRefreshBuff(builder);
		return EndIDarkTideRefreshBuff(builder);
	}
}
