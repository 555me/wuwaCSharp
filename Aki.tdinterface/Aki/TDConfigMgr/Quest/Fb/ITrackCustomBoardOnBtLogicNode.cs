using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrackCustomBoardOnBtLogicNode
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrackCustomBoardOnBtLogicNode Instance;

	private IFastReturnMapPos? _FastReturnMapPosCache;

	private bool _FastReturnMapPosInited;

	private ISheriffAnomalyProgressBoardConfig? _SheriffAnomalyProgressBoardCache;

	private bool _SheriffAnomalyProgressBoardInited;

	private ISheriffMainBoardConfig? _SheriffMainBoardCache;

	private bool _SheriffMainBoardInited;

	private ISheriffClueDetailBoardConfig? _SheriffClueDetailBoardCache;

	private bool _SheriffClueDetailBoardInited;

	public virtual IFastReturnMapPos? FastReturnMapPos
	{
		get
		{
			if (_FastReturnMapPosInited)
			{
				return _FastReturnMapPosCache;
			}
			_FastReturnMapPosInited = true;
			_FastReturnMapPosCache = IFastReturnMapPos.Create(Instance.FastReturnMapPos);
			return _FastReturnMapPosCache;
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

	public static ITrackCustomBoardOnBtLogicNode Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrackCustomBoardOnBtLogicNode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrackCustomBoardOnBtLogicNode
		{
			Instance = instance.Value
		};
	}
}
