using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrackCustomBoard
{
	protected Aki.TDConfigMgr.Quest.Fb.ITrackCustomBoard? FbInstance;

	protected ITrackCustomBoard_SetValue? PocoInterface;

	private IPhoneMessageBoardConfig _TrackPhoneMessageBoardCache;

	private bool _TrackPhoneMessageBoardInited;

	private ITrackQuestBranchBoardConfig _TrackQuestBranchBoardCache;

	private bool _TrackQuestBranchBoardInited;

	private ISheriffAnomalyProgressBoardConfig _SheriffAnomalyProgressBoardCache;

	private bool _SheriffAnomalyProgressBoardInited;

	private ISheriffReasoningBoardConfig _SheriffReasoningBoardCache;

	private bool _SheriffReasoningBoardInited;

	private ISheriffMainBoardConfig _SheriffMainBoardCache;

	private bool _SheriffMainBoardInited;

	private ISheriffClueDetailBoardConfig _SheriffClueDetailBoardCache;

	private bool _SheriffClueDetailBoardInited;

	private ITrackReturnDungeon _TrackReturnDungeonCache;

	private bool _TrackReturnDungeonInited;

	private ITrackHandBookBoardConfig _TrackHandBookBoardCache;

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
			if (FbInstance != null)
			{
				_TrackPhoneMessageBoardCache = IPhoneMessageBoardConfig.Create(FbInstance.TrackPhoneMessageBoard);
			}
			else
			{
				_TrackPhoneMessageBoardCache = PocoInterface?.TrackPhoneMessageBoard;
			}
			return _TrackPhoneMessageBoardCache;
		}
		set
		{
			GetOrCreatePoco().TrackPhoneMessageBoard = value;
			_TrackPhoneMessageBoardInited = false;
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
			if (FbInstance != null)
			{
				_TrackQuestBranchBoardCache = ITrackQuestBranchBoardConfig.Create(FbInstance.TrackQuestBranchBoard);
			}
			else
			{
				_TrackQuestBranchBoardCache = PocoInterface?.TrackQuestBranchBoard;
			}
			return _TrackQuestBranchBoardCache;
		}
		set
		{
			GetOrCreatePoco().TrackQuestBranchBoard = value;
			_TrackQuestBranchBoardInited = false;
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
			if (FbInstance != null)
			{
				_SheriffAnomalyProgressBoardCache = ISheriffAnomalyProgressBoardConfig.Create(FbInstance.SheriffAnomalyProgressBoard);
			}
			else
			{
				_SheriffAnomalyProgressBoardCache = PocoInterface?.SheriffAnomalyProgressBoard;
			}
			return _SheriffAnomalyProgressBoardCache;
		}
		set
		{
			GetOrCreatePoco().SheriffAnomalyProgressBoard = value;
			_SheriffAnomalyProgressBoardInited = false;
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
			if (FbInstance != null)
			{
				_SheriffReasoningBoardCache = ISheriffReasoningBoardConfig.Create(FbInstance.SheriffReasoningBoard);
			}
			else
			{
				_SheriffReasoningBoardCache = PocoInterface?.SheriffReasoningBoard;
			}
			return _SheriffReasoningBoardCache;
		}
		set
		{
			GetOrCreatePoco().SheriffReasoningBoard = value;
			_SheriffReasoningBoardInited = false;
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
			if (FbInstance != null)
			{
				_SheriffMainBoardCache = ISheriffMainBoardConfig.Create(FbInstance.SheriffMainBoard);
			}
			else
			{
				_SheriffMainBoardCache = PocoInterface?.SheriffMainBoard;
			}
			return _SheriffMainBoardCache;
		}
		set
		{
			GetOrCreatePoco().SheriffMainBoard = value;
			_SheriffMainBoardInited = false;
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
			if (FbInstance != null)
			{
				_SheriffClueDetailBoardCache = ISheriffClueDetailBoardConfig.Create(FbInstance.SheriffClueDetailBoard);
			}
			else
			{
				_SheriffClueDetailBoardCache = PocoInterface?.SheriffClueDetailBoard;
			}
			return _SheriffClueDetailBoardCache;
		}
		set
		{
			GetOrCreatePoco().SheriffClueDetailBoard = value;
			_SheriffClueDetailBoardInited = false;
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
			if (FbInstance != null)
			{
				_TrackReturnDungeonCache = ITrackReturnDungeon.Create(FbInstance.TrackReturnDungeon);
			}
			else
			{
				_TrackReturnDungeonCache = PocoInterface?.TrackReturnDungeon;
			}
			return _TrackReturnDungeonCache;
		}
		set
		{
			GetOrCreatePoco().TrackReturnDungeon = value;
			_TrackReturnDungeonInited = false;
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
			if (FbInstance != null)
			{
				_TrackHandBookBoardCache = ITrackHandBookBoardConfig.Create(FbInstance.TrackHandBookBoard);
			}
			else
			{
				_TrackHandBookBoardCache = PocoInterface?.TrackHandBookBoard;
			}
			return _TrackHandBookBoardCache;
		}
		set
		{
			GetOrCreatePoco().TrackHandBookBoard = value;
			_TrackHandBookBoardInited = false;
		}
	}

	private ITrackCustomBoard_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrackCustomBoard 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrackCustomBoard_SetValue());
	}

	public static ITrackCustomBoard Create(Aki.TDConfigMgr.Quest.Fb.ITrackCustomBoard? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrackCustomBoard
		{
			FbInstance = instance
		};
	}

	public static ITrackCustomBoard CreateFromSetValue(ITrackCustomBoard_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrackCustomBoard
		{
			PocoInterface = value
		};
	}

	public ITrackCustomBoard_SetValue ToSetValue()
	{
		return new ITrackCustomBoard_SetValue
		{
			TrackPhoneMessageBoard = TrackPhoneMessageBoard,
			TrackQuestBranchBoard = TrackQuestBranchBoard,
			SheriffAnomalyProgressBoard = SheriffAnomalyProgressBoard,
			SheriffReasoningBoard = SheriffReasoningBoard,
			SheriffMainBoard = SheriffMainBoard,
			SheriffClueDetailBoard = SheriffClueDetailBoard,
			TrackReturnDungeon = TrackReturnDungeon,
			TrackHandBookBoard = TrackHandBookBoard
		};
	}
}
