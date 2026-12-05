namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableSkillOperationT
{
	public ESkillOperationType Type { get; set; }

	public IEnableSkillOperationT()
	{
		Type = ESkillOperationType.Enable;
	}
}
