namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHeadStyleMonsterDisplayT
{
	public EHeadStyle Type { get; set; }

	public int MonsterDisplayId { get; set; }

	public IHeadStyleMonsterDisplayT()
	{
		Type = EHeadStyle.Normal;
		MonsterDisplayId = 0;
	}
}
