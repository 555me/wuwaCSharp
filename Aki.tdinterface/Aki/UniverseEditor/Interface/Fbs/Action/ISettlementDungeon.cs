using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISettlementDungeon : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISettlementDungeon GetRootAsISettlementDungeon(ByteBuffer _bb)
	{
		return GetRootAsISettlementDungeon(_bb, default);
	}

	public static ISettlementDungeon GetRootAsISettlementDungeon(ByteBuffer _bb, ISettlementDungeon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISettlementDungeon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartISettlementDungeon(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<ISettlementDungeon> EndISettlementDungeon(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISettlementDungeon>(builder.EndTable());
	}

	public ISettlementDungeonT UnPack()
	{
		ISettlementDungeonT settlementDungeonT = new ISettlementDungeonT();
		UnPackTo(settlementDungeonT);
		return settlementDungeonT;
	}

	public void UnPackTo(ISettlementDungeonT _o)
	{
	}

	public static Offset<ISettlementDungeon> Pack(FlatBufferBuilder builder, ISettlementDungeonT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartISettlementDungeon(builder);
		return EndISettlementDungeon(builder);
	}
}
