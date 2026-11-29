namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleControlConfigT
{
	public EExploreStateType Type { get; set; }

	public ETeleControlType TeleControlType { get; set; }

	public ITeleControlConfigT()
	{
		Type = EExploreStateType.TeleControl;
		TeleControlType = ETeleControlType.BigWorld;
	}
}
