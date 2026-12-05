using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMainScreen : IScreenType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMainScreen Instance;

	public override EScreenType Type => (EScreenType)Instance.Type;

	public static IMainScreen Create(Aki.UniverseEditor.Interface.Fbs.Action.IMainScreen? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMainScreen
		{
			Instance = instance.Value
		};
	}
}
