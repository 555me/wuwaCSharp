using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IResetPlayerFocusToDefaultDirection : IResetPlayerFocusType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IResetPlayerFocusToDefaultDirection Instance;

	public override EResetPlayerFocusType Type => (EResetPlayerFocusType)Instance.Type;

	public static IResetPlayerFocusToDefaultDirection Create(Aki.UniverseEditor.Interface.Fbs.Action.IResetPlayerFocusToDefaultDirection? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IResetPlayerFocusToDefaultDirection
		{
			Instance = instance.Value
		};
	}
}
