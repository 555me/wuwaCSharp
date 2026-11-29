using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISkillOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISkillOperationType Instance;

	public virtual ESkillOperationType Type => (ESkillOperationType)Instance.Type;

	public static ISkillOperationType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISkillOperationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISkillOperationType
		{
			Instance = instance.Value
		};
	}
}
