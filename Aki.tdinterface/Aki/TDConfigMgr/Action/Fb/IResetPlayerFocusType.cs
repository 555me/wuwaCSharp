using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IResetPlayerFocusType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IResetPlayerFocusType Instance;

	public virtual EResetPlayerFocusType Type => (EResetPlayerFocusType)Instance.Type;

	public static IResetPlayerFocusType Create(Aki.UniverseEditor.Interface.Fbs.Action.IResetPlayerFocusType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IResetPlayerFocusType
		{
			Instance = instance.Value
		};
	}
}
