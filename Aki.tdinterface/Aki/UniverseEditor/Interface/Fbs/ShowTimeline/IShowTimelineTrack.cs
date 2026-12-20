using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct IShowTimelineTrack : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int FramesLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IShowTimelineTrack GetRootAsIShowTimelineTrack(ByteBuffer _bb)
	{
		return GetRootAsIShowTimelineTrack(_bb, default);
	}

	public static IShowTimelineTrack GetRootAsIShowTimelineTrack(ByteBuffer _bb, IShowTimelineTrack obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTimelineTrack __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IShowTimelineFrame? Frames(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IShowTimelineFrame).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
