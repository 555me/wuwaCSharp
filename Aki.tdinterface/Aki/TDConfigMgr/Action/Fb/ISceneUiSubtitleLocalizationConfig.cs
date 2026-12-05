using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneUiSubtitleLocalizationConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleLocalizationConfig Instance;

	private List<ISceneUiSubtitleLanguageOverride> _OverrideListCache;

	private bool _OverrideListInited;

	public virtual List<ISceneUiSubtitleLanguageOverride> OverrideList
	{
		get
		{
			if (_OverrideListInited)
			{
				return _OverrideListCache;
			}
			_OverrideListInited = true;
			int overrideListLength = Instance.OverrideListLength;
			_OverrideListCache = new List<ISceneUiSubtitleLanguageOverride>(overrideListLength);
			for (int i = 0; i < overrideListLength; i++)
			{
				_OverrideListCache.Add(ISceneUiSubtitleLanguageOverride.Create(Instance.OverrideList(i)));
			}
			return _OverrideListCache;
		}
	}

	public static ISceneUiSubtitleLocalizationConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneUiSubtitleLocalizationConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneUiSubtitleLocalizationConfig
		{
			Instance = instance.Value
		};
	}
}
