using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IMechaTrackScoreStuntAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMechaTrackScoreDetectionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMechaTrackScoreDetectionType.StuntAction;
			}
			return (EMechaTrackScoreDetectionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IMechaTrackScoreStuntAction GetRootAsIMechaTrackScoreStuntAction(ByteBuffer _bb)
	{
		return GetRootAsIMechaTrackScoreStuntAction(_bb, default);
	}

	public static IMechaTrackScoreStuntAction GetRootAsIMechaTrackScoreStuntAction(ByteBuffer _bb, IMechaTrackScoreStuntAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechaTrackScoreStuntAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
