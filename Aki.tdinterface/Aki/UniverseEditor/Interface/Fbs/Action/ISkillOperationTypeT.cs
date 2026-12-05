namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISkillOperationTypeT
{
	public ESkillOperationType Type { get; set; }

	public ISkillOperationTypeT()
	{
		Type = ESkillOperationType.Enable;
	}
}
