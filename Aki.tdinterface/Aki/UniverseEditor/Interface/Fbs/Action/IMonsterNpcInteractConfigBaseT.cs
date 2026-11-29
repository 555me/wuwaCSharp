namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMonsterNpcInteractConfigBaseT
{
	public EMonsterNpcInteractType Type { get; set; }

	public IMonsterNpcInteractConfigBaseT()
	{
		Type = EMonsterNpcInteractType.TriggerHook;
	}
}
