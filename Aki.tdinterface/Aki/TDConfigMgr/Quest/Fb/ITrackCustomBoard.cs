using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrackCustomBoard
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrackCustomBoard Instance;

	private IPhoneMessageBoardConfig? _TrackPhoneMessageBoardCache;

	private bool _TrackPhoneMessageBoardInited;

	private ITrackQuestBranchBoardConfig? _TrackQuestBranchBoardCache;

	private bool _TrackQuestBranchBoardInited;

	private ISheriffAnomalyProgressBoardConfig? _SheriffAnomalyProgressBoardCache;

	private bool _SheriffAnomalyProgressBoardInited;

	private ISheriffReasoningBoardConfig? _SheriffReasoningBoardCache;

	private bool _SheriffReasoningBoardInited;

	private ISheriffMainBoardConfig? _SheriffMainBoardCache;

	private bool _SheriffMainBoardInited;

	private ISheriffClueDetailBoardConfig? _SheriffClueDetailBoardCache;

	private bool _SheriffClueDetailBoardInited;

	private ITrackReturnDungeon? _TrackReturnDungeonCache;

	private bool _TrackReturnDungeonInited;

	private ITrackHandBookBoardConfig? _TrackHandBookBoardCache;

	private bool _TrackHandBookBoardInited;

	public virtual IPhoneMessageBoardConfig? TrackPhoneMessageBoard
	{
		get
		{
			if (_TrackPhoneMessageBoardInited)
			{
				return _TrackPhoneMessageBoardCache;
			}
			_TrackPhoneMessageBoardInited = true;
			_TrackPhoneMessageBoardCache = IPhoneMessageBoardConfig.Create(Instance.TrackPhoneMessageBoard);
			return _TrackPhoneMessageBoardCache;
		}
	}

	public virtual ITrackQuestBranchBoardConfig? TrackQuestBranchBoard
	{
		get
		{
			if (_TrackQuestBranchBoardInited)
			{
				return _TrackQuestBranchBoardCache;
			}
			_TrackQuestBranchBoardInited = true;
			_TrackQuestBranchBoardCache = ITrackQuestBranchBoardConfig.Create(Instance.TrackQuestBranchBoard);
			return _TrackQuestBranchBoardCache;
		}
	}

	public virtual ISheriffAnomalyProgressBoardConfig? SheriffAnomalyProgressBoard
	{
		get
		{
			if (_SheriffAnomalyProgressBoardInited)
			{
				return _SheriffAnomalyProgressBoardCache;
			}
			_SheriffAnomalyProgressBoardInited = true;
			_SheriffAnomalyProgressBoardCache = ISheriffAnomalyProgressBoardConfig.Create(Instance.SheriffAnomalyProgressBoard);
			return _SheriffAnomalyProgressBoardCache;
		}
	}

	public virtual ISheriffReasoningBoardConfig? SheriffReasoningBoard
	{
		get
		{
			if (_SheriffReasoningBoardInited)
			{
				return _SheriffReasoningBoardCache;
			}
			_SheriffReasoningBoardInited = true;
			_SheriffReasoningBoardCache = ISheriffReasoningBoardConfig.Create(Instance.SheriffReasoningBoard);
			return _SheriffReasoningBoardCache;
		}
	}

	public virtual ISheriffMainBoardConfig? SheriffMainBoard
	{
		get
		{
			if (_SheriffMainBoardInited)
			{
				return _SheriffMainBoardCache;
			}
			_SheriffMainBoardInited = true;
			_SheriffMainBoardCache = ISheriffMainBoardConfig.Create(Instance.SheriffMainBoard);
			return _SheriffMainBoardCache;
		}
	}

	public virtual ISheriffClueDetailBoardConfig? SheriffClueDetailBoard
	{
		get
		{
			if (_SheriffClueDetailBoardInited)
			{
				return _SheriffClueDetailBoardCache;
			}
			_SheriffClueDetailBoardInited = true;
			_SheriffClueDetailBoardCache = ISheriffClueDetailBoardConfig.Create(Instance.SheriffClueDetailBoard);
			return _SheriffClueDetailBoardCache;
		}
	}

	public virtual ITrackReturnDungeon? TrackReturnDungeon
	{
		get
		{
			if (_TrackReturnDungeonInited)
			{
				return _TrackReturnDungeonCache;
			}
			_TrackReturnDungeonInited = true;
			_TrackReturnDungeonCache = ITrackReturnDungeon.Create(Instance.TrackReturnDungeon);
			return _TrackReturnDungeonCache;
		}
	}

	public virtual ITrackHandBookBoardConfig? TrackHandBookBoard
	{
		get
		{
			if (_TrackHandBookBoardInited)
			{
				return _TrackHandBookBoardCache;
			}
			_TrackHandBookBoardInited = true;
			_TrackHandBookBoardCache = ITrackHandBookBoardConfig.Create(Instance.TrackHandBookBoard);
			return _TrackHandBookBoardCache;
		}
	}

	public static ITrackCustomBoard Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrackCustomBoard? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrackCustomBoard
		{
			Instance = instance.Value
		};
	}
}
