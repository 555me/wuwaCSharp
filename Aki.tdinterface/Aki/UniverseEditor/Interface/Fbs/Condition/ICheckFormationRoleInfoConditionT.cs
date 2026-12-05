namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckFormationRoleInfoConditionT
{
	public ECondition Type { get; set; }

	public TCheckFormationRoleInfoUnion Option { get; set; }

	public ICheckFormationRoleInfoConditionT()
	{
		Type = ECondition.CompareVar;
		Option = null;
	}
}
