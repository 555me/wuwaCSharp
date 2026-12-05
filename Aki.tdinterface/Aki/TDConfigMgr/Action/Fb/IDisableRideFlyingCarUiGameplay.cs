using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableRideFlyingCarUiGameplay : IToggleRideFlyingCarUiGameplayConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableRideFlyingCarUiGameplay Instance;

	public override EToggleRideFlyingCarUiGameplayType Type => (EToggleRideFlyingCarUiGameplayType)Instance.Type;

	public static IDisableRideFlyingCarUiGameplay Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableRideFlyingCarUiGameplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableRideFlyingCarUiGameplay
		{
			Instance = instance.Value
		};
	}
}
