namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleRideFlyingCarUiGameplayConfigT
{
	public EToggleRideFlyingCarUiGameplayType Type { get; set; }

	public IToggleRideFlyingCarUiGameplayConfigT()
	{
		Type = EToggleRideFlyingCarUiGameplayType.Enable;
	}
}
