using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITraceCurrentQuest : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITraceCurrentQuest GetRootAsITraceCurrentQuest(ByteBuffer _bb)
	{
		return GetRootAsITraceCurrentQuest(_bb, default);
	}

	public static ITraceCurrentQuest GetRootAsITraceCurrentQuest(ByteBuffer _bb, ITraceCurrentQuest obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITraceCurrentQuest __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartITraceCurrentQuest(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<ITraceCurrentQuest> EndITraceCurrentQuest(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITraceCurrentQuest>(builder.EndTable());
	}

	public ITraceCurrentQuestT UnPack()
	{
		ITraceCurrentQuestT traceCurrentQuestT = new ITraceCurrentQuestT();
		UnPackTo(traceCurrentQuestT);
		return traceCurrentQuestT;
	}

	public void UnPackTo(ITraceCurrentQuestT _o)
	{
	}

	public static Offset<ITraceCurrentQuest> Pack(FlatBufferBuilder builder, ITraceCurrentQuestT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartITraceCurrentQuest(builder);
		return EndITraceCurrentQuest(builder);
	}
}
