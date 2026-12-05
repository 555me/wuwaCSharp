using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISlashAndTowerGotoNextFloor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISlashAndTowerGotoNextFloor GetRootAsISlashAndTowerGotoNextFloor(ByteBuffer _bb)
	{
		return GetRootAsISlashAndTowerGotoNextFloor(_bb, default);
	}

	public static ISlashAndTowerGotoNextFloor GetRootAsISlashAndTowerGotoNextFloor(ByteBuffer _bb, ISlashAndTowerGotoNextFloor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISlashAndTowerGotoNextFloor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartISlashAndTowerGotoNextFloor(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<ISlashAndTowerGotoNextFloor> EndISlashAndTowerGotoNextFloor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISlashAndTowerGotoNextFloor>(builder.EndTable());
	}

	public ISlashAndTowerGotoNextFloorT UnPack()
	{
		ISlashAndTowerGotoNextFloorT slashAndTowerGotoNextFloorT = new ISlashAndTowerGotoNextFloorT();
		UnPackTo(slashAndTowerGotoNextFloorT);
		return slashAndTowerGotoNextFloorT;
	}

	public void UnPackTo(ISlashAndTowerGotoNextFloorT _o)
	{
	}

	public static Offset<ISlashAndTowerGotoNextFloor> Pack(FlatBufferBuilder builder, ISlashAndTowerGotoNextFloorT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartISlashAndTowerGotoNextFloor(builder);
		return EndISlashAndTowerGotoNextFloor(builder);
	}
}
