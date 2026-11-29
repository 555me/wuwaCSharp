using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDangoAbyssGotoNextFloor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDangoAbyssGotoNextFloor GetRootAsIDangoAbyssGotoNextFloor(ByteBuffer _bb)
	{
		return GetRootAsIDangoAbyssGotoNextFloor(_bb, default);
	}

	public static IDangoAbyssGotoNextFloor GetRootAsIDangoAbyssGotoNextFloor(ByteBuffer _bb, IDangoAbyssGotoNextFloor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDangoAbyssGotoNextFloor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIDangoAbyssGotoNextFloor(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IDangoAbyssGotoNextFloor> EndIDangoAbyssGotoNextFloor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDangoAbyssGotoNextFloor>(builder.EndTable());
	}

	public IDangoAbyssGotoNextFloorT UnPack()
	{
		IDangoAbyssGotoNextFloorT dangoAbyssGotoNextFloorT = new IDangoAbyssGotoNextFloorT();
		UnPackTo(dangoAbyssGotoNextFloorT);
		return dangoAbyssGotoNextFloorT;
	}

	public void UnPackTo(IDangoAbyssGotoNextFloorT _o)
	{
	}

	public static Offset<IDangoAbyssGotoNextFloor> Pack(FlatBufferBuilder builder, IDangoAbyssGotoNextFloorT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIDangoAbyssGotoNextFloor(builder);
		return EndIDangoAbyssGotoNextFloor(builder);
	}
}
