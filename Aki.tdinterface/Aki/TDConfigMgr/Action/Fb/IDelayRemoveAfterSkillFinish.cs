using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDelayRemoveAfterSkillFinish : IDelayRemoveType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDelayRemoveAfterSkillFinish Instance;

	public override EDelayRemoveType Type => (EDelayRemoveType)Instance.Type;

	public static IDelayRemoveAfterSkillFinish Create(Aki.UniverseEditor.Interface.Fbs.Action.IDelayRemoveAfterSkillFinish? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDelayRemoveAfterSkillFinish
		{
			Instance = instance.Value
		};
	}
}
