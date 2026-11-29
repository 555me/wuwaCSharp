using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkAkEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITalkAkEvent GetRootAsITalkAkEvent(ByteBuffer _bb)
	{
		return GetRootAsITalkAkEvent(_bb, default);
	}

	public static ITalkAkEvent GetRootAsITalkAkEvent(ByteBuffer _bb, ITalkAkEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkAkEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartITalkAkEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<ITalkAkEvent> EndITalkAkEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkAkEvent>(builder.EndTable());
	}

	public ITalkAkEventT UnPack()
	{
		ITalkAkEventT talkAkEventT = new ITalkAkEventT();
		UnPackTo(talkAkEventT);
		return talkAkEventT;
	}

	public void UnPackTo(ITalkAkEventT _o)
	{
	}

	public static Offset<ITalkAkEvent> Pack(FlatBufferBuilder builder, ITalkAkEventT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartITalkAkEvent(builder);
		return EndITalkAkEvent(builder);
	}
}
