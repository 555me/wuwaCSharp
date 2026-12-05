using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableSkillOperation : ISkillOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableSkillOperation Instance;

	public override ESkillOperationType Type => (ESkillOperationType)Instance.Type;

	public static IEnableSkillOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableSkillOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableSkillOperation
		{
			Instance = instance.Value
		};
	}
}
