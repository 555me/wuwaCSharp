namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerFaceToConditionT
{
	public ECondition Type { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public float AngleInterval { get; set; }

	public ICheckPlayerFaceToConditionT()
	{
		Type = ECondition.CompareVar;
		Target = null;
		AngleInterval = 0f;
	}
}
