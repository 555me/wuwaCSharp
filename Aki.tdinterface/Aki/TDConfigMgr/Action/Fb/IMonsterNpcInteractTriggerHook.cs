using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMonsterNpcInteractTriggerHook : IMonsterNpcInteractConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMonsterNpcInteractTriggerHook Instance;

	public override EMonsterNpcInteractType Type => (EMonsterNpcInteractType)Instance.Type;

	public virtual int HookEntityId => Instance.HookEntityId;

	public static IMonsterNpcInteractTriggerHook Create(Aki.UniverseEditor.Interface.Fbs.Action.IMonsterNpcInteractTriggerHook? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterNpcInteractTriggerHook
		{
			Instance = instance.Value
		};
	}
}
