namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetPlayerFocusToDefaultDirectionT
{
	public EResetPlayerFocusType Type { get; set; }

	public IResetPlayerFocusToDefaultDirectionT()
	{
		Type = EResetPlayerFocusType.ResetToDefaultDirection;
	}
}
