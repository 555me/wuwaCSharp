using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IInformationViewConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IInformationViewConfig Instance;

	private Aki.TDConfigMgr.Quest.IInformationViewType _InformationViewCache;

	private bool _InformationViewInited;

	public virtual Aki.TDConfigMgr.Quest.IInformationViewType InformationView
	{
		get
		{
			if (_InformationViewInited)
			{
				return _InformationViewCache;
			}
			_InformationViewInited = true;
			_InformationViewCache = QuestReadHelper.ReadIInformationViewConfig_InformationView(Instance);
			return _InformationViewCache;
		}
	}

	public static IInformationViewConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IInformationViewConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInformationViewConfig
		{
			Instance = instance.Value
		};
	}
}
