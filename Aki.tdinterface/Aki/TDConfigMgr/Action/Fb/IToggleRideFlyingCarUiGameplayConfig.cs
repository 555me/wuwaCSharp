using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IToggleRideFlyingCarUiGameplayConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IToggleRideFlyingCarUiGameplayConfig Instance;

	public virtual EToggleRideFlyingCarUiGameplayType Type => (EToggleRideFlyingCarUiGameplayType)Instance.Type;

	public static IToggleRideFlyingCarUiGameplayConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IToggleRideFlyingCarUiGameplayConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IToggleRideFlyingCarUiGameplayConfig
		{
			Instance = instance.Value
		};
	}
}
