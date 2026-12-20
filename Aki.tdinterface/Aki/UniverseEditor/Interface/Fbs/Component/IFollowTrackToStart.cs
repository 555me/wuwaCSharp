using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowTrackToStart : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFollowTrackEndType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFollowTrackEndType.ToStart;
			}
			return (EFollowTrackEndType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IFollowTrackToStart GetRootAsIFollowTrackToStart(ByteBuffer _bb)
	{
		return GetRootAsIFollowTrackToStart(_bb, default);
	}

	public static IFollowTrackToStart GetRootAsIFollowTrackToStart(ByteBuffer _bb, IFollowTrackToStart obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowTrackToStart __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
