using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class TCsvTetrisBoardData
{
	private Aki.TDConfigMgr.Quest.Fb.TCsvTetrisBoardData FbInstance;

	private ITetrisBoard _DataCache;

	private bool _DataInited;

	public virtual int Id => FbInstance.Id;

	public virtual ITetrisBoard Data
	{
		get
		{
			if (_DataInited)
			{
				return _DataCache;
			}
			_DataInited = true;
			if (FbInstance != null)
			{
				_DataCache = ITetrisBoard.Create(FbInstance.Data);
			}
			return _DataCache;
		}
	}

	public static TCsvTetrisBoardData Create(Aki.TDConfigMgr.Quest.Fb.TCsvTetrisBoardData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TCsvTetrisBoardData
		{
			FbInstance = instance
		};
	}
}
