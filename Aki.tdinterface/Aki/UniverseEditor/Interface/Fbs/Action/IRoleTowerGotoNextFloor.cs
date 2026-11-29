using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRoleTowerGotoNextFloor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRoleTowerGotoNextFloor GetRootAsIRoleTowerGotoNextFloor(ByteBuffer _bb)
	{
		return GetRootAsIRoleTowerGotoNextFloor(_bb, default);
	}

	public static IRoleTowerGotoNextFloor GetRootAsIRoleTowerGotoNextFloor(ByteBuffer _bb, IRoleTowerGotoNextFloor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleTowerGotoNextFloor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIRoleTowerGotoNextFloor(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IRoleTowerGotoNextFloor> EndIRoleTowerGotoNextFloor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleTowerGotoNextFloor>(builder.EndTable());
	}

	public IRoleTowerGotoNextFloorT UnPack()
	{
		IRoleTowerGotoNextFloorT roleTowerGotoNextFloorT = new IRoleTowerGotoNextFloorT();
		UnPackTo(roleTowerGotoNextFloorT);
		return roleTowerGotoNextFloorT;
	}

	public void UnPackTo(IRoleTowerGotoNextFloorT _o)
	{
	}

	public static Offset<IRoleTowerGotoNextFloor> Pack(FlatBufferBuilder builder, IRoleTowerGotoNextFloorT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIRoleTowerGotoNextFloor(builder);
		return EndIRoleTowerGotoNextFloor(builder);
	}
}
