using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDangoAbyssCreateRewardTreasureBox : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDangoAbyssCreateRewardTreasureBox GetRootAsIDangoAbyssCreateRewardTreasureBox(ByteBuffer _bb)
	{
		return GetRootAsIDangoAbyssCreateRewardTreasureBox(_bb, default);
	}

	public static IDangoAbyssCreateRewardTreasureBox GetRootAsIDangoAbyssCreateRewardTreasureBox(ByteBuffer _bb, IDangoAbyssCreateRewardTreasureBox obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDangoAbyssCreateRewardTreasureBox __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIDangoAbyssCreateRewardTreasureBox(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IDangoAbyssCreateRewardTreasureBox> EndIDangoAbyssCreateRewardTreasureBox(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDangoAbyssCreateRewardTreasureBox>(builder.EndTable());
	}

	public IDangoAbyssCreateRewardTreasureBoxT UnPack()
	{
		IDangoAbyssCreateRewardTreasureBoxT dangoAbyssCreateRewardTreasureBoxT = new IDangoAbyssCreateRewardTreasureBoxT();
		UnPackTo(dangoAbyssCreateRewardTreasureBoxT);
		return dangoAbyssCreateRewardTreasureBoxT;
	}

	public void UnPackTo(IDangoAbyssCreateRewardTreasureBoxT _o)
	{
	}

	public static Offset<IDangoAbyssCreateRewardTreasureBox> Pack(FlatBufferBuilder builder, IDangoAbyssCreateRewardTreasureBoxT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIDangoAbyssCreateRewardTreasureBox(builder);
		return EndIDangoAbyssCreateRewardTreasureBox(builder);
	}
}
