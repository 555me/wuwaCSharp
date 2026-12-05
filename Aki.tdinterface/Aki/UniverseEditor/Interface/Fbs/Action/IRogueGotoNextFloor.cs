using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRogueGotoNextFloor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRogueGotoNextFloor GetRootAsIRogueGotoNextFloor(ByteBuffer _bb)
	{
		return GetRootAsIRogueGotoNextFloor(_bb, default);
	}

	public static IRogueGotoNextFloor GetRootAsIRogueGotoNextFloor(ByteBuffer _bb, IRogueGotoNextFloor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRogueGotoNextFloor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIRogueGotoNextFloor(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IRogueGotoNextFloor> EndIRogueGotoNextFloor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRogueGotoNextFloor>(builder.EndTable());
	}

	public IRogueGotoNextFloorT UnPack()
	{
		IRogueGotoNextFloorT rogueGotoNextFloorT = new IRogueGotoNextFloorT();
		UnPackTo(rogueGotoNextFloorT);
		return rogueGotoNextFloorT;
	}

	public void UnPackTo(IRogueGotoNextFloorT _o)
	{
	}

	public static Offset<IRogueGotoNextFloor> Pack(FlatBufferBuilder builder, IRogueGotoNextFloorT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIRogueGotoNextFloor(builder);
		return EndIRogueGotoNextFloor(builder);
	}
}
