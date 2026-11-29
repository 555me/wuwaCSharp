using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IShowUi
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IShowUi Instance;

	public virtual EShowUiType Type => (EShowUiType)Instance.Type;

	public static IShowUi Create(Aki.UniverseEditor.Interface.Fbs.Quest.IShowUi? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IShowUi
		{
			Instance = instance.Value
		};
	}
}
