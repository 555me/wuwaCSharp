using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrackCustomBoard : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPhoneMessageBoardConfig? TrackPhoneMessageBoard
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPhoneMessageBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITrackQuestBranchBoardConfig? TrackQuestBranchBoard
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITrackQuestBranchBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISheriffAnomalyProgressBoardConfig? SheriffAnomalyProgressBoard
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISheriffAnomalyProgressBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISheriffReasoningBoardConfig? SheriffReasoningBoard
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISheriffReasoningBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISheriffMainBoardConfig? SheriffMainBoard
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ISheriffClueDetailBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITrackReturnDungeon? TrackReturnDungeon
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ITrackReturnDungeon).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITrackHandBookBoardConfig? TrackHandBookBoard
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ITrackHandBookBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ITrackCustomBoard GetRootAsITrackCustomBoard(ByteBuffer _bb)
	{
		return GetRootAsITrackCustomBoard(_bb, default);
	}

	public static ITrackCustomBoard GetRootAsITrackCustomBoard(ByteBuffer _bb, ITrackCustomBoard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrackCustomBoard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
