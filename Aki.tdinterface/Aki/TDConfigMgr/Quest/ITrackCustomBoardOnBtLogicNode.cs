using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrackCustomBoardOnBtLogicNode
{
	protected Aki.TDConfigMgr.Quest.Fb.ITrackCustomBoardOnBtLogicNode? FbInstance;

	protected ITrackCustomBoardOnBtLogicNode_SetValue? PocoInterface;

	private IFastReturnMapPos _FastReturnMapPosCache;

	private bool _FastReturnMapPosInited;

	private ISheriffAnomalyProgressBoardConfig _SheriffAnomalyProgressBoardCache;

	private bool _SheriffAnomalyProgressBoardInited;

	private ISheriffMainBoardConfig _SheriffMainBoardCache;

	private bool _SheriffMainBoardInited;

	private ISheriffClueDetailBoardConfig _SheriffClueDetailBoardCache;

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
			if (FbInstance != null)
			{
				_FastReturnMapPosCache = IFastReturnMapPos.Create(FbInstance.FastReturnMapPos);
			}
			else
			{
				_FastReturnMapPosCache = PocoInterface?.FastReturnMapPos;
			}
			return _FastReturnMapPosCache;
		}
		set
		{
			GetOrCreatePoco().FastReturnMapPos = value;
			_FastReturnMapPosInited = false;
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

	private ITrackCustomBoardOnBtLogicNode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrackCustomBoardOnBtLogicNode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrackCustomBoardOnBtLogicNode_SetValue());
	}

	public static ITrackCustomBoardOnBtLogicNode Create(Aki.TDConfigMgr.Quest.Fb.ITrackCustomBoardOnBtLogicNode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrackCustomBoardOnBtLogicNode
		{
			FbInstance = instance
		};
	}

	public static ITrackCustomBoardOnBtLogicNode CreateFromSetValue(ITrackCustomBoardOnBtLogicNode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrackCustomBoardOnBtLogicNode
		{
			PocoInterface = value
		};
	}

	public ITrackCustomBoardOnBtLogicNode_SetValue ToSetValue()
	{
		return new ITrackCustomBoardOnBtLogicNode_SetValue
		{
			FastReturnMapPos = FastReturnMapPos,
			SheriffAnomalyProgressBoard = SheriffAnomalyProgressBoard,
			SheriffMainBoard = SheriffMainBoard,
			SheriffClueDetailBoard = SheriffClueDetailBoard
		};
	}
}
