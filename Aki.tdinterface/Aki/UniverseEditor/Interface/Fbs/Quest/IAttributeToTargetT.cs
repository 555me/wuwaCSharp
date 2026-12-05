namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IAttributeToTargetT
{
	public EAttributeToTarget Type { get; set; }

	public IAttributeToTargetT()
	{
		Type = EAttributeToTarget.Health;
	}
}
