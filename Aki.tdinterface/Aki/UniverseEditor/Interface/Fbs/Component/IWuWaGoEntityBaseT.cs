namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoEntityBaseT
{
	public EWuWaGoEntityType Type { get; set; }

	public IWuWaGoEntityBaseT()
	{
		Type = EWuWaGoEntityType.LevelCenter;
	}
}
