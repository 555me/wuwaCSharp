using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IShowUiAll : IShowUi
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IShowUiAll Instance;

	public override EShowUiType Type => (EShowUiType)Instance.Type;

	public static IShowUiAll Create(Aki.UniverseEditor.Interface.Fbs.Quest.IShowUiAll? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IShowUiAll
		{
			Instance = instance.Value
		};
	}
}
