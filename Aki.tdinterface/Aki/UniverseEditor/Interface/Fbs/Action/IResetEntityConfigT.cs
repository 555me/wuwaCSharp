namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetEntityConfigT
{
	public EResetEntityType Type { get; set; }

	public IResetEntityConfigT()
	{
		Type = EResetEntityType.TeleControl;
	}
}
