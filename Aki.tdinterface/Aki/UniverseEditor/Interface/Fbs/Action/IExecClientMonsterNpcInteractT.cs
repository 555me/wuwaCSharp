namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExecClientMonsterNpcInteractT
{
	public int MonsterNpcEntityId { get; set; }

	public IMonsterNpcInteractTriggerHookT Config { get; set; }

	public IExecClientMonsterNpcInteractT()
	{
		MonsterNpcEntityId = 0;
		Config = null;
	}
}
