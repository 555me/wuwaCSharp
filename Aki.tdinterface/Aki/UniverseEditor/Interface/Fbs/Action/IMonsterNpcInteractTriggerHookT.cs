namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMonsterNpcInteractTriggerHookT
{
	public EMonsterNpcInteractType Type { get; set; }

	public int HookEntityId { get; set; }

	public IMonsterNpcInteractTriggerHookT()
	{
		Type = EMonsterNpcInteractType.TriggerHook;
		HookEntityId = 0;
	}
}
