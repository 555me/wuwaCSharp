using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitleLocalizationConfigT
{
	public List<ISceneUiSubtitleLanguageOverrideT> OverrideList { get; set; }

	public ISceneUiSubtitleLocalizationConfigT()
	{
		OverrideList = null;
	}
}
