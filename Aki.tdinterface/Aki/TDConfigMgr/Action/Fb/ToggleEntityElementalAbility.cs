using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ToggleEntityElementalAbility : ActionParams
{
	private IToggleEntityElementalAbility Instance;

	public virtual int EntityId => Instance.EntityId;

	public virtual bool Enable => Instance.Enable;

	public static ToggleEntityElementalAbility Create(IToggleEntityElementalAbility? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ToggleEntityElementalAbility
		{
			Instance = instance.Value
		};
	}
}
