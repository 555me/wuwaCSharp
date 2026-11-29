using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBvbUseFieldCardSkill : IBvbPlayerOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBvbUseFieldCardSkill Instance;

	public override EBvbPlayerOperationType Type => (EBvbPlayerOperationType)Instance.Type;

	public static IBvbUseFieldCardSkill Create(Aki.UniverseEditor.Interface.Fbs.Action.IBvbUseFieldCardSkill? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBvbUseFieldCardSkill
		{
			Instance = instance.Value
		};
	}
}
