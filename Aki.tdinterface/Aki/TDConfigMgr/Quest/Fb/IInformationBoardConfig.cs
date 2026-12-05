using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IInformationBoardConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IInformationBoardConfig Instance;

	private IDangoAbyssInformationBoard? _InformationBoardCache;

	private bool _InformationBoardInited;

	public virtual IDangoAbyssInformationBoard InformationBoard
	{
		get
		{
			if (_InformationBoardInited)
			{
				return _InformationBoardCache;
			}
			_InformationBoardInited = true;
			_InformationBoardCache = IDangoAbyssInformationBoard.Create(Instance.InformationBoard);
			return _InformationBoardCache;
		}
	}

	public static IInformationBoardConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IInformationBoardConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInformationBoardConfig
		{
			Instance = instance.Value
		};
	}
}
