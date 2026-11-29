using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPavedWayConfig : IFlatbufferObject
{
	private Struct __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool AutoSprint => __p.bb.Get(__p.bb_pos) != 0;

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Struct(_i, _bb);
	}

	public IPavedWayConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPavedWayConfig> CreateIPavedWayConfig(FlatBufferBuilder builder, bool AutoSprint)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		builder.Prep(1, 1);
		builder.PutBool(AutoSprint);
		return new Offset<IPavedWayConfig>(builder.Offset);
	}

	public IPavedWayConfigT UnPack()
	{
		IPavedWayConfigT pavedWayConfigT = new IPavedWayConfigT();
		UnPackTo(pavedWayConfigT);
		return pavedWayConfigT;
	}

	public void UnPackTo(IPavedWayConfigT _o)
	{
		_o.AutoSprint = AutoSprint;
	}

	public static Offset<IPavedWayConfig> Pack(FlatBufferBuilder builder, IPavedWayConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPavedWayConfig(builder, _o.AutoSprint);
	}
}
