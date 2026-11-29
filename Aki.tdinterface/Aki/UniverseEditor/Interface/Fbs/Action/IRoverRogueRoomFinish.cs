using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRoverRogueRoomFinish : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRoverRogueRoomFinish GetRootAsIRoverRogueRoomFinish(ByteBuffer _bb)
	{
		return GetRootAsIRoverRogueRoomFinish(_bb, default);
	}

	public static IRoverRogueRoomFinish GetRootAsIRoverRogueRoomFinish(ByteBuffer _bb, IRoverRogueRoomFinish obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoverRogueRoomFinish __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIRoverRogueRoomFinish(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IRoverRogueRoomFinish> EndIRoverRogueRoomFinish(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoverRogueRoomFinish>(builder.EndTable());
	}

	public IRoverRogueRoomFinishT UnPack()
	{
		IRoverRogueRoomFinishT roverRogueRoomFinishT = new IRoverRogueRoomFinishT();
		UnPackTo(roverRogueRoomFinishT);
		return roverRogueRoomFinishT;
	}

	public void UnPackTo(IRoverRogueRoomFinishT _o)
	{
	}

	public static Offset<IRoverRogueRoomFinish> Pack(FlatBufferBuilder builder, IRoverRogueRoomFinishT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIRoverRogueRoomFinish(builder);
		return EndIRoverRogueRoomFinish(builder);
	}
}
