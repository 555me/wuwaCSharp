namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelAIBehaviourSplineT
{
	public ELevelAIBehaviourType Type { get; set; }

	public int SplineEntityId { get; set; }

	public byte NullMask { get; set; }

	public ILevelAIBehaviourSplineT()
	{
		Type = ELevelAIBehaviourType.Spline;
		SplineEntityId = 0;
		NullMask = 0;
	}
}
