namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelAIBehaviourBaseT
{
	public ELevelAIBehaviourType Type { get; set; }

	public ILevelAIBehaviourBaseT()
	{
		Type = ELevelAIBehaviourType.Spline;
	}
}
