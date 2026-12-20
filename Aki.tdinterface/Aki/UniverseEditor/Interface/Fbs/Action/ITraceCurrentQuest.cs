using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITraceCurrentQuest : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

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
}
