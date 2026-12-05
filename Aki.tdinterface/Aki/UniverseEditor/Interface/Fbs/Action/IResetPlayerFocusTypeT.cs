namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetPlayerFocusTypeT
{
	public EResetPlayerFocusType Type { get; set; }

	public IResetPlayerFocusTypeT()
	{
		Type = EResetPlayerFocusType.ResetToDefaultDirection;
	}
}
