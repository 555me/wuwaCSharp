using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISubScreen : IScreenType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISubScreen Instance;

	public override EScreenType Type => (EScreenType)Instance.Type;

	public virtual string SubScreenKey => Instance.SubScreenKey;

	public static ISubScreen Create(Aki.UniverseEditor.Interface.Fbs.Action.ISubScreen? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISubScreen
		{
			Instance = instance.Value
		};
	}
}
