namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ITargetBuffContainerT
{
	public ETargetBuffContainer Type { get; set; }

	public ITargetBuffContainerT()
	{
		Type = ETargetBuffContainer.Monster;
	}
}
