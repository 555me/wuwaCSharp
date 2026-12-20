using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrackCustomBoardOnBtLogicNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IFastReturnMapPos? FastReturnMapPos
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IFastReturnMapPos).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISheriffAnomalyProgressBoardConfig? SheriffAnomalyProgressBoard
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISheriffAnomalyProgressBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISheriffMainBoardConfig? SheriffMainBoard
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISheriffMainBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISheriffClueDetailBoardConfig? SheriffClueDetailBoard
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISheriffClueDetailBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ITrackCustomBoardOnBtLogicNode GetRootAsITrackCustomBoardOnBtLogicNode(ByteBuffer _bb)
	{
		return GetRootAsITrackCustomBoardOnBtLogicNode(_bb, default);
	}

	public static ITrackCustomBoardOnBtLogicNode GetRootAsITrackCustomBoardOnBtLogicNode(ByteBuffer _bb, ITrackCustomBoardOnBtLogicNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrackCustomBoardOnBtLogicNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
