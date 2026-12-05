using CSharpScript.Game.Utils.ResponsibilityChain;

public class InputFunctionContext(Entity entity, int skillId) : IParameterContext
{
	public Entity Entity = entity;

	public int SkillId = skillId;

	public bool IsValid()
	{
		return ((ObjectBase)Entity).Valid;
	}
}
