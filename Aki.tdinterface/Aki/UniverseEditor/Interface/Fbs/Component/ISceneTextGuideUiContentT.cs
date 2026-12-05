using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneTextGuideUiContentT
{
	public string TidText { get; set; }

	public List<ISceneTextGuideUiActionMappingIconT> ActionMappingIconList { get; set; }

	public List<string> MobileIconList { get; set; }

	public ISceneTextGuideUiContentT()
	{
		TidText = null;
		ActionMappingIconList = null;
		MobileIconList = null;
	}
}
