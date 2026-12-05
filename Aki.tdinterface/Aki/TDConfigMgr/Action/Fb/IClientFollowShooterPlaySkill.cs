using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientFollowShooterPlaySkill : IClientFollowShooterLeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientFollowShooterPlaySkill Instance;

	public override EClientFollowShooterLeisureInteractType Type => (EClientFollowShooterLeisureInteractType)Instance.Type;

	public virtual int SkillId => Instance.SkillId;

	public static IClientFollowShooterPlaySkill Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientFollowShooterPlaySkill? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientFollowShooterPlaySkill
		{
			Instance = instance.Value
		};
	}
}
