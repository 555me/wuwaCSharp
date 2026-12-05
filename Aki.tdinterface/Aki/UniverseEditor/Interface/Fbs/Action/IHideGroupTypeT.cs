namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideGroupTypeT
{
	public EHideType Type { get; set; }

	public IHideGroupTypeT()
	{
		Type = EHideType.WorldMonsterAndMonsterTreasure;
	}
}
