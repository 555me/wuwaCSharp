namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterNpcInteractionSwordRidingT
{
	public EMonsterNpcInteractionType Type { get; set; }

	public IMonsterNpcInteractionSwordRidingT()
	{
		Type = EMonsterNpcInteractionType.WallRun;
	}
}
