using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IUiGame Instance;

	public virtual ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public static IUiGame Create(Aki.UniverseEditor.Interface.Fbs.Action.IUiGame? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUiGame
		{
			Instance = instance.Value
		};
	}
}
