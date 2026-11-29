using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class TCsvTetrisBoardData
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.TCsvTetrisBoardData Instance;

	private ITetrisBoard? _DataCache;

	private bool _DataInited;

	public virtual int Id => Instance.Id;

	public virtual ITetrisBoard Data
	{
		get
		{
			if (_DataInited)
			{
				return _DataCache;
			}
			_DataInited = true;
			_DataCache = ITetrisBoard.Create(Instance.Data);
			return _DataCache;
		}
	}

	public static TCsvTetrisBoardData Create(Aki.UniverseEditor.Interface.Fbs.Quest.TCsvTetrisBoardData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TCsvTetrisBoardData
		{
			Instance = instance.Value
		};
	}
}
