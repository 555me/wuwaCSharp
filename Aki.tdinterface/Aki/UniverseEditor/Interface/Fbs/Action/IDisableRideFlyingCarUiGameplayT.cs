namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableRideFlyingCarUiGameplayT
{
	public EToggleRideFlyingCarUiGameplayType Type { get; set; }

	public IDisableRideFlyingCarUiGameplayT()
	{
		Type = EToggleRideFlyingCarUiGameplayType.Enable;
	}
}
